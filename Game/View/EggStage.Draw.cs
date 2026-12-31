using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class EggStage {
        public override void DrawSky(Matrix view) {
            _skyIsOld = false;
            _pen.Sb.Begin(view);
            _pen.F = new Frame(new Vector2(Width / 2f, _ground));
            _pen.Alpha = 1f;
            _pen.Circle(0, 0, 4000f, _sky.Sky4);
            _pen.Circle(0, 0, 1420f, _sky.Sky3);
            _pen.Circle(0, 0, 1140f, _sky.Sky2);
            _pen.Circle(0, 0, 900f, _sky.Sky1);
            _pen.Circle(0, 0, 660f, _sky.Sky0);

            _pen.Oval(-620, -260, 640, 420, _sky.Mantle);
            _pen.Oval(640, -300, 700, 440, _sky.Mantle);
            _pen.Oval(0, -984, 7000, 1000, _sky.Crust);
            _pen.Oval(0, -1108, 7000, 1010, _sky.Deep);
            _pen.Sb.End();
        }

        public override void Draw(Matrix view) {
            Vector2 shake = _shake < 0.3f ? Vector2.Zero : new Vector2(MathF.Sin(_time * 71f), MathF.Cos(_time * 83f)) * _shake;
            Matrix moved = Matrix.CreateTranslation(shake.X, shake.Y, 0f) * view;

            _pen.Alpha = 1f;
            _pen.Sb.Begin(moved);
            DrawMeadow();
            DrawEgg();
            if (_march >= 0f) DrawMarch(_march, _ground + 150f, 0.95f);
            _particles.Draw(_pen);
            DrawTools();
            DrawFinger();
            if (_flash > 0f) {
                _pen.F = new Frame(new Vector2(Width / 2f, _height / 2f));
                _pen.Box(0, 0, 9000, 5000, new Color(Color.White, 0.75f * _flash));
            }
            _pen.Sb.End();

            _pen.Sb.Begin(view);
            DrawInterface();
            _pen.Sb.End();
        }

        private void DrawMeadow() {
            // Once they've all been found, they walk by whenever nothing is going on.
            if (FoundAll && _egg.Steps.Count == 0) DrawMarch(_time % MarchLength, _ground - 26f, 0.4f);

            for (int i = 0; i < _plants.Length; i++) {
                var (x, y, size) = _plants[i];
                _pen.F = new Frame(P(x, y), 0f, size * MathF.Min(1f, _pop.Value));
                if (i % 2 == 0) {
                    _art.Tuft(_time + i);
                    continue;
                }
                Color cap = i % 4 == 1 ? Palette.Hex(0xF58AA8) : Palette.Hex(0xFFC36B);
                _pen.Box(0, 14, 15, 34, Palette.Cream, 6);
                _pen.Arc(0, 26, 0.15f, MathF.PI - 0.15f, 14, 13, cap);
                _pen.Oval(0, 28, 27, 6, cap);
                _pen.Circle(-9, 38, 4, Palette.Cream);
                _pen.Circle(8, 42, 5, Palette.Cream);
            }
        }

        private void DrawEgg() {
            float on = MathHelper.Clamp(_on.Value, 0f, 1.1f), big = MathF.Min(1.15f, MathF.Max(0f, _pop.Value));
            var ground = new Frame(P(0f, 0f), 0f, _size);
            EggEnding? ending = _shown == Egg.Length ? _egg.Ending : null;

            if (ending is EggEnding set && on > 0.01f) {
                _pen.F = new Frame(ground.Origin, 0f, _size * on * big);
                _set.Behind(set, _time, _show);
            }

            // The nest gets out of the way once there's something else to stand on.
            float nest = big * MathF.Max(0f, 1f - on * 1.4f);
            var home = new Frame(P(0f, -44f), _tilt, _size * big);
            if (nest > 0.02f) {
                _pen.F = new Frame(home.Origin, _tilt, _size * nest).Move(0, 23);
                bool rocks = Usable(Care.Rock);
                if (rocks) Outline(() => { _set.NestBack(); _set.NestFront(); });
                _set.NestBack();
            }

            float jump = 1f + 0.05f * MathF.Sin(Ask(Care.Warm) * MathF.Tau * 3f) * Tug(Care.Warm);
            float shiver = _grab == Grab.Egg && _progressOf > 0.1f ? MathF.Sin(_time * 46f) * 2.4f * MathF.Min(1f, _progressOf) : 0f;
            Frame body = home.Move(shiver, 26 - 3 * on, 0f, MathF.Max(0.01f, _form.Value) * jump * (_shown == 1 ? 0.88f : 1f));
            if (ending is EggEnding life) {
                Frame at = EggSprites.Move(life, body, _show, MathF.Min(1f, on));
                if (life == EggEnding.BlurryPhoto) {
                    // Nobody has ever held a camera still for this one.
                    _pen.Alpha = 0.3f * MathF.Min(1f, on);
                    for (int i = 3; i > 0; i--) {
                        for (int s = -1; s <= 1; s += 2) {
                            _pen.F = at.Move(s * i * 7, i * 2 * s);
                            _set.Life(life, _time, _on.Value);
                        }
                    }
                    _pen.Alpha = 1f - 0.45f * MathF.Min(1f, on);
                }
                _pen.F = at;
                _set.Life(life, _time, _on.Value);
                _pen.Alpha = 1f;
            } else {
                if (Usable(Care.Warm)) {
                    _pen.F = body;
                    Outline(DrawForm);
                }
                _pen.F = body;
                DrawForm();
                if (_heat > 0.05f) {
                    _pen.F = body;
                    float glow = MathF.Min(1f, _heat);
                    for (int i = 1; i <= 3; i++) _pen.Circle(0, 80, 66 + i * 22 * glow, new Color(Palette.Lava, 0.13f * glow));
                }
            }

            if (nest > 0.02f) {
                _pen.F = new Frame(home.Origin, _tilt, _size * nest).Move(0, 23);
                _set.NestFront();
            }
            if (ending is EggEnding front && on > 0.01f) {
                _pen.F = new Frame(ground.Origin, 0f, _size * on * big);
                _set.Before(front, _time, _show);
            }
        }
        private void DrawForm() {
            switch (_shown) {
                case 0: _set.Egg(_time, _progressOf); break;
                case 1: _set.Baby(_egg.Steps[0], _time); break;
                case 2: _set.Creature(_egg.Steps[0], _egg.Steps[1], _time); break;
                default: _set.Life(EggEndings.After(_egg.Steps), _time, 0f); break;
            }
        }

        /// <summary>Everyone, one after the other.</summary>
        private void DrawMarch(float t, float y, float size) {
            for (int i = 0; i < EggEndings.Count; i++) {
                float x = -150f + t * _marchSpeed - i * _marchGap;
                if (x < -160f || x > Width + 160f) continue;
                float hop = MathF.Abs(MathF.Sin(t * 7f + i * 1.3f));
                _pen.F = new Frame(new Vector2(x, y - hop * 26f * size), MathF.Sin(t * 7f + i * 1.3f) * 0.07f, size);
                _set.Life((EggEnding)i, _time + i, 1f);
            }
        }

        private void DrawTools() {
            float size = MathF.Min(1.1f, MathF.Max(0f, _pop.Value));
            if (_strike > 0f) {
                Vector2 top = _cloud.Position + new Vector2(0f, 30f), end = P(0f, 230f);
                _pen.F = new Frame((top + end) / 2f, 0f, (end.Y - top.Y) / 120f);
                _pen.Alpha = MathF.Min(1f, _strike * 3f);
                Sticker(_art.Bolt);
                _pen.Alpha = 1f;
            }
            if (_puff.Value < 0.02f) return;
            var at = new Frame(_cloud.Position, 0f, size * _puff.Value * 1.15f);
            _pen.F = at;
            if (_egg.Ending == null) Outline(() => _set.Cloud(_time, _dark.Value, _rain, _spark));
            _pen.F = at;
            _set.Cloud(_time, _dark.Value, _rain, _spark);
        }

        // Someone's finger, showing how each one works.
        private void DrawFinger() {
            if (_asking is not Care care) return;
            float t = Ask(care);
            Vector2 at = care switch {
                Care.Warm => P(MathF.Sin(t * MathF.Tau * 3f) * 95f, 170f),
                Care.Water => _cloud.Position + new Vector2(40f, 26f),
                Care.Zap => _cloud.Position + new Vector2(40f, 26f),
                _ => P(MathF.Sin(t * MathF.Tau * 2f) * 80f, -10f),
            };
            float r = care == Care.Zap ? 32f - 12f * Tug(care) : 24f;
            _pen.Sb.FillCircle(at, r, new Color(Palette.Cream, 0.9f * MathF.Min(1f, MathF.Min(t, 1f - t) * 8f)));
        }

        private void DrawInterface() {
            DrawButtons();
            if (CardIsUp) {
                DrawCard();
            } else if (_egg.Steps.Count == 0) {
                float y = _height - 562f;
                Centered("SCRAMBLED", Width / 2f + 5f, y + 9f, 104f, 900f, Palette.Ink);
                Centered("SCRAMBLED", Width / 2f, y, 104f, 900f, Palette.Hex(0xFFD23F));
                if (_picked == null) Centered("Four things to do, and every order counts.", Width / 2f, y + 104f, 42f, 900f, Palette.Cream);
                DrawMedals();
            } else if (_march < 0f) {
                DrawRuns();
            }
        }

        private bool Usable(Care care) => _egg.Ending == null && _egg.CanUse(care);

        // The last three are the closest hill, the ones behind it, and the ground.
        private static readonly Era _sky = new(0x2A8E92, 0x207783, 0x195F72, 0x144960, 0x10354E, 0x5642A0, 0x27547E, 0x33245F);
        private static readonly (float X, float Y, float Size)[] _plants = [
            (-470f, -14f, 1.3f), (-380f, 8f, 1.5f), (-300f, 4f, 1.1f), (330f, 6f, 1.9f), (400f, 2f, 1.3f), (470f, -14f, 1.2f), (-440f, -96f, 1.5f), (430f, -110f, 1.2f), (260f, -104f, 1.2f),
        ];
    }
}
