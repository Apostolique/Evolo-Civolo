using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class MetroStage {
        protected override IEnumerable<float> Act(Commute move, Metro was, Metro next) => move switch {
            Commute.Go => Ride(was, next),
            Commute.GetOff => GetsOff(next),
            Commute.Milk => Milked(),
            Commute.Brake => Brakes(next),
            _ => Gets(move, next),
        };

        private IEnumerable<float> Gets(Commute item, Metro next) {
            _item.Put(_carry.X, _floor - _carry.Y);
            _gets = item;
            Vector2 to = _cow.Frame(_floor).At(item == Commute.Hat ? 196f : 40f, item == Commute.Hat ? 446f : 345f);
            _item.Go(to.X, _floor - to.Y);
            _sounds.Whoosh();
            if (item == Commute.Ticket) _sounds.Ding();
            yield return 0.28f;
            _gets = null;
            _shown = next;
            Poke(_cow);
            _sounds.Pop();
            _sounds.Moo(0.3f);
            yield return 0.35f;
        }

        private IEnumerable<float> Milked() {
            _filling = 0f;
            for (int i = 0; i < 4; i++) {
                _sounds.Splash();
                _milk.Kick(-4f);
                Poke(_cow);
                for (int j = 0; j < 7; j++) _particles.Add(new Vector2(CowX - 44f + (i % 2 == 0 ? -18f : 18f), _floor - 95f + j * 8f), new Vector2(0f, 260f), 0.18f, 7f, Color.White);
                _filling = (i + 1) / 4f;
                yield return 0.17f;
            }
            _milk.Target = 0f;
            _sounds.Moo(0.2f);
            yield return 0.4f;
            _filling = 0f;
        }

        private IEnumerable<float> GetsOff(Metro next) {
            _sounds.Moo();
            _cow.X.Target = DoorX - 120f;
            for (float t = 0f; t < 0.6f; t += 1f / 60f) {
                _walk = t * 14f;
                yield return 1f / 60f;
            }
            _walk = 0f;
            _sounds.Whoosh();
            _end = next.End;
            _steps = 0f;
            for (; _steps < 1f; _steps += 1f / 36f) yield return 1f / 60f;
            _steps = 1f;
            _sounds.Pop();
            if (next.End == MetroEnding.GreenerPastures) {
                _sounds.Shine();
                _particles.Burst(new Vector2(DoorX, _floor - 200f), 30, 420f, 1.3f, 11f, Palette.Hex(0xFF8A3D), 400f);
                _particles.Burst(new Vector2(DoorX, _floor - 200f), 30, 420f, 1.3f, 11f, Color.White, 400f);
            }
            yield return 0.5f;
            if (next.End != MetroEnding.GreenerPastures) _sounds.Ding();
            _sounds.Moo(0.1f);
        }

        private IEnumerable<float> Brakes(Metro next) {
            _ajar = 1f;
            _sounds.Tick();
            _doors.Target = 0f;
            yield return 0.35f;
            foreach (float wait in Rolls(_shown.Stop, _shown.Stop + 0.5f, 0.7f, In)) yield return wait;
            _sounds.Creak();
            _sounds.Shriek(-0.2f);
            _end = next.End;
            _cow.Go(760f, 440f, 2.95f);
            _man.Go(1030f, 470f, -1.2f);
            _shake = 14f;
            yield return 0.3f;
            _sounds.Boom();
            _shake = 24f;
            _particles.Burst(new Vector2(880f, _floor - 200f), 26, 520f, 1f, 12f, Palette.Cream, 900f);
            yield return 0.5f;
            _sounds.Moo(-0.4f);
        }

        private IEnumerable<float> Rolls(float from, float to, float length, Func<float, float> ease) {
            float beat = 0f;
            for (float t = 0f; t < length; t += 1f / 60f) {
                _track = MathHelper.Lerp(from, to, ease(t / length));
                beat += 1f / 60f;
                if (beat > 0.22f) {
                    beat = 0f;
                    _sounds.Thud(0.6f);
                    _shake = MathF.Max(_shake, 4f);
                }
                yield return 1f / 60f;
            }
            _track = to;
        }

        private IEnumerable<float> Ride(Metro was, Metro next) {
            bool checks = was.Stop == Metro.Museum;
            if (checks) {
                // All aboard.
                _inspectorStop = null;
                _inspector.Go(905f, 0f);
                _sounds.Whoosh();
                yield return 0.35f;
            }
            _doors.Target = 0f;
            _sounds.Ding();
            yield return 0.4f;
            _sounds.Thud(0.2f);

            float half = was.Stop + 0.5f;
            if (was.Stop == Metro.Stops - 1) {
                foreach (float wait in Rolls(was.Stop, Metro.Stops, 1.8f, Smooth)) yield return wait;
                _end = next.End;
                _doors.Target = 1f;
                _sounds.Creak();
                yield return 0.5f;
                _sounds.Moo(-0.5f);
                yield break;
            }

            foreach (float wait in Rolls(was.Stop, half, 0.7f, In)) yield return wait;
            // Lunch.
            _meal = was.Meal ?? Commute.Go;
            _bite = 0f;
            _shown = next with { Stop = was.Stop, Milk = was.Milk, End = null };
            for (int i = 0; i < 4; i++) {
                _sounds.Crack();
                _bite = (i + 1) / 4f;
                _particles.Burst(Mouth, 6, 220f, 0.6f, 7f, CrumbOf(was.Meal), 700f);
                yield return 0.15f;
            }
            if (next.End == MetroEnding.DressDown) {
                _meal = null;
                _end = next.End;
                _sounds.Shriek();
                Poke(_man);
                _shake = 6f;
                yield return 0.5f;
                _sounds.Moo();
                yield break;
            }
            _milk.Target = next.Milk;
            _sounds.Boing(-0.3f);
            yield return 0.25f;
            _meal = null;

            if (next.End == MetroEnding.MilkRun) {
                _shake = 8f;
                _sounds.Creak();
                yield return 0.3f;
                _sounds.Splash();
                _sounds.Moo(0.5f);
                _end = next.End;
                _milk.Target = 0f;
                _shake = 14f;
                _flood.Target = 1f;
                _cow.Go(CowX + 60f, 170f, 0.1f);
                _man.Go(ManX + 30f, 210f, -0.12f);
                for (int i = 0; i < 20; i++) {
                    _particles.Burst(new Vector2(CowX - 40f, _floor - 120f), 4, 620f, 0.8f, 12f, Color.White, 900f);
                    yield return 0.04f;
                }
                yield break;
            }
            if (checks) {
                foreach (float wait in Checks(next)) yield return wait;
                if (next.End != null) yield break;
            }
            foreach (float wait in Rolls(half, was.Stop + 1, 0.8f, Out)) yield return wait;
            _shown = next;
            _sounds.Creak();
            _doors.Target = 1f;
            yield return 0.35f;
            if (checks) {
                _inspectorStop = Metro.Museum + 1;
                _inspector.Go(905f, 30f);
            }
        }

        private IEnumerable<float> Checks(Metro next) {
            _inspector.X.Target = 760f;
            _sounds.Tick();
            yield return 0.35f;
            _arm.Target = 0.5f;
            _sounds.Beep(-0.3f);
            yield return 0.6f;
            if (next.End == MetroEnding.FareDodger) {
                _shake = 6f;
                _sounds.Beep(-0.6f);
                yield return 0.3f;
                _doors.Target = 1f;
                _inspector.Go(480f, 0f);
                _sounds.Whoosh();
                yield return 0.25f;
                _end = next.End;
                _steps = 0f;
                for (; _steps < 1f; _steps += 1f / 26f) yield return 1f / 60f;
                _steps = 1f;
                _sounds.Thud();
                _sounds.Moo(-0.3f);
                yield return 0.3f;
                yield break;
            }
            if (next.End == MetroEnding.HolyCow) {
                _sounds.Ding();
                yield return 0.35f;
                _gasp = true;
                _sounds.Shriek(-0.1f);
                _arm.Target = 1f;
                _shake = 5f;
                yield return 0.5f;
                _sounds.Moo();
                _end = next.End;
                _inspector.Go(1010f, 66f, -1.5f);
                yield return 0.3f;
                _gasp = false;
                _sounds.Thud();
                _shake = 12f;
                yield return 0.4f;
                yield break;
            }
            _arm.Target = 1f;
            _sounds.Ding();
            _sounds.Moo(0.1f);
            Poke(_cow);
            yield return 0.55f;
            _arm.Target = 0f;
            _inspector.X.Target = 905f;
        }

        private static Color CrumbOf(Commute? meal) => meal switch {
            Commute.Flowers => Palette.Hex(0xE8507E),
            Commute.Broom => Palette.Hex(0xF2C14E),
            Commute.Ticket => Palette.Hex(0xFFD23F),
            Commute.Hat => Palette.Hex(0x6B4A8A),
            Commute.Paper => Palette.Hex(0xF1EBDD),
            _ => Palette.Hex(0x8A5636),
        };

        private Commute? _gets, _meal;
        private float _bite, _filling, _steps = 1f;
        private bool _gasp;
    }
}
