using System;
using Microsoft.Xna.Framework;
using MonoGame.Extended;
using Mood = GameProject.PortraitSprites.Mood;

namespace GameProject {
    public partial class PortraitStage {
        public override void DrawSky(Matrix view) {
            _skyIsOld = false;
            float dusk = Math.Clamp(_dusk.Value, 0f, 1f);
            _pen.Sb.Begin(view);
            _pen.Alpha = 1f;
            _pen.Light = Light(dusk);
            _pen.F = new Frame(new Vector2(0f, _floor));
            _pen.Box(0, 1500, 9000, 3200, Palette.Hex(0x5FB3A8));
            for (int i = -30; i < 50; i++) if (i % 2 == 0) _pen.Box(i * 60, 1500, 60, 3200, Palette.Hex(0x58A99F));
            _pen.Box(0, 120, 9000, 250, Palette.Hex(0xF4E6CC));
            _pen.Box(0, 250, 9000, 18, Palette.Hex(0xD9C3A0));
            for (int i = -30; i < 40; i++) _pen.Box(i * 150, 124, 110, 180, Palette.Hex(0xEAD8B8), 8);
            _pen.Box(0, -4, 9000, 48, Palette.Hex(0xB87448));
            for (int i = -30; i < 40; i++) _pen.Line(i * 170 + 40, -6, i * 170 + 120, -6, 2.5f, Palette.Hex(0x96593A));

            // The backdrop they stand in front of.
            _pen.Box(470, 660, 860, 26, Palette.Hex(0x8A4B38), 10);
            _pen.Box(470, 330, 800, 660, Palette.Hex(0xF6B98E));
            _pen.Box(470, 220, 800, 440, Palette.Hex(0xF9CDA2));
            _pen.Oval(250, 180, 150, 150, Palette.Hex(0xC9A0B8));
            _pen.Oval(560, 170, 210, 165, Palette.Hex(0xB58AA8));
            _pen.Box(470, 90, 800, 180, Palette.Hex(0x9CC58C));
            _pen.Oval(470, 20, 440, 30, Palette.Hex(0xE8507E));
            _pen.Oval(470, 20, 400, 22, Palette.Hex(0xF58BA8));
            _pen.Light = Color.White;
            _pen.Box(0, -528, 9000, 1000, Palette.Hex(0x3A2340));
            _pen.Sb.End();
        }
        private static Color Light(float dusk) => dusk < 0.8f ? Color.Lerp(Color.White, Palette.Hex(0xF2B9A0), dusk / 0.8f) : Color.Lerp(Palette.Hex(0xF2B9A0), Palette.Hex(0x3A3468), (dusk - 0.8f) / 0.2f);

