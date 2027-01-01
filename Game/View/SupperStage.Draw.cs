using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class SupperStage {
        public override void DrawSky(Matrix view) {
            _skyIsOld = false;
            _pen.Sb.Begin(view);
            _pen.Alpha = 1f;
            _pen.F = new Frame(new Vector2(0f, _floor));
            _pen.Box(0, 2000, 9000, 4200, Palette.Hex(0x123B54));
            _pen.Oval(540, 200, 1500, 900, Palette.Hex(0x1B5468));
            _pen.Oval(540, 180, 1250, 690, Palette.Hex(0x2C7076));
            _pen.Oval(540, 160, 1050, 480, Palette.Hex(0xD98A5A));
            _pen.Oval(540, 130, 900, 330, Palette.Hex(0xF2B565));
            for (int i = 0; i < 26; i++) _pen.Circle(-500 + i * 79, 1010 + i * 197 % 230, 2.5f + i % 3, new Color(Palette.Cream, 0.7f));
            // Where the neighbors live.
            for (int i = -5; i < 9; i++) _pen.Oval(i * 300 - 20, 150, 240, 120 + i * i % 3 * 44, Palette.Hex(0x8C5570));
            _pen.Oval(446, 150, 220, 168, Palette.Hex(0x7A4766));
            for (int i = -7; i < 12; i++) _pen.Oval(i * 240 + 90, 60, 190, 96 + i * i % 4 * 24, Palette.Hex(0x57395C));
            _pen.F = new Frame(new Vector2(540f, _floor - 308f));
            _art.Hut(Palette.Hex(0xC9583F));
            DrawGround();
            _pen.Sb.End();
        }
        private void DrawGround() {
            _pen.F = new Frame(new Vector2(0f, _floor));
            _pen.Box(0, -180, 9000, 480, Palette.Hex(0xC07A50));
            _pen.Box(0, -210, 9000, 480, Palette.Hex(0xA9643F));
            for (int i = -2; i < 12; i++) _pen.Oval(i * 130 + i * i % 5 * 20, -8 - i * i % 4 * 14, 24, 5, Palette.Hex(0x8C4F38));
            _pen.Box(0, -566, 9000, 1000, Palette.Hex(0x241733));
        }

        protected override void DrawScene() {
            _flash = _scripts.Any ? MathF.Max(0f, _flash - 0.02f) : 0f;
            if (_end == null && !_scripts.Any) _guestIsFar = _guestIsHungry = false;
            bool far = _end == SupperEnding.WrongAddress || _guestIsFar;
            if (far) DrawGuest();
            DrawVolcano();
            DrawCrater();
            DrawBell();
            if (!far && _end == null) DrawGuest();
            DrawCloud();
            bool last = _end == SupperEnding.LastSupper;
            if (!last && _end != SupperEnding.WetBlanket) DrawTable();
            DrawTorch();
            DrawRex();
            if (!far && _end != null) DrawGuest();
            if (_shown.Pot == PotSpot.Ground || _end is SupperEnding.BoilingOver or SupperEnding.TaDa) DrawPot();
            DrawRocks();
            DrawTrike();
            DrawFlyingCloth();
            if (_end == SupperEnding.FiveStars) DrawStars();
            DrawThought();
            if (last) _pen.Sb.FillRectangle(new Vector2(-4000f, -400f), new Vector2(9000f, 6000f), new Color(Palette.Hex(0x3A1A30), 0.35f));
            if (_flash > 0f) _pen.Sb.FillRectangle(new Vector2(-4000f, -400f), new Vector2(9000f, 6000f), new Color(Palette.Cream, _flash));
        }

        private void DrawGuest() {
            float fast = _shown.ClothIsUp && !_shown.ClothIsWet ? 0.3f : 1f;
            bool landed = _end is not (null or SupperEnding.BoilingOver or SupperEnding.TaDa);
            SupperSprites.Guest mood = _end switch {
                SupperEnding.FiveStars or SupperEnding.TakeASeat or SupperEnding.FingerFood => SupperSprites.Guest.Happy,
                SupperEnding.LastSupper or SupperEnding.BoilingOver => SupperSprites.Guest.Falling,
                null or SupperEnding.TaDa => _guestIsHungry ? SupperSprites.Guest.Hungry : _heat.Value < 0.5f ? SupperSprites.Guest.Cool : SupperSprites.Guest.Falling,
                _ => SupperSprites.Guest.Puzzled,
            };
            float sway = landed ? 0f : MathF.Sin(_time * 1.4f) * (fast < 1f ? 0.09f : 0.03f);
            Frame f = _guest.Frame(_floor, MathF.Max(0.05f, _scale.Value)).Move(0, Poked(_guest, 24f), sway);
            _pen.F = f;
            if (!landed && _heat.Value > 0.05f) _set.Tail(_time, _heat.Clamped * fast);
            if (_shown.ClothIsUp && _clothFlies >= 1f && (!landed || _end == SupperEnding.WrongAddress)) {
                _pen.F = f.Move(0, 86, 0, 1.1f);
                _set.Parachute(_time, _shown.ClothIsWet);
            }
            _pen.F = f;
            _set.Asteroid(_time, mood, _heat.Clamped, _end is SupperEnding.FiveStars);
            if (_end == SupperEnding.WetBlanket) {
                _pen.F = f.Move(0, 80);
                for (int i = 0; i < 5; i++) _pen.Triangle(-98 + i * 39, 0, -58 + i * 39, 0, -78 + i * 39, i is 0 or 4 ? -78 : -34, i % 2 == 0 ? Palette.Hex(0xA82F45) : Palette.Hex(0xC9C2C9), 7);
                _pen.Oval(0, 6, 102, 30, Palette.Hex(0xA82F45));
            }
            if (_end == SupperEnding.FingerFood) {
                // Someone was on the menu.
                _pen.F = f.Move(4, -36, MathF.Sin(_time * 7f) * 0.14f);
                _pen.Triangle(0, 16, 0, -16, 92, -18, Palette.Hex(0x3FA66B), 9);
                _pen.Triangle(50, 2, 46, -22, 150, 42, Palette.Hex(0x3FA66B), 8);
            }
        }

        private void DrawVolcano() {
            _pen.F = new Frame(Spot(VolcanoX, 0f), 0f, 2.6f);
            _art.Volcano(_lava.Clamped, true);
            DrawGround();
            if (_shown.Pot != PotSpot.Volcano || _end is SupperEnding.BoilingOver) return;
            DrawPot();
        }
        private void DrawPot() {
            if (IsHeld(_potGrip)) return;
            _pen.F = _pot.Frame(_floor).Move(0, 24f * Tug(Hosting.Serve) + (_shown.Pot == PotSpot.Volcano && _shown.Cooked > Supper.Ready ? MathF.Abs(MathF.Sin(_time * 14f)) * 5f : 0f));
            Frame f = _pen.F;
            Usable(_shown.Pot != PotSpot.Table && !_scripts.Any, () => _set.Pot(_time, _shown.HasRocks, _boil.Clamped * (_shown.HasRocks ? 1f : 0.9f), _shown.IsWatery));
            _pen.F = f;
            if (_shown.Cooked >= Supper.Ready && !_shown.IsWatery) _set.Steam(_time, 1f);
            if (_shown.Pot == PotSpot.Volcano && _end == null) {
                _pen.F = f.Move(0, -6, 0, 0.7f);
                for (int i = -1; i <= 1; i++) {
                    _pen.F = f.Move(i * 40, -16, 0, 0.55f);
                    _art.Flame(_time + i, 0.8f);
                }
            }
        }

        private void DrawCrater() {
            if (_deep.Value < 0.02f) return;
            _pen.F = new Frame(Spot(SeatX, 4f), 0f, MathF.Min(1f, _deep.Value));
            _set.Crater(1f);
        }
        private void DrawBell() {
            float pull = Math.Clamp(PullOf(_bellGrip).Y, 0f, 90f) * 0.7f + 40f * Tug(Hosting.Bell);
            _pen.F = new Frame(Spot(BellX, -6f), 0f, 1.2f, true);
            Frame f = _pen.F.Move(4, 228, _ring.Value);
            _set.Bell(_ring.Value);
            _pen.F = f;
            Usable(!_scripts.Any, () => {
                _set.Rope(pull);
                _set.Clapper();
            });
        }

        private void DrawCloud() {
            Frame cloud = _cloud.Frame(_floor, 2.05f).Move(MathF.Sin(_time * 0.6f) * 4f, MathF.Sin(_time * 1.1f) * 3f + 5f * Tug(Hosting.Rain));
            _pen.F = cloud;
            bool inside = _shown.IsInCloud && _end == null;
            if (inside && !_scripts.Any) {
                Outline(() => _art.Cloud(0.45f));
                _pen.F = cloud;
                _art.Cloud(0.45f);
                DrawGuest();
                return;
            }
            Usable(!_scripts.Any, () => _art.Cloud(0.45f));
            if (inside) DrawGuest();
        }

        private void DrawTable() {
            bool cloth = !_shown.ClothIsUp && !IsHeld(_clothGrip) && _clothFlies >= 1f && _end != SupperEnding.TaDa;
            Frame f = new Frame(Spot(TableX, 0f)).Move(0, 0);
            _pen.F = f;
            _set.Table(false, false, 0f);
            if (cloth) {
                if (!_scripts.Any && _end == null) {
                    Outline(() => { _pen.Box(0, 148, 344, 18, Palette.Cream, 8); _pen.Box(0, 122, 330, 46, Palette.Cream, 10); });
                    _pen.F = f;
                }
                _set.Table(true, _shown.ClothIsWet, 16f * Tug(Hosting.Cloth));
            }
            if (_shown.Pot == PotSpot.Table && _end != SupperEnding.TaDa) DrawPot();
            if (_end != SupperEnding.Flambe) return;
            for (int i = 0; i < 5; i++) {
                _pen.F = new Frame(Spot(TableX - 140f + i * 70f, 148f), 0f, 1.5f + i % 2 * 0.5f);
                _art.Flame(_time + i * 0.7f);
            }
        }
        private void DrawTorch() {
            if (IsHeld(_torchGrip) || _end is SupperEnding.LastSupper) return;
            _pen.F = _torch.Frame(_floor).Move(0, 24f * Tug(Hosting.Torch));
            Usable(!_shown.TorchIsLit && !_scripts.Any, () => _set.Torch(_time, _shown.TorchIsLit));
        }
        private void DrawRocks() {
            if (!_shown.IsDug || _shown.HasRocks || IsHeld(_rocksGrip) || _end is SupperEnding.LastSupper) return;
            _pen.F = _rocks.Frame(_floor).Move(0, 24f * Tug(Hosting.Rocks));
            Usable(_shown.CanUse(Hosting.Rocks) && !_scripts.Any, _set.Rocks);
        }

        private SupperSprites.Mood Mood => _end switch {
            null => SupperSprites.Mood.Waiting,
            SupperEnding.FiveStars => SupperSprites.Mood.Happy,
            SupperEnding.ClearSoup or SupperEnding.WateredDown or SupperEnding.StoneCold or SupperEnding.WrongAddress => SupperSprites.Mood.Waiting,
            _ => SupperSprites.Mood.Scared,
        };
        private void DrawRex() {
            if (_end == SupperEnding.FingerFood) return;
            if (_end == SupperEnding.LastSupper) {
                _pen.F = new Frame(Spot(930f, 0f), 0f, 2.3f);
                _art.Bones();
                return;
            }
            if (_end == SupperEnding.TakeASeat) {
                // What sticks out from under the guest.
                _pen.F = new Frame(Spot(850f, 48f));
                _set.RexHead(_time, SupperSprites.Mood.Scared);
                _pen.F = new Frame(Spot(960f, 0f));
                _pen.Oval(0, 26, 150, 34, Palette.Hex(0x3FA66B));
                return;
            }
            _pen.F = _rex.Frame(_floor).Move(0, Poked(_rex), 0, 1.04f);
            _set.Rex(_time, Mood);
        }
        private void DrawTrike() {
            if (_end == SupperEnding.LastSupper) {
                _pen.F = new Frame(Spot(230f, -30f), 0f, 1.2f, true);
                _art.Bones();
                return;
            }
            _pen.F = _trike.Frame(_floor).Move(0, Poked(_trike, 20f) + 8f * Tug(Hosting.Dig));
            Usable(!_shown.IsDug && !_scripts.Any, () => _set.Trike(_time, Mood, _digs ? 1f : 0f));
        }

        private void DrawFlyingCloth() {
            if (_clothFlies >= 1f) return;
            Vector2 to = _guest.At(_floor) - new Vector2(0f, 90f);
            _pen.F = new Frame(Vector2.Lerp(_clothFrom, to, Smooth(Math.Clamp(_clothFlies, 0f, 1f))), _clothFlies * 1.2f);
            _set.Bundle();
        }
        private void DrawStars() {
            for (int i = 0; i < 5; i++) {
                float size = Back(Math.Clamp(_stars - i, 0f, 1f));
                if (size <= 0f) continue;
                Vector2 at = Spot(540f + (i - 2) * 130f, 620f - MathF.Abs(i - 2) * 22f + MathF.Sin(_time * 2f + i) * 7f);
                _pen.Sb.FillStar(at, 5, 62f * size, 31f * size, Palette.Cream, 4f, (i - 2) * 0.1f);
                _pen.Sb.FillStar(at, 5, 52f * size, 26f * size, Palette.LavaHot, 4f, (i - 2) * 0.1f);
            }
        }
        /// <summary>What's wrong with the soup.</summary>
        private void DrawThought() {
            if (_end is not (SupperEnding.WateredDown or SupperEnding.ClearSoup or SupperEnding.StoneCold)) return;
            Bubble(Spot(640f, 420f), 82f, new Vector2(90f, 150f), () => {
                Frame f = _pen.F;
                _pen.F = f.Move(0, 0, 0, 1.3f);
                _set.Icon(_end.Value);
                _pen.F = f;
            });
        }
    }
}
