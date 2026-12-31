using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>
    /// An egg in a nest and four things to do to it. There's no way to lose, and every order ends somewhere else. The
    /// rules are in <see cref="Egg"/>, and what it turns into is in <see cref="EggSprites"/>.
    /// </summary>
    public partial class EggStage : Stage<Care, EggEnding> {
        public EggStage(Kit kit) : base(kit, kit.Save.Egg) {
            _set = new EggSprites(_pen, _art, _font);

            foreach (Care care in _progress.Moves) _egg.TryDo(care);
            Remember(_egg.Ending);
            Snap();
            Resize(MinHeight);
        }

        public override bool Busy => _scripts.Any || _grab != Grab.None || _calm < 1.2f || _egg.Ending != null && _calm < 20f;

        public override void Enter() {
            base.Enter();
            _calm = 0f;
            _pop.Pop();
        }
        public override void Resize(float height) {
            _height = height;
            _ground = height * 0.5f + 285f;
            _cloud.Set(CloudHome);
            _skyIsOld = true;
        }

        public override void Update(float dt) {
            _time += dt;
            _calm += dt;
            _sinceMove += dt;

            UpdateHands(dt);
            _scripts.Update(_rush ? dt * 3f : dt);
            if (!_scripts.Any) _rush = false;
            UpdateAsk(dt);

            _on.Update(dt, 46f, 10f);
            _form.Update(dt, 210f, 13f);
            _pop.Update(dt, 130f, 14f);
            _card.Update(dt, 130f, 15f);
            if (_shown == Egg.Length) _show += dt;
            if (_march >= 0f) {
                _march += _rush ? dt * 3f : dt;
                for (int i = 0; i < Times(26f, dt); i++) Confetti();
            }
            _dark.Update(dt, 200f, 20f);
            _puff.Update(dt, 130f, 14f);
            _flash = MathF.Max(0f, _flash - dt * 3.5f);
            _strike = MathF.Max(0f, _strike - dt * 3.2f);
            _heat = MathF.Max(0f, _heat - dt * 0.9f);
            _shake *= MathF.Exp(-6f * dt);
            if (_heat > 0.2f) {
                for (int i = 0; i < Times(14f * _heat, dt); i++) {
                    _particles.Add(P(Particles.Range(-110f, 110f), Particles.Range(60f, 300f)), new Vector2(0f, -120f), 0.8f, 8f, new Color(Color.Lerp(Palette.Lava, Palette.LavaHot, Particles.Range(0f, 1f)), 0.8f));
                }
            }
            if (_raining) {
                for (int i = 0; i < Times(90f, dt); i++) {
                    _particles.Add(_cloud.Position + new Vector2(Particles.Range(-95f, 95f), 36f), new Vector2(0f, 620f), (P(0f, 60f).Y - _cloud.Position.Y) / 700f, 6f, Palette.Water, 300f, streak: true);
                }
            }
            // Down is the same way for everything here.
            _particles.Update(dt, new Vector2(Width / 2f, 100000f));
        }

        private bool Try(Care care) {
            if (_scripts.Any || !_egg.TryDo(care)) return false;

            _calm = 0f;
            _asking = null;
            _sinceMove = 0f;
            Persist();
            _scripts.Run(Play(care));
            return true;
        }

        private IEnumerable<float> Play(Care care) {
            int step = _egg.Steps.Count;
            switch (care) {
                case Care.Warm:
                    _heat = 1.5f;
                    _sounds.Sizzle();
                    yield return 0.55f;
                    break;
                case Care.Water:
                    _raining = true;
                    _sounds.Rain();
                    yield return 0.95f;
                    _raining = false;
                    Use();
                    break;
                case Care.Zap:
                    _dark.Target = 1f;
                    yield return 0.16f;
                    _strike = _flash = 1f;
                    _shake = 16f;
                    _sounds.Zap();
                    _particles.Burst(P(0f, 160f), 22, 620f, 0.5f, 7f, Palette.LavaHot);
                    yield return 0.32f;
                    _dark.Target = 0f;
                    Use();
                    break;
                default:
                    _sounds.Creak();
                    for (float t = 0f; t < 1f; t += 0.022f) {
                        _tiltTo = MathF.Sin(t * MathF.Tau * 2f) * 0.42f * (1f - t);
                        yield return 0.016f;
                    }
                    _tiltTo = 0f;
                    break;
            }

            if (step < Egg.Length) {
                if (step == 1) {
                    _sounds.Crack();
                    for (int i = 0; i < 16; i++) {
                        _particles.Add(P(Particles.Range(-90f, 90f), Particles.Range(60f, 260f)), new Vector2(Particles.Range(-420f, 420f), Particles.Range(-700f, -200f)), 0.9f, Particles.Range(8f, 16f), i % 3 == 0 ? Palette.Hex(0x9B7BD0) : Palette.Cream, 1500f);
                    }
                }
                _particles.Burst(P(0f, 160f), 20, 300f, 0.55f, 34f, Palette.Cream, grow: 24f);
                _sounds.Pop(step * 0.15f);
                _shown = step;
                _form.Pop();
                yield return 0.12f;
                Voice(_egg.Steps[0], step);
                yield return 0.5f;
                yield break;
            }

            EggEnding ending = _egg.Ending.Value;
            _particles.Burst(P(0f, 150f), 26, 420f, 0.6f, 38f, Palette.Cream, grow: 26f);
            _shown = step;
            _show = 0f;
            _on.Target = 1f;
            _sounds.Whoosh();
            yield return 0.25f;
            Sound(ending);
            yield return 2.7f;

            bool last = !_progress.Has(ending) && _progress.Endings.Count == EggEndings.Count - 1;
            if (last) {
                // Everyone it could've been comes to say hi.
                _march = 0f;
                _sounds.Won();
                yield return MarchLength;
                _march = -1f;
            }
            Announce(ending);
            yield return 0.4f;
        }

        /// <summary>The cloud lost something, and there's nothing left of it after both.</summary>
        private void Use() {
            _rain = _egg.CanUse(Care.Water);
            _spark = _egg.CanUse(Care.Zap);
            _puff.Target = PuffSize;
            if (_rain || _spark) return;
            _particles.Burst(_cloud.Position, 12, 180f, 0.6f, 18f, Color.White, grow: 14f);
        }
        private float PuffSize => _rain && _spark ? 1f : _rain || _spark ? 0.8f : 0f;

        private void Voice(Care first, int step) {
            float pitch = 0.5f - step * 0.25f;
            switch (first) {
                case Care.Warm: _sounds.Roar(); break;
                case Care.Water: _sounds.Ribbit(pitch); break;
                case Care.Zap: _sounds.Beep(pitch); break;
                default: _sounds.Cluck(pitch); break;
            }
        }
        private void Sound(EggEnding ending) {
            switch (ending) {
                case EggEnding.AllAboard:
                case EggEnding.Lighthouse: _sounds.Horn(); break;
                case EggEnding.Sauna:
                case EggEnding.Barista: _sounds.Sizzle(); break;
                case EggEnding.BlurryPhoto: _sounds.Spark(); break;
                case EggEnding.FrontRow:
                case EggEnding.Lifeguard: _sounds.Shriek(0.2f); break;
                case EggEnding.RockStar: _sounds.Zap(); break;
                case EggEnding.DoNotShake: _sounds.Boom(); break;
                case EggEnding.HighScore: _sounds.Beep(); break;
                case EggEnding.CaptainRust: _sounds.Boom(); break;
                case EggEnding.FoamParty:
                case EggEnding.LaundryDay:
                case EggEnding.FireTruck:
                case EggEnding.DryCleanOnly: _sounds.Splash(); break;
                case EggEnding.Thunderbird: _sounds.Roar(); break;
                case EggEnding.SuperChicken:
                case EggEnding.PartlyCloudy: _sounds.Cluck(); break;
                case EggEnding.WarmUp: _sounds.Ribbit(); break;
                case EggEnding.SmallHop: _sounds.Boing(-0.3f); break;
                default: _sounds.Shine(); break;
            }
        }

        private void Restart() {
            PutAway(_egg.Ending);
            _egg = new Egg();
            _scripts.Clear();
            Persist();
            _particles.Clear();
            _sounds.Whoosh();
            Snap();
            _pop.Pop();
        }

        /// <summary>Shows the egg the way it is, with nothing on its way.</summary>
        private void Snap() {
            _shown = _egg.Steps.Count;
            _on.Set(_shown == Egg.Length ? 1f : 0f);
            _form.Set(1f);
            _card.Set(1f);
            _pop.Set(1f);
            _show = 0f;
            _march = -1f;
            _rain = _egg.CanUse(Care.Water);
            _spark = _egg.CanUse(Care.Zap);
            _puff.Set(PuffSize);
            _dark.Set(0f);
            _cloud.Set(CloudHome);
            _raining = _rush = false;
            _heat = _flash = _strike = _shake = _tilt = _tiltTo = _tiltSpeed = 0f;
            _progressOf = 0f;
        }

        private void Confetti() {
            Color c = Random.Shared.Next(4) switch { 0 => Palette.LavaHot, 1 => Palette.Cream, 2 => Palette.Hex(0x59C3B0), _ => Palette.Hex(0xFF7FA5) };
            _particles.Add(new Vector2(Particles.Range(0f, Width), Particles.Range(200f, _ground - 300f)), new Vector2(Particles.Range(-40f, 40f), 90f), 2f, 8f, c, 60f, 0.5f);
        }

        /// <summary>A spot around the nest, with Y going up from the ground.</summary>
        private Vector2 P(float x, float y) => new(Width / 2f + x, _ground - y);
        private Vector2 CloudHome => P(0f, 730f + MathF.Sin(_time * 1.1f) * 7f);
        private bool FoundAll => _progress.Endings.Count == EggEndings.Count;

        protected override IReadOnlyList<Care> Done => _egg.Steps;
        protected override int Fatal => -1;
        // None of them is better than the others, so they're all gold once they're all there.
        protected override bool IsGood(EggEnding ending) => FoundAll;
        protected override void Jingle(EggEnding ending) => _sounds.Tada();
        protected override (string Name, string Line) Text(EggEnding ending) => (EggEndings.Name(ending), EggEndings.Line(ending));
        protected override string Clue(EggEnding ending) => EggEndings.Clue(ending);
        protected override int Unknown => Egg.Length;
        protected override Color ColorOf(Care care) => care switch {
            Care.Warm => Palette.Hex(0xF2A07A),
            Care.Water => Palette.Hex(0xA8DDF0),
            Care.Zap => Palette.Hex(0x7E6BC4),
            _ => Palette.Hex(0x8FD0B0),
        };
        protected override void Icon(Care care) => _set.Icon(care);
        protected override void Icon(EggEnding ending) => _set.Icon(ending);
        protected override void Broken() { }
        protected override float Newest => MathF.Min(1f, _sinceMove * 5f);

        // Two columns for each creature, a row for each second step, and the last two steps side by side.
        protected override Vector2 MedalAt(int i) {
            int creature = i / 6, row = i % 6 / 2, column = i % 2;
            return new Vector2(Width / 2f + (creature - 1.5f) * 246f + (column - 0.5f) * 106f, _height - 306f + row * 104f);
        }
        protected override float MedalsTop => _height - 380f;

        private const float _size = 1.9f;
        private const float _marchSpeed = 330f, _marchGap = 175f;
        private static float MarchLength => (EggEndings.Count * _marchGap + Width + 300f) / _marchSpeed;

        private readonly EggSprites _set;
        private readonly Particles _particles = new();
        private readonly Scripts _scripts = new();
        private Egg _egg = new();

        /// <summary>How many of the steps can be seen so far.</summary>
        private int _shown;
        /// <summary>In seconds, since the last step.</summary>
        private float _show;
        /// <summary>How long everyone has been walking by, or -1.</summary>
        private float _march = -1f;
        private bool _rush, _raining;
        /// <summary>What's left in the cloud.</summary>
        private bool _rain = true, _spark = true;
        private float _ground;
        private Drifter _cloud;
        private float _calm, _sinceMove = 1f;
        private float _heat, _flash, _strike, _shake;
        private Spring _on, _form, _pop, _dark, _puff;
    }
}