        protected override void DrawScene() {
            bool ready = !_scripts.Any && _end == null;
            DrawWindow();
            _pen.F = new Frame(Spot(415f, ShelfY));
            _pen.Box(0, -9, 620, 20, Palette.Hex(0x8A4B38), 6);
            for (int i = -1; i <= 1; i += 2) _pen.Triangle(i * 230 - 14, -18, i * 230 + 14, -18, i * 230, -54, Palette.Hex(0x6E3A2E), 4);
            DrawShelf(ready);

            bool isDark = _end == PortraitEnding.Underexposed;
            if (isDark) _pen.Light = Palette.Hex(0x4A437A);
            Vector2 look = _shown.Mouse > 0 || _isWatching ? new Vector2(0.85f, 0.35f) : Away;
            _pen.F = new Frame(Spot(GrandpaX, Poked(GrandpaX)));
            _set.Grandpa(_time, MoodOf(0), _lids.Clamped, look);
            _pen.F = new Frame(Spot(BabyX, Poked(BabyX)));
            _set.Baby(_time, MoodOf(1), _shown.HasRattle, _end == PortraitEnding.Teething, look);
            _pen.F = new Frame(Spot(KidX, Poked(_kidGrip) + 10f * Tug(Pose.Tickle)));
            Usable(ready, () => _set.Kid(_time, MoodOf(2), look));
            _pen.F = _dog.Frame(_floor).Move(0, Poked(DogX) - 14f);
            _set.Dog(_time, MoodOf(3), _shown.Chew > 0 ? look : new Vector2(0.9f, 0f));
            DrawZeds();

            _pen.F = new Frame(Spot(CameraX, -14f), 0f, 1f);
            Usable(ready, () => _set.Camera(_turn.Value));
            if (_shown.Mouse > 0 || _isOut || _end == PortraitEnding.JumpScare) DrawMouse();
            _pen.Light = Color.White;

            if (_flash > 0f) {
                _pen.F = new Frame(Spot(CameraX - 110f, 374f));
                _pen.Circle(0, 0, 900f * _flash, new Color(Color.White, 0.5f * _flash));
                _pen.Circle(0, 0, 260f * _flash, new Color(Color.White, 0.8f * _flash));
            }
            if (HasPhoto && _photo.Value > 0.02f) DrawPhoto();
        }
        private Mood MoodOf(int who) {
            if (_scared || _end == PortraitEnding.JumpScare) return Mood.Scared;
            if (_end == PortraitEnding.CutTheCheese) return who == 3 ? Mood.Happy : Mood.Sick;
            if (_end == PortraitEnding.Teething) return who == 1 ? Mood.Calm : Mood.Scared;
            return who switch {
                1 => _shown.HasRattle ? Mood.Calm : Mood.Upset,
                2 => _shown.IsLaughing || _giggles ? Mood.Happy : Mood.Calm,
                3 => _shown.Chew > 0 ? Mood.Chewing : Mood.Calm,
                _ => Mood.Calm,
            };
        }
        private void DrawShelf(bool ready) {
            _pen.F = _horn.Frame(_floor).Move(0, Poked(_horn) + 14f * Tug(Pose.Honk));
            Usable(ready, () => _set.Horn(MathF.Max(_squeeze, IsHeld(_hornGrip) ? 0.7f : 0f)));
            if (!_shown.HasRattle && !IsHeld(_rattleGrip)) {
                _pen.F = _rattle.Frame(_floor).Move(0, Poked(_rattle) + 26f * Tug(Pose.Rattle));
                Usable(ready, _set.Rattle);
            }
            if (_shown.Chew == 0 && !IsHeld(_boneGrip) && _end != PortraitEnding.Teething) {
                _pen.F = _bone.Frame(_floor).Move(0, Poked(_bone) + 26f * Tug(Pose.Bone));
                Usable(ready, _set.Bone);
            }
            if (_shown.Mouse == 0 && !IsHeld(_cheeseGrip) && _end != PortraitEnding.CutTheCheese && !_isWatching) {
                _pen.F = _cheese.Frame(_floor).Move(0, Poked(_cheese) + 26f * Tug(Pose.Cheese));
                Usable(ready, _set.Cheese);
            }
        }
        private void DrawMouse() {
            bool eats = _shown.Mouse > 0 && !_isOut && _end == null || HasPhoto;
            if (_isWatching || eats) {
                _pen.F = new Frame(Spot(CameraX - 38f, 440f), 0f, _isWatching ? 0.75f : 0.3f + 0.45f * _shown.Mouse / Portrait.Visit);
                _set.Cheese();
            }
            _pen.F = _mouse.Frame(_floor, 0.82f, true);
            _set.Mouse(_time, _isOut ? 1f : eats ? 0.12f : 0f);
        }
        private void DrawWindow() {
            float dusk = Math.Clamp(_dusk.Value, 0f, 1f);
            Vector2 at = Spot(890f, 810f);
            _pen.F = new Frame(at);
            _pen.Box(0, 0, 236, 276, Palette.Hex(0xF7E3C0), 12);
            Color sky = dusk < 0.25f ? Color.Lerp(Palette.Hex(0x8FD0EE), Palette.Hex(0xC9B6E8), dusk * 4f) : dusk < 0.5f ? Color.Lerp(Palette.Hex(0xC9B6E8), Palette.Hex(0xF7B58A), dusk * 4f - 1f) : Color.Lerp(Palette.Hex(0xF7B58A), Palette.Hex(0x3A3468), dusk * 2f - 1f);
            _pen.Box(0, 0, 200, 240, sky);
            _pen.Sb.PushClip(new RectangleF(at.X - 100f, at.Y - 120f, 200f, 240f), 0f);
            _pen.F = new Frame(at + new Vector2(0f, -56f + 190f * dusk), 0f, 0.5f);
            _art.Sun(_time, 0f, 0f);
            _pen.F = new Frame(at);
            _pen.Oval(-50, -130, 110, 56, Color.Lerp(Palette.Hex(0x86CC74), Palette.Hex(0x3E5A62), dusk));
            _pen.Oval(70, -136, 110, 52, Color.Lerp(Palette.Hex(0x6DB65A), Palette.Hex(0x34505A), dusk));
            _pen.Sb.PopClip();
            _pen.Box(0, 0, 9, 240, Palette.Hex(0xF7E3C0));
            _pen.Box(0, 10, 200, 9, Palette.Hex(0xF7E3C0));
            _pen.Box(0, -142, 264, 20, Palette.Hex(0xD9C3A0), 6);
        }
        private void DrawZeds() {
            if (_lids.Value < 0.9f || _scared || _end is not null and not PortraitEnding.Underexposed) return;
            for (int i = 0; i < 3; i++) {
                float p = (_time * 0.35f + i / 3f) % 1f;
                _pen.F = new Frame(Spot(GrandpaX - 40f - p * 30f, 350f + p * 110f), 0f, 1.7f * (0.5f + p * 0.7f));
                _pen.Alpha = MathF.Sin(p * MathF.PI);
                _art.Zed(1f, _end == null ? Palette.Ink : Palette.Cream);
                _pen.Alpha = 1f;
            }
        }

