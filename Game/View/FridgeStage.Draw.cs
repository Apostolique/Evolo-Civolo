using System;
using Apos.Shapes;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class FridgeStage {
        public override void DrawSky(Matrix view) {
            _skyIsOld = false;
            _pen.Sb.Begin(view);
            _pen.Alpha = 1f;
            _pen.Sb.FillRectangle(new Vector2(-4000f, -200f), new Vector2(9000f, 5000f), Palette.Hex(0x1F6472));
            for (int i = -14; i < 24; i++) {
                float x = i * 120f - 30f;
                _pen.Sb.FillLine(new Vector2(x, -200f), new Vector2(x, _floor), 2f, Palette.Hex(0x1A5563));
            }
            for (float y = _floor - 60f; y > -120f; y -= 120f) _pen.Sb.FillLine(new Vector2(-4000f, y), new Vector2(5000f, y), 2f, Palette.Hex(0x1A5563));
            for (int i = -7; i < 12; i++) {
                for (int k = 0; k < 12; k++) {
                    if ((i * 7 + k * 5) % 9 != 0) continue;
                    _pen.F = new Frame(new Vector2(i * 120f + 30f, _floor - 120f - k * 120f), 0f, 0.55f);
                    _art.Heart(2.6f, Palette.Hex(0x2F7F8A));
                }
            }

            _pen.Sb.FillRectangle(new Vector2(-4000f, _floor - 26f), new Vector2(9000f, 4000f), Palette.Hex(0x3B2346));
            _pen.Sb.FillRectangle(new Vector2(-4000f, _floor - 48f), new Vector2(9000f, 24f), Palette.Hex(0x12414F));
            _pen.Sb.FillRectangle(new Vector2(-4000f, _floor - 26f), new Vector2(9000f, 92f), Palette.Hex(0xE8C48A));
            for (int i = -20; i < 32; i++) {
                if (i % 2 == 0) _pen.Sb.FillRectangle(new Vector2(i * 92f, _floor - 26f), new Vector2(92f, 46f), Palette.Hex(0xC98F5E));
                else _pen.Sb.FillRectangle(new Vector2(i * 92f, _floor + 20f), new Vector2(92f, 46f), Palette.Hex(0xC98F5E));
            }
            _pen.Sb.FillRectangle(new Vector2(-4000f, _floor + 66f), new Vector2(9000f, 14f), Palette.Hex(0x7A4A4E));
            _pen.Sb.End();
        }

        public override void Draw(Matrix view) {
            Vector2 shake = _shake < 0.3f ? Vector2.Zero : new Vector2(MathF.Sin(_time * 71f), MathF.Cos(_time * 83f)) * _shake;
            float size = MathF.Max(0.001f, _pop.Value);
            Matrix pop =
                Matrix.CreateTranslation(-Width / 2f, -_floor, 0f) *
                Matrix.CreateScale(size, size, 1f) *
                Matrix.CreateTranslation(Width / 2f + shake.X, _floor + shake.Y, 0f);

            _pen.Alpha = 1f;
            _pen.Sb.Begin(pop * view);
            DrawEveryone();
            _pen.Sb.End();

            _pen.Sb.Begin(view);
            _particles.Draw(_pen);
            DrawHeld();
            DrawFinger();
            _pen.Sb.End();

            _pen.Sb.Begin(view);
            DrawInterface();
            _pen.Sb.End();
        }

        private void DrawEveryone() {
            float dark = MathHelper.Clamp(_dark.Value, 0f, 1f);
            bool everywhere = _end == FridgeEnding.LightsOut;
            // Toys by day.
            float alive = dark > 0.5f || _end != null ? _time : 0f;

            _pen.F = new Frame(new Vector2(0f, _floor));
            _set.Body(MathHelper.Clamp(_warm.Value, 0f, 1f), MathHelper.Clamp(_melt.Value, 0f, 1f));
            DrawDial();
            DrawBulb(dark);
            DrawDoor();

            bool sled = _end == FridgeEnding.BreadSled;
            if (!sled) DrawPenguin(alive);
            if (!_breadIsGone && _grab != Grab.Bread) DrawBread();
            if (_breadIsGone) {
                for (int i = 0; i < 9; i++) _pen.Sb.FillCircle(new Vector2(590f + i * 17f, _floor - FridgeSprites.Bottom - 4f - i * 7 % 5), 5f + i % 3 * 2f, Palette.Hex(0xF6BE6A));
            }
            if (sled) DrawPenguin(alive);
            DrawMouse(alive);
            DrawTruck(alive);
            if (_end == FridgeEnding.PastItsDate) DrawMilk();
            DrawFlood();

            if (dark < 0.01f) return;
            Color night = new(Palette.Hex(0x140F2E), (everywhere ? 0.64f : 0.74f) * dark);
            if (everywhere) _pen.Sb.FillRectangle(new Vector2(-4000f, -400f), new Vector2(9000f, 6000f), night);
            else _pen.Sb.FillRectangle(new Vector2(72f, _floor - FridgeSprites.Top + 34f), new Vector2(FridgeSprites.Front - 72f, FridgeSprites.Top - 34f - FridgeSprites.Bottom), night);
            if (_party) DrawParty(dark);
            if (dark < 0.5f) return;

            Eyes(_penguin.Frame(_floor).At(0f, 118f + Dance(0f)), 15f);
            Eyes(_truck.Frame(_floor).At(97f, 142f), 9f, 7f);
            Eyes(MousePose.At + new Vector2(38f, -36f - Dance(1f)), 9f, 7f);
            if (_mold.Value > 0.5f) for (int i = -1; i <= 1; i++) Eyes(_bread.Frame(_floor).At(i * 62f, 62f - Math.Abs(i) * 12f), 0.01f, 20f);

            void Eyes(Vector2 at, float apart, float size = 9f) {
                _pen.F = new Frame(at);
                _set.Eyes(_time + at.X * 0.01f, apart, size);
            }
        }
        /// <summary>There's nobody to see it.</summary>
        private float Dance(float who) => _party ? MathF.Abs(MathF.Sin(_time * 5f + who)) * 24f : 0f;
        private void DrawParty(float dark) {
            ReadOnlySpan<Color> colors = [Palette.Hex(0xFF5FA2), Palette.Hex(0x4FD8F0), Palette.Hex(0xFFD23F), Palette.Hex(0x7BE07B)];
            for (int i = 0; i < 4; i++) {
                float a = _time * (1.1f + i * 0.2f) + i * 1.7f;
                var at = new Vector2(540f + MathF.Cos(a) * (230f + i * 50f), _floor - 420f + MathF.Sin(a * 1.3f) * 340f);
                _pen.Sb.FillCircle(at, 130f, new Color(colors[i], 0.26f * dark));
                _pen.Sb.FillCircle(at, 84f, new Color(colors[i], 0.22f * dark));
            }
        }

        private void DrawDial() {
            _pen.F = new Frame(DialAt);
            if (Usable) Outline(() => _set.Dial(0f));
            _set.Dial(MathHelper.Clamp(_dial.Value, -0.1f, 1.1f));
        }
        private void DrawBulb(float dark) {
            bool gone = _end == FridgeEnding.LightsOut;
            if (gone && dark > 0.5f) return;
            float pull = _grab == Grab.Bulb ? MathHelper.Clamp((Hand.Y - _from.Y) * 0.2f, 0f, 24f) : _poked == Who.Bulb ? Hop(_pokeTime / 0.3f) * 10f : 0f;
            _pen.F = new Frame(BulbAt + new Vector2(0f, pull), MathF.PI, 1.1f);
            if (Usable) Outline(() => _art.Bulb(false, false));
            _art.Bulb(dark < 0.5f, false);
        }
        private void DrawDoor() {
            float open = MathHelper.Clamp(_door.Value, 0f, 1.05f);
            _pen.F = new Frame(new Vector2(0f, _floor));
            if (Usable) Outline(() => _set.Panel(open));
            _set.Panel(open);
            if (open > 0.25f) {
                if (_shown.HasCheese && _grab != Grab.Cheese) {
                    _pen.F = new Frame(CheeseSpot - new Vector2(0f, 34f * Tug(Chore.CheeseToMouse) + Poked(Who.Cheese)), 0f, 0.5f + 0.5f * open);
                    if (Usable) Outline(_set.Cheese);
                    _set.Cheese();
                }
                if (_end != FridgeEnding.PastItsDate) DrawMilk();
                if (_shown.HasSauce && _grab != Grab.Sauce) {
                    float shiver = _poked == Who.Sauce && _shown.SauceIsFrozen && _pokeTime < 0.4f ? MathF.Sin(_time * 70f) * 4f : 0f;
                    _pen.F = new Frame(SauceSpot + new Vector2(shiver, -34f * Tug(Chore.SauceToTruck) - (_shown.SauceIsFrozen ? 0f : Poked(Who.Sauce))), 0f, 0.5f + 0.5f * open);
                    if (Usable && !_shown.SauceIsFrozen) Outline(_set.Sauce);
                    _set.Sauce();
                    _set.Ice(104f, 152f, MathHelper.Clamp(_sauceIce.Value, 0f, 1f));
                }
            }
            _pen.F = new Frame(new Vector2(0f, _floor));
            _set.Rails(open);
        }
        private void DrawMilk() {
            bool alive = _end == FridgeEnding.PastItsDate;
            Vector2 at = alive ? _milk.At(_floor) : DoorSpot(0.77f, FridgeSprites.PanelTop);
            _pen.F = new Frame(at - new Vector2(0f, Poked(Who.Milk)), 0f, alive ? 1.5f : 0.5f + 0.42f * MathHelper.Clamp(_door.Value, 0f, 1f));
            _set.Milk(_time, Fridge.Length - _shown.Nights, MathHelper.Clamp(_age.Value, 0f, 1f), alive ? 1f : 0f);
        }

        private void DrawPenguin(float t) {
            FridgeSprites.Bird mood = _end switch {
                FridgeEnding.Meltdown => FridgeSprites.Bird.Fire,
                FridgeEnding.BreadSled or FridgeEnding.IceCreamTruck or FridgeEnding.LightsOut => FridgeSprites.Bird.Happy,
                _ => _shown.PenguinIsOut ? FridgeSprites.Bird.Hot : FridgeSprites.Bird.Cool,
            };
            float flap = mood is FridgeSprites.Bird.Fire or FridgeSprites.Bird.Happy ? 0.6f + 0.4f * MathF.Sin(_time * 9f) : t > 0f ? 0.25f + 0.25f * MathF.Sin(t * 6f) : 0f;
            _pen.F = new Frame(_penguin.At(_floor) - new Vector2(0f, Poked(Who.Penguin) + Dance(0f)), _penguin.A.Value, 1.05f);
            _set.Penguin(mood == FridgeSprites.Bird.Hot ? _time : t, flap, mood);
            if (_end == FridgeEnding.IceCreamTruck) {
                _pen.F = new Frame(_penguin.At(_floor) + new Vector2(-84f, -100f), MathF.PI, 0.7f);
                _art.IceCream(0f);
            }
        }
        private void DrawMouse(float t) {
            FridgeSprites.Rodent mood = _end == FridgeEnding.HotStuff ? FridgeSprites.Rodent.Fire
                : _fat.Value > 0.4f ? FridgeSprites.Rodent.Full : FridgeSprites.Rodent.Hungry;
            var (at, flip) = MousePose;
            float run = _mouseRuns || MathF.Abs(_mouse.X.Target - _mouse.X.Value) > 6f ? 1f : 0f;
            _pen.F = new Frame(at - new Vector2(0f, Poked(Who.Mouse) + Dance(1f)), 0f, 1.05f, flip);
            _set.Mouse(t, run, MathF.Max(0f, _fat.Value), mood);
        }
        private void DrawBread() {
            float hop = 24f * Tug(Chore.BreadToShelf) + Poked(Who.Bread);
            _pen.F = new Frame(_bread.At(_floor) - new Vector2(0f, _shown.HasRamp ? 0f : hop), _bread.A.Value);
            if (Usable && !_shown.HasRamp) Outline(Loaf);
            Loaf();
        }
        private void Loaf() => _set.Bread(_time, MathF.Max(0f, _bend.Value), MathHelper.Clamp(_hard.Value, 0f, 1f), MathF.Max(0f, _mold.Value));

        private void DrawTruck(float t) {
            FridgeSprites.Driver driver = _end switch {
                FridgeEnding.DropOff or FridgeEnding.TooFresh => _scripts.Any && !CardIsUp && _truck.A.Value < 0.5f ? FridgeSprites.Driver.Scared : FridgeSprites.Driver.Dizzy,
                FridgeEnding.FoodComa => FridgeSprites.Driver.Stuffed,
                FridgeEnding.Meltdown or FridgeEnding.ScienceProject => FridgeSprites.Driver.Scared,
                FridgeEnding.SpecialDelivery => FridgeSprites.Driver.Happy,
                _ => FridgeSprites.Driver.Toy,
            };
            float shiver = _poked == Who.Truck && _pokeTime < 0.35f ? MathF.Sin(_time * 70f) * 4f : 0f;
            float rumble = _shown.IsSpicy && _end == null ? MathF.Sin(_time * 50f) * 1.5f : 0f, party = Dance(2f) * 0.5f;
            _pen.F = new Frame(_truck.At(_floor) + new Vector2(_pull.Value + shiver, rumble - party), _truck.A.Value);
            bool spicy = _shown.IsSpicy, cone = _end == FridgeEnding.IceCreamTruck;
            float roll = _truck.X.Value + _pull.Value;
            if (Usable && spicy) Outline(() => _set.Truck(t, roll, driver, false));
            _set.Truck(_time, roll, driver, spicy, cone);
            _set.Ice(318f, 206f, MathHelper.Clamp(_truckIce.Value, 0f, 1f));
            if (_end == FridgeEnding.FoodComa) {
                for (int i = 0; i < 2; i++) {
                    float p = (_time * 0.45f + i * 0.5f) % 1f;
                    _pen.F = new Frame(_truck.At(_floor) + new Vector2(130f + p * 36f, -190f - p * 60f), 0f, 1f + p * 0.7f);
                    _art.Zed(1f, new Color(Palette.Ink, 0.9f * MathF.Min(1f, MathF.Min(p, 1f - p) * 5f)));
                }
            }
        }

        private void DrawFlood() {
            if (_flood.Value < 0.01f) return;
            float high = 96f * _flood.Value;
            var water = new Color(Palette.Water, 0.72f);
            _pen.Sb.FillRectangle(new Vector2(72f, _floor - FridgeSprites.Bottom - high), new Vector2(FridgeSprites.Front - 72f, high), water);
            for (int i = 0; i < 9; i++) _pen.Sb.FillEllipse(new Vector2(110f + i * 76f, _floor - FridgeSprites.Bottom - high), 34f, 7f + 3f * MathF.Sin(_time * 3f + i), Palette.WaterLight);
            _pen.Sb.FillEllipse(new Vector2(840f, _floor + 14f), 230f * _flood.Value, 22f * _flood.Value, water);
        }

        // What's in the hand goes over everything else.
        private void DrawHeld() {
            if (_grab is not (Grab.Bread or Grab.Cheese or Grab.Sauce)) return;
            Chore? under = SpotAt(_grab);
            foreach (Chore move in Places(_grab)) {
                if (!_shown.CanUse(move)) continue;
                var (at, radius) = Target(move);
                bool here = under == move;
                _pen.Sb.BorderCircle(at, radius + (here ? 8f : 0f), new Color(Palette.Cream, here ? 1f : 0.7f), here ? 9f : 6f, dash: new DashStyle(20f, 16f, _time * 0.6f, DashCap.Round, DashSnap.Off));
            }
            float lean = MathHelper.Clamp((Hand.X - _held.X) * 0.006f, -0.4f, 0.4f);
            _pen.F = new Frame(_held + new Vector2(0f, _grab == Grab.Bread ? 0f : _grab == Grab.Cheese ? 30f : 62f), lean, 1.08f);
            Sticker(_grab == Grab.Bread ? Loaf : _grab == Grab.Cheese ? _set.Cheese : _set.Sauce);
        }

        // Someone's finger, showing how it's done.
        private void DrawFinger() {
            if (_asking is not Chore move) return;
            float t = Ask(move), p = Smooth(Ramp(t, 0.2f, 0.8f));
            Vector2 at = move switch {
                Chore.Close => new Vector2(FridgeSprites.Front + 262f - 210f * p, _floor - 230f),
                Chore.Dial => DialAt + new Vector2(MathF.Sin((p - 0.5f) * 2.4f), -MathF.Cos((p - 0.5f) * 2.4f)) * 48f * new Vector2(_shown.IsWarm ? -1f : 1f, 1f),
                Chore.BreadToShelf => _bread.At(_floor) - new Vector2(0f, 24f * Tug(move) - 8f),
                Chore.CheeseToMouse => CheeseSpot - new Vector2(-14f, 24f + 34f * Tug(move)),
                Chore.SauceToTruck => SauceSpot - new Vector2(0f, 46f + 34f * Tug(move)),
                _ => _truck.At(_floor) + new Vector2(-30f - 60f * Tug(move), -110f),
            };
            float a = MathF.Min(1f, MathF.Min(t, 1f - t) * 8f);
            _pen.Sb.FillCircle(at, 29f, new Color(Palette.Ink, 0.35f * a));
            _pen.Sb.FillCircle(at, 24f, new Color(Palette.Cream, 0.95f * a));
        }
        private float Poked(Who who) => _poked == who ? Hop(_pokeTime / 0.3f) * 14f : 0f;

        private void DrawInterface() {
            DrawButtons();
            if (CardIsUp) {
                DrawCard();
            } else if (_run.Moves.Count == 0) {
                float y = _floor + 100f;
                Centered("COLD START", Width / 2f + 5f, y + 8f, 104f, 900f, Palette.Ink);
                Centered("COLD START", Width / 2f, y, 104f, 900f, Palette.Hex(0xFFD23F));
                if (_picked == null) Centered("Get this truck out of my fridge.", Width / 2f, y + 108f, 40f, 900f, Palette.Cream);
                DrawMedals();
            } else {
                DrawRuns();
            }
        }

        private bool Usable => _run.State.End == null;
    }
}
