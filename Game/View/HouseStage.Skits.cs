using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameProject {
    // Each script gives back how many seconds to wait before it goes on.
    public partial class HouseStage {
        private const float _others = -1f;

        private void Run(IEnumerable<float> script) => _scripts.Add(new Script { Steps = script.GetEnumerator() });

        private void UpdateScripts(float dt) {
            foreach (Actor who in new[] { _cat, _cook, _grandpa, _kid, _ghost, _mouse, _cheese }) who.Update(dt);

            for (int i = 0; i < _scripts.Count; i++) {
                Script script = _scripts[i];
                script.Wait -= dt;
                while (script.Wait <= 0f && !(script.WaitsForOthers && _scripts.Count > 1)) {
                    script.WaitsForOthers = false;
                    if (!script.Steps.MoveNext()) {
                        _scripts.Remove(script);
                        i--;
                        break;
                    }
                    script.WaitsForOthers = script.Steps.Current == _others;
                    script.Wait = MathF.Max(0f, script.Wait) + MathF.Max(0f, script.Steps.Current);
                }
            }
            if (_scripts.Count == 0) _rush = false;
        }

        /// <summary>A whole hour: what the player did, then what everyone else does.</summary>
        private IEnumerable<float> Play(Prank move, House was, House hit, House next) {
            foreach (float wait in Act(move, was, hit)) yield return wait;
            yield return _others;
            _shown = hit;
            Settle();
            // A bell is enough for that one.
            if (!hit.Won && move.Trick != Trick.Clock) _sounds.Chime(_night.Moves.Count - 1);

            yield return 0.12f;
            foreach (float wait in Hour(hit, next)) yield return wait;

            while (_night.GoOn(out House before)) {
                yield return 0.2f;
                foreach (float wait in Hour(before, _night.House)) yield return wait;
            }

            if (_night.Ending is not HouseEnding ending) yield break;
            if (ending == HouseEnding.GoodMorning) {
                _dawn.Target = 1f;
                yield return 1.8f;
            }
            yield return ending == HouseEnding.Boo ? 1.6f : 1f;
            Announce(ending);
        }

        private IEnumerable<float> Hour(House was, House next) {
            if (next.Cat != was.Cat) {
                Vector2 to = CatSpot((Room)next.Cat);
                Run(CatStrolls(to));
            }
            if (next.Kid != was.Kid) Run(KidLooksAround(next));
            if (next.Fire != was.Fire) Run(GrandpaLightsTheFire());
            else if (next.Door != was.Door) Run(GrandpaShutsTheDoor());
            yield return _others;
            _shown = next;
            Settle();
        }

        private IEnumerable<float> Act(Prank move, House was, House hit) => move.Trick switch {
            Trick.Cat => CatLands(move.Room),
            Trick.Cheese => CheeseLands(move.Room, was, hit),
            Trick.Ghost => Haunt(move.Room, was, hit),
            Trick.Lightning => Strike(was, hit),
            Trick.Rain => RainFalls(was),
            Trick.Clock => TheClockStrikes(was, hit),
            Trick.Door => TheDoorOpens(),
            _ => [],
        };

        private IEnumerable<float> CatLands(Room room) {
            Vector2 to = CatSpot(room);
            _shown = _shown with { Cat = (Cat)room };
            _cat.At = new Vector2(_held.X, _ground - _held.Y - 70f);
            yield return Go(_cat, 1300f, to);
            _cat.Left = false;
            _sounds.Meow(0.1f);
            Puff(to, 6);
            yield return 0.25f;
        }
        private IEnumerable<float> CatStrolls(Vector2 to) {
            yield return Walk(_cat, 330f, to);
        }

        private IEnumerable<float> CheeseLands(Room room, House was, House hit) {
            Vector2 at = CheeseSpot(room);
            _shown = _shown with { Cheese = false };
            _cheese.At = new Vector2(_held.X, _ground - _held.Y);
            _cheese.Shown = true;
            yield return Go(_cheese, 1300f, at);
            _sounds.Thud(0.6f);
            Puff(at, 5);
            yield return 0.15f;

            _mouse.Shown = true;
            _mouse.At = _mouseHole;
            float way = Walk(_mouse, 620f, at - new Vector2(34f, 0f));
            _sounds.Tick();

            if (hit.Mouse == Mouse.Eaten) {
                yield return way * 0.65f;
                _sounds.Meow();
                yield return Walk(_cat, 900f, at) + 0.05f;
                // Nobody sees what's going on in there.
                for (int i = 0; i < 5; i++) {
                    Puff(at + new Vector2(Particles.Range(-50f, 50f), 30f), 9);
                    _sounds.Thud(0.2f + i * 0.1f);
                    _shake = 6f;
                    yield return 0.11f;
                }
                _mouse.Shown = false;
                _cheese.Shown = false;
                _shown = _shown with { Mouse = Mouse.Eaten };
                _fat.Target = 1f;
                yield return 0.3f;
                _sounds.Quack();
                yield return 0.4f;
                yield break;
            }

            yield return way;
            if (hit.Cook != was.Cook) {
                _cook.Left = true;
                yield return 0.25f;
                _cook.Fright = 1f;
                _sounds.Shriek();
                Hop(_cook);
                yield return 0.55f;
                _mouse.Shown = false;
                _cheese.Shown = false;
                if (hit.Cook == Cook.Out) {
                    foreach (float wait in RunsAway(_cook, 640f)) yield return wait;
                } else {
                    yield return Walk(_cook, 700f, new Vector2(_doorway.X + 45f, 0f));
                    _sounds.Boom();
                    _shake = 20f;
                    Puff(new Vector2(_doorway.X, 100f), 14);
                    _shown = _shown with { Cook = Cook.KnockedOut };
                    _cook.Fright = 0f;
                    yield return Go(_cook, 300f, _doormat) + 0.5f;
                }
                yield break;
            }

            for (int i = 0; i < 4; i++) {
                _sounds.Tick();
                _particles.Burst(P(at.X, at.Y + 14f), 3, 120f, 0.4f, 5f, Palette.LavaHot, 500f);
                yield return 0.14f;
            }
            _cheese.Shown = false;
            _hearts = _mouse;
            _heartTime = 0f;
            _sounds.Pop(0.5f);
            yield return 0.7f;
            yield return Walk(_mouse, 520f, _mouseHole);
            _mouse.Shown = false;
        }

        private IEnumerable<float> Strike(House was, House hit) {
            MakeBolt(_cloudAt + new Vector2(0f, 30f), P(_chimney, _chimneyTop));
            _sounds.Zap();
            _flash = 1f;
            _shake = 14f;
            _boltTime = 0f;
            _particles.Burst(P(_chimney, _chimneyTop), 22, 520f, 0.5f, 8f, Palette.LavaHot, 500f);
            if (!was.Lights) {
                yield return 0.7f;
                yield break;
            }
            _light.Set(0.1f);
            _light.Target = 0f;
            yield return 0.12f;
            _light.Set(1f);
            yield return 0.09f;
            _shown = _shown with { Lights = false };
            _light.Set(0.6f);
            _light.Target = 0f;
            _sounds.Buzz();
            yield return 0.15f;

            if (hit.Cat != was.Cat) {
                _sounds.Meow(0.7f);
                Hop(_cat);
                Run(hit.Cat == Cat.Out ? RunsAway(_cat, 820f) : CatHides());
            }
            if (hit.Kid != was.Kid) {
                yield return 0.3f;
                _kid.Fright = 1f;
                if (hit.Kid == Kid.Out) {
                    _shown = _shown with { Kid = Kid.Out };
                    _kid.Shown = true;
                    _sounds.Shriek(0.6f);
                    Run(RunsAway(_kid, 700f));
                } else {
                    _sounds.Shriek(0.6f);
                    if (was.Kid != Kid.Awake) yield return Walk(_kid, 600f, _bed);
                    _shown = _shown with { Kid = Kid.Hiding };
                    _kid.Fright = 0f;
                }
            }
            yield return 0.5f;
        }
        private IEnumerable<float> CatHides() {
            yield return Walk(_cat, 900f, _behindTheChair);
            _shown = _shown with { Cat = Cat.Hiding };
        }

        private IEnumerable<float> RainFalls(House was) {
            _sounds.Rain();
            for (int i = 0; i < 24; i++) {
                for (int j = 0; j < 4; j++) {
                    Vector2 from = _cloudAt + new Vector2(Particles.Range(-90, 90), 30);
                    Vector2 to = j == 0 ? P(_chimney, _chimneyTop) : P(570f + Particles.Range(-190f, 190f), 850f);
                    _particles.Add(from, (to - from) / 0.3f, 0.3f, 4f, Palette.WaterLight, streak: true);
                }
                if (i == 12 && was.Fire) {
                    _fire.Target = 0f;
                    _shown = _shown with { Fire = false };
                    _sounds.Sizzle();
                    _particles.Burst(P(_chimney, 60f), 18, 170f, 1.2f, 16f, new Color(Palette.Cream, 0.6f), -200f, 16f);
                    Hop(_grandpa);
                }
                yield return 0.035f;
            }
            yield return 0.35f;
        }

        private IEnumerable<float> TheClockStrikes(House was, House hit) {
            _ringing = true;
            _dial = MathF.Sign(_dial);
            for (int i = 0; i < 3; i++) {
                _sounds.Bong();
                _shake = 7f;
                _bongTime = 0f;
                if (i == 1 && hit.Kid != was.Kid) {
                    _shown = _shown with { Kid = hit.Kid };
                    _sounds.Pop();
                }
                if (hit.Ghost != was.Ghost) _lid.Velocity += 5f + 3f * i;
                yield return 0.42f;
            }
            _ringing = false;
            _dial = 0f;
            if (hit.Ghost == was.Ghost) yield break;

            _lid.Target = 1f;
            _sounds.Boo();
            _shown = _shown with { Ghost = Ghost.Awake };
            _ghost.Shown = true;
            _ghost.At = new Vector2(_aboveTheTrunk.X, _attic + 40f);
            Puff(_ghost.At, 10);
            yield return Go(_ghost, 160f, _aboveTheTrunk) + 0.2f;
            _lid.Target = 0f;
        }

        private IEnumerable<float> TheDoorOpens() {
            _shown = _shown with { Door = true };
            _door.Set(_pull);
            _pull = 0f;
            _door.Target = 1f;
            _sounds.Creak();
            yield return 0.5f;
        }

        private IEnumerable<float> Haunt(Room room, House was, House hit) {
            _ghost.At = new Vector2(_held.X, _ground - _held.Y);
            yield return Go(_ghost, 700f, GhostSpot(room));

            if (hit.Ghost == Ghost.Faded) {
                _sounds.Sizzle();
                // It thought it was being very scary.
                _ghost.Fright = 1f;
                for (int i = 0; i < 20; i++) {
                    _fade = i / 20f;
                    _particles.Burst(P(_ghost.At), 2, 160f, 0.7f, 8f, new Color(Palette.Cream, 0.8f), -120f);
                    yield return 0.05f;
                }
                _ghost.Shown = false;
                _fade = 0f;
                yield return 0.3f;
                yield break;
            }

            _ghost.Fright = 1f;
            _sounds.Boo();
            yield return 0.35f;
            if (hit.Grandpa == was.Grandpa) {
                // Nobody's home.
                yield return 0.5f;
                _ghost.Fright = 0f;
                yield return Go(_ghost, 700f, _aboveTheTrunk);
                yield break;
            }

            _grandpa.Fright = 1f;
            _grandpa.At = new Vector2(_grandpa.At.X, 0f);
            _shown = _shown with { Grandpa = false };
            _sounds.Shriek(-0.5f);
            _shake = 10f;
            Hop(_grandpa);
            yield return 0.6f;
            _door.Target = 1f;
            foreach (float wait in RunsAway(_grandpa, 600f)) yield return wait;
            _ghost.Fright = 0f;
            if (!hit.Won) {
                yield return Go(_ghost, 700f, _aboveTheTrunk);
                yield break;
            }

            _sounds.Won();
            _party.Target = 1f;
            _light.Target = 0.55f;
            for (int i = 0; i < 6; i++) {
                Color c = i % 3 == 0 ? Palette.LavaHot : i % 3 == 1 ? Palette.WaterLight : Palette.Hex(0xFF7FA5);
                _particles.Burst(P(220f + i * 140f, 120f + i % 3 * 270f), 14, 600f, 1.3f, 11f, c, 300f);
                yield return 0.1f;
            }
        }

        private IEnumerable<float> KidLooksAround(House next) {
            switch (next.Kid) {
                case Kid.Ladder:
                    _shown = _shown with { Kid = Kid.Ladder };
                    _kid.At = new Vector2(_bed.X - 60f, _upstairs);
                    yield return Go(_kid, 240f, _byTheLadder);
                    _kid.Left = true;
                    break;
                case Kid.Climbing:
                    _shown = _shown with { Kid = Kid.Climbing };
                    yield return Go(_kid, 240f, new Vector2(_ladder, _upstairs), _upTheLadder);
                    break;
                case Kid.Friend:
                    yield return Go(_kid, 240f, new Vector2(_ladder, _attic), _teaParty);
                    _ghost.Left = false;
                    yield return Go(_ghost, 420f, _acrossTheTable) + 0.1f;
                    _shown = _shown with { Kid = Kid.Friend, Ghost = Ghost.Friend };
                    _hearts = _kid;
                    _heartTime = 0f;
                    _sounds.Pop(0.4f);
                    yield return 0.6f;
                    break;
            }
        }

        private IEnumerable<float> GrandpaLightsTheFire() {
            _grandpa.At = new Vector2(_grandpa.At.X, 0f);
            yield return Go(_grandpa, 280f, new Vector2(_chimney - 75f, 0f)) + 0.15f;
            _grandpa.Left = false;
            _shown = _shown with { Fire = true };
            _fire.Target = 1f;
            _sounds.Shine();
            _particles.Burst(P(_chimney, 40f), 12, 260f, 0.5f, 7f, Palette.LavaHot, 200f);
            yield return 0.35f;
            yield return Go(_grandpa, 280f, new Vector2(_inTheChair.X, 0f));
        }
        private IEnumerable<float> GrandpaShutsTheDoor() {
            _grandpa.At = new Vector2(_grandpa.At.X, 0f);
            yield return Go(_grandpa, 300f, new Vector2(_doorway.X + 50f, 0f)) + 0.1f;
            _shown = _shown with { Door = false };
            _door.Target = 0f;
            _sounds.Creak();
            yield return 0.28f;
            _sounds.Thud(-0.2f);
            _shake = 5f;
            yield return Go(_grandpa, 300f, new Vector2(_inTheChair.X, 0f));
        }

        /// <summary>Through the house, out the door, and off the screen.</summary>
        private IEnumerable<float> RunsAway(Actor who, float speed) {
            yield return Walk(who, speed, _doorway);
            who.At = _porch;
            _sounds.Whoosh();
            yield return Go(who, speed * 0.7f, _faraway);
            who.Shown = false;
        }

        /// <summary>Goes straight there, and returns how long it takes.</summary>
        private static float Go(Actor who, float speed, params ReadOnlySpan<Vector2> path) {
            who.Path.Clear();
            who.Speed = speed;
            float length = 0f;
            Vector2 at = who.At;
            foreach (Vector2 to in path) {
                length += Vector2.Distance(at, to);
                who.Path.Enqueue(to);
                at = to;
            }
            return length / speed;
        }
        /// <summary>Same, but takes the ladder to get to another floor.</summary>
        private static float Walk(Actor who, float speed, Vector2 to) {
            float from = Floor(who.At.Y), floor = Floor(to.Y);
            if (from == floor) return Go(who, speed, to);
            return Go(who, speed, new Vector2(_ladder, from), new Vector2(_ladder, floor), to);

            static float Floor(float y) => y >= _attic - 5f ? _attic : y >= _upstairs - 5f ? _upstairs : 0f;
        }
        private void Hop(Actor who) {
            _hopper = who;
            _hopTime = 0f;
        }
        private void Puff(Vector2 at, int count) => _particles.Burst(P(at), count, 170f, 0.5f, 10f, new Color(Palette.Cream, 0.7f), 0f, 10f);

        private void MakeBolt(Vector2 from, Vector2 to) {
            for (int i = 0; i < _bolt.Length; i++) {
                float jag = i == 0 || i == _bolt.Length - 1 ? 0f : 24f;
                _bolt[i] = Vector2.Lerp(from, to, i / (_bolt.Length - 1f)) + new Vector2(Particles.Range(-jag, jag), 0f);
            }
        }

        private class Script {
            public IEnumerator<float> Steps;
            public float Wait;
            public bool WaitsForOthers;
        }

        private readonly List<Script> _scripts = [];
        private readonly Actor _cheese = new();
        private readonly Vector2[] _bolt = new Vector2[6];
        private float _boltTime = 1f, _bongTime = 1f;
        private Actor _hopper, _hearts;
        private float _hopTime = 1f, _heartTime = 9f;
        private float _fade;
        private bool _rush, _ringing;
    }
}