        /// <summary>What the camera saw.</summary>
        private void DrawPhoto() {
            const float w = 800f, h = 500f;
            float k = _photo.Value, size = 0.98f * k;
            Vector2 at = Spot(540f, 690f) + new Vector2(360f, 320f) * (1f - MathF.Min(1f, k));
            _pen.F = new Frame(at, 0f, k);
            _set.Gold(w, h);
            _pen.Sb.PushClip(new RectangleF(at.X - w * k / 2f, at.Y - h * k / 2f, w * k, h * k), 0f);
            _pen.Box(0, 0, w, h, Palette.Hex(0xF6B98E));
            if (_end == PortraitEnding.Selfie) {
                _pen.Box(0, 0, w, h, Palette.Hex(0x7CC3BA));
                _pen.F = new Frame(at + new Vector2(0f, 20f * k), 0.06f, k * 1.15f);
                _set.Photographer(_time);
            } else {
                _pen.Oval(-190, -60, 170, 170, Palette.Hex(0xC9A0B8));
                _pen.Oval(150, -70, 240, 210, Palette.Hex(0xB58AA8));
                _pen.Box(0, -190, w, 170, Palette.Hex(0x9CC58C));
                // Someone who looks at the camera looks at us now.
                Vector2 look = _shown.Mouse > 0 ? Vector2.Zero : Away;
                Frame Stand(float x) => new(at + new Vector2((x - 486f) * size, 222f * k), 0f, size);
                _pen.F = Stand(GrandpaX);
                _set.Grandpa(_still, Mood.Calm, _shown.Wake > 0 ? 0f : 1f, look);
                _pen.F = Stand(BabyX);
                _set.Baby(_still, _shown.HasRattle ? Mood.Calm : Mood.Upset, _shown.HasRattle, false, look);
                _pen.F = Stand(KidX);
                _set.Kid(_still, _shown.IsLaughing ? Mood.Happy : Mood.Calm, look);
                if (_shown.Chew > 0 || _end != PortraitEnding.TailEnd) {
                    _pen.F = Stand(DogX - 16f);
                    _set.Dog(_still, _shown.Chew > 0 ? Mood.Chewing : Mood.Calm, look);
                } else {
                    _pen.F = new Frame(at + new Vector2(150f, 300f) * k, 0f, size);
                    _set.TailEnd(_still);
                }
            }
            _pen.Sb.PopClip();
        }

        private static readonly Vector2 Away = new(-0.85f, 0.45f);
        /// <summary>Nothing moves in a photo.</summary>
        private const float _still = 0.35f;
    }
}
