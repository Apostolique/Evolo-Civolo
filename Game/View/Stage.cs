using System;
using System.Collections.Generic;
using Apos.Input;
using Apos.Shapes;
using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace GameProject {
    /// <summary>What every stage draws and plays with.</summary>
    public class Kit {
        public Kit(ShapeBatch sb, ShapeFont font, Sounds sounds, Save save) {
            Pen = new Pen(sb);
            Art = new Sprites(Pen);
            Font = font;
            Sounds = sounds;
            Save = save;
            sounds.Muted = save.Muted;
        }

        public readonly Pen Pen;
        public readonly Sprites Art;
        public readonly ShapeFont Font;
        public readonly Sounds Sounds;
        public readonly Save Save;
    }

    /// <summary>Something that fills the screen: a level, or the map they're picked from.</summary>
    public abstract class Stage {
        public const float Width = 1080f;
        public const float MinHeight = 1920f;
        protected const float _quarter = MathF.PI / 2f;
        protected const float _sticker = 7f;

        protected Stage(Kit kit) {
            _pen = kit.Pen;
            _art = kit.Art;
            _font = kit.Font;
            _sounds = kit.Sounds;
            _save = kit.Save;
        }

        /// <summary>Set by the game every frame, in the stage's own units.</summary>
        public Vector2 Hand { get; set; }
        /// <summary>Where the player wants to go, until the game brings them there.</summary>
        public Place? Next { get; protected set; }
        /// <summary>Whether something is moving that needs every frame it can get.</summary>
        public abstract bool Busy { get; }
        /// <summary>Whether the sky changed since the last time it was drawn.</summary>
        public bool SkyIsOld => _skyIsOld;

        /// <summary>The player just got here.</summary>
        public virtual void Enter() {
            Next = null;
            _skyIsOld = true;
        }
        public abstract void Resize(float height);
        public abstract void Update(float dt);
        /// <summary>The backdrop barely ever changes, so the game keeps it in a texture.</summary>
        public abstract void DrawSky(Matrix view);
        public abstract void Draw(Matrix view);

        protected bool Near(Vector2 at, float distance) => Vector2.DistanceSquared(Hand, at) < distance * distance;

        protected bool PressSound() {
            if (!Near(SoundAt, 60f)) return false;
            _sounds.Muted = !_sounds.Muted;
            _sounds.Tick();
            _save.Muted = _sounds.Muted;
            _save.Write();
            return true;
        }
        protected void DrawSoundButton() {
            _pen.F = new Frame(SoundAt);
            _pen.Alpha = 0.85f;
            _pen.Circle(0, 0, 42, new Color(Palette.Ink, 0.55f));
            _pen.Box(-14, 0, 14, 16, Palette.Cream, 2);
            _pen.Triangle(-16, 0, 2, 19, 2, -19, Palette.Cream, 2);
            if (_sounds.Muted) {
                _pen.Line(12, 9, 26, -9, 3, Palette.Cream);
                _pen.Line(12, -9, 26, 9, 3, Palette.Cream);
            } else {
                _pen.Arc(4, 0, -0.8f, 0.8f, 12, 2.5f, Palette.Cream);
                _pen.Arc(4, 0, -0.8f, 0.8f, 22, 2.5f, Palette.Cream);
            }
            _pen.Alpha = 1f;
        }

        /// <summary>Shrinks the text when it's wider than that.</summary>
        protected void Fitted(string text, Vector2 at, float size, float width, Color color) {
            float w = _font.MeasureString(text, size).X;
            if (w > width) {
                at.Y += size * (1f - width / w) * 0.5f;
                size *= width / w;
            }
            _pen.Sb.DrawString(_font, text, at, size, color);
        }
        protected void Centered(string text, float x, float y, float size, float width, Color color) {
            float w = MathF.Min(width, _font.MeasureString(text, size).X);
            Fitted(text, new Vector2(x - w * 0.5f, y), size, width, color);
        }
        protected void Sticker(Action draw) {
            Outline(draw);
            draw();
        }
        protected void Outline(Action draw) {
            Frame f = _pen.F;
            _pen.BeginOutline(_sticker, Palette.Cream);
            draw();
            _pen.EndOutline();
            _pen.F = f;
        }
        protected void PushRound(Vector2 at, float radius) =>
            _pen.Sb.PushClip(new RectangleF(at.X - radius, at.Y - radius, radius * 2f, radius * 2f), radius);

        /// <summary>How many times something happens in a frame when it should happen that often.</summary>
        protected static int Times(float perSecond, float dt) {
            float n = perSecond * dt;
            return (int)n + (Random.Shared.NextSingle() < n - (int)n ? 1 : 0);
        }
        protected static float Ramp(float t, float from, float to) => MathHelper.Clamp((t - from) / (to - from), 0f, 1f);
        protected static float Smooth(float p) => p * p * (3f - 2f * p);
        protected static float Hop(float p) => p is <= 0f or >= 1f ? 0f : 4f * p * (1f - p);
        /// <summary>Goes a bit too far, then comes back.</summary>
        protected static float Back(float p) {
            if (p is <= 0f or >= 1f) return MathHelper.Clamp(p, 0f, 1f);
            float q = p - 1f;
            return 1f + 2.7f * q * q * q + 1.7f * q * q;
        }

        protected static Vector2 SoundAt => new(90f, 150f);
        protected static Vector2 MapAt => new(990f, 150f);

        protected readonly ICondition _press = new AnyCondition(new MouseCondition(MouseButton.LeftButton), new TouchCondition());

        protected readonly Pen _pen;
        protected readonly Sprites _art;
        protected readonly ShapeFont _font;
        protected readonly Sounds _sounds;
        protected readonly Save _save;

        protected float _height;
        protected float _time;
        protected bool _skyIsOld;
    }

    /// <summary>A level, with the moves so far at the bottom, a card when it's over, and a medal for each ending.</summary>
    public abstract class Stage<TMove, TEnding> : Stage where TEnding : struct, Enum {
        protected enum Pressed { Nothing, Something, Restart }

        protected Stage(Kit kit, Progress<TMove, TEnding> progress) : base(kit) {
            _progress = progress;
        }

        protected abstract IReadOnlyList<TMove> Done { get; }
        /// <summary>The move that put the good ending out of reach, or -1.</summary>
        protected abstract int Fatal { get; }
        protected abstract bool IsGood(TEnding ending);
        protected abstract (string Name, string Line) Text(TEnding ending);
        /// <summary>Something to go on for an ending that wasn't found yet. With one, its medal also shows a shadow.</summary>
        protected virtual string Clue(TEnding ending) => null;
        /// <summary>How many moves to leave blank next to a clue.</summary>
        protected virtual int Unknown => 0;
        protected abstract Color ColorOf(TMove move);
        /// <summary>Both kinds of icons fit in a circle with a radius of 50.</summary>
        protected abstract void Icon(TMove move);
        protected abstract void Icon(TEnding ending);
        /// <summary>What hangs under the move that ruined everything.</summary>
        protected abstract void Broken();
        /// <summary>How big the newest move is while it shows up.</summary>
        protected virtual float Newest => 1f;

        /// <summary>Deals with everything that isn't part of the level itself.</summary>
        protected Pressed PressInterface() {
            if (PressSound()) return Pressed.Something;
            if (Near(MapAt, 60f)) {
                _sounds.Tick();
                Next = Place.Map;
                return Pressed.Something;
            }
            if (Done.Count > 0 && Near(RestartAt, 80f)) {
                _sounds.Tick();
                return Pressed.Restart;
            }
            if (Done.Count == 0) {
                for (int i = 0; i < _endings.Length; i++) {
                    if (!Near(MedalAt(i), 50f)) continue;
                    TEnding ending = _endings[i];
                    _picked = (_progress.Has(ending) || Clue(ending) != null) && !IsPicked(ending) ? ending : null;
                    if (_picked != null) _card.Pop();
                    _sounds.Tick();
                    return Pressed.Something;
                }
                if (_picked != null) {
                    _picked = null;
                    if (Hand.Y > PickedTop && Hand.Y < PickedTop + _cardHeight) return Pressed.Something;
                }
            }
            return CardIsUp && Hand.Y > CardTop ? Pressed.Something : Pressed.Nothing;
        }
        /// <summary>Returns true once it was held for long enough. With the card up, letting go is what does it.</summary>
        protected bool HoldRestart(float dt) {
            if (CardIsUp) return false;
            _restartCharge += dt / 0.6f;
            return _restartCharge >= 1f;
        }

        protected void Persist() {
            _progress.Moves = [.. Done];
            _save.Write();
        }
        /// <summary>Shows the card.</summary>
        protected void Announce(TEnding ending) {
            _announced = ending;
            _isNew = !_progress.Has(ending);
            _progress.Add(ending, Done);
            Persist();
            _card.Pop();
            Jingle(ending);
        }
        /// <summary>What plays with the card.</summary>
        protected virtual void Jingle(TEnding ending) {
            if (!IsGood(ending)) _sounds.Lost();
        }
        /// <summary>For when the game was closed after the end. It may not have been written down yet.</summary>
        protected void Remember(TEnding? ending) {
            _announced = ending;
            if (ending is not TEnding e || _progress.Has(e)) return;
            _isNew = true;
            _progress.Add(e, Done);
        }
        /// <summary>Keeps what's needed from a run that's about to be replaced.</summary>
        protected void PutAway(TEnding? ending) {
            // It still counts when nobody waits for the card.
            if (ending is TEnding e) _progress.Add(e, Done);
            _progress.LastMoves = [.. Done];
            _progress.LastFatal = Fatal;
            _announced = null;
            _picked = null;
        }

        protected void DrawButtons() {
            DrawSoundButton();

            float pulse = _announced is TEnding e && IsGood(e) ? 1f + MathF.Sin(_time * 4f) : 0f;
            _pen.F = new Frame(MapAt, 0f, 1f + 0.08f * pulse);
            _pen.Alpha = pulse > 0f ? 1f : 0.85f;
            _pen.Circle(0, 0, 42, pulse > 0f ? Palette.Red : new Color(Palette.Ink, 0.55f));
            _pen.Circle(-3, 2, 15, Palette.Cream);
            _pen.Oval(-3, 2, 29, 7, Palette.Cream, 0.4f);
            _pen.Circle(20, -18, 5, Palette.Cream);
            _pen.Alpha = 1f;
        }

        /// <summary>The run in progress, and the one before it so it can be compared.</summary>
        protected void DrawRuns() {
            DrawBeads(Done, -1, new Vector2(70f, _height - 125f), 830f, 32f, 1f);
            if (_progress.LastMoves.Count > 0) DrawBeads(_progress.LastMoves, _progress.LastFatal, new Vector2(66f, _height - 215f), 830f, 21f, 0.75f);
            DrawRestart(RestartAt, 54f, _restartCharge);
        }

        private void DrawRestart(Vector2 at, float radius, float charge, float pulse = 0f) {
            _pen.F = new Frame(at, 0f, radius / 54f * (1f + 0.06f * pulse));
            _pen.Circle(0, 0, 54, pulse > 0f ? Palette.Red : new Color(Palette.Ink, 0.55f));
            if (charge > 0f) _pen.Arc(0, 0, _quarter - MathF.Tau * MathF.Min(1f, charge), _quarter, 48, 6, Palette.LavaHot);
            _pen.Arc(0, 0, MathF.PI * 0.35f, MathF.PI * 1.95f, 22, 5, Palette.Cream);
            _pen.Triangle(8, 32, 8, 8, 28, 20, Palette.Cream, 2);
        }

        private void DrawBead(TMove move, Vector2 at, float radius) {
            if (radius < 1f) return;
            _pen.F = new Frame(at, 0f, radius / 50f);
            _pen.Circle(0, 0, 50, Palette.Cream);
            _pen.Circle(0, 0, 44, Color.Lerp(ColorOf(move), Palette.Cream, 0.35f));
            PushRound(at, 44f * _pen.F.Scale);
            Icon(move);
            _pen.Sb.PopClip();
        }

        /// <summary>The moves of a run in order. The one that put the good ending out of reach gets a mark under it.</summary>
        private void DrawBeads(IReadOnlyList<TMove> moves, int fatal, Vector2 at, float width, float radius, float alpha) {
            _pen.Alpha = alpha;
            int most = (int)(width / (radius * 1.25f));
            int first = Math.Max(0, moves.Count - most);
            // A long run keeps the end, unless what went wrong is before that.
            if (fatal >= 0) first = Math.Min(first, fatal);
            int count = Math.Min(moves.Count - first, most);
            float step = MathF.Min(radius * 2.3f, width / MathF.Max(1, count));
            Frame? cracked = null;
            for (int i = 0; i < count; i++) {
                bool newest = ReferenceEquals(moves, Done) && first + i == moves.Count - 1;
                DrawBead(moves[first + i], at + new Vector2(i * step, 0f), radius * (newest ? Newest : 1f));
                if (first + i == fatal) cracked = new Frame(at + new Vector2(i * step, 0f), 0f, radius / 50f);
            }
            if (cracked is Frame f) {
                _pen.F = f;
                _pen.Hoop(0, 0, 58, 12, Palette.Lava);
                _pen.F = f.Move(0, 78);
                Broken();
            }
            _pen.Alpha = 1f;
        }

        /// <summary>The medals, and the card of the one that was picked.</summary>
        protected void DrawMedals() {
            if (_picked is TEnding ending) {
                float y = PickedTop + (1f - _card.Value) * 60f;
                DrawEnding(ending, y, 770f, _progress.Has(ending));
                if (_progress.Runs.TryGetValue(ending, out List<TMove> moves)) DrawBeads(moves, -1, new Vector2(110f, y + 288f), 870f, 32f, 1f);
                for (int i = 0; i < Unknown && moves == null; i++) {
                    _pen.F = new Frame(new Vector2(110f + i * 73.6f, y + 288f));
                    _pen.Circle(0, 0, 32, Palette.Hex(0xE8D8C8));
                    _pen.Sb.DrawString(_font, "?", new Vector2(110f + i * 73.6f - _font.MeasureString("?", 40f).X * 0.5f, y + 264f), 40f, Palette.Hex(0xA8929E));
                }
            }
            for (int i = 0; i < _endings.Length; i++) DrawMedal(_endings[i], MedalAt(i), IsPicked(_endings[i]) ? 52f : 44f, _progress.Has(_endings[i]));
        }

        private void DrawMedal(TEnding ending, Vector2 at, float radius, bool found) {
            _pen.F = new Frame(at, 0f, radius / 50f);
            if (!found) {
                _pen.Circle(0, 0, 46, new Color(Palette.Ink, 0.6f));
                _pen.Hoop(0, 0, 46, 3, new Color(Palette.Cream, 0.3f));
                if (Clue(ending) == null) {
                    _pen.Circle(0, 0, 7, new Color(Palette.Cream, 0.4f));
                    return;
                }
                PushRound(at, 43f * radius / 50f);
                // Smaller, so there's room to see its shape.
                _pen.F = new Frame(at, 0f, radius / 50f * 0.8f);
                _pen.BeginOutline(0f, Palette.Hex(0xB3A4DE));
                Icon(ending);
                _pen.EndOutline();
                _pen.Sb.PopClip();
                return;
            }
            _pen.Circle(0, 0, 52, IsGood(ending) ? Palette.Hex(0xFFD23F) : Palette.Cream);
            _pen.Circle(0, 0, 44, IsGood(ending) ? Palette.City.Sky1 : Palette.Hex(0xBFE3E0));
            PushRound(at, 44f * radius / 50f);
            Icon(ending);
            _pen.Sb.PopClip();
        }

        protected void DrawCard() {
            if (_announced is not TEnding ending) return;

            float y = CardTop + (1f - _card.Value) * 520f;
            DrawEnding(ending, y, 590f, true);
            if (_isNew) {
                _pen.Sb.FillStar(new Vector2(200f, y + 66f), 5, 34f, 17f, Palette.Ink, 3f, MathF.Sin(_time * 2f) * 0.2f);
                _pen.Sb.FillStar(new Vector2(200f, y + 66f), 5, 26f, 13f, Palette.LavaHot, 3f, MathF.Sin(_time * 2f) * 0.2f);
            }
            DrawBeads(Done, Fatal, new Vector2(110f, y + 288f), 870f, 32f, 1f);
            DrawRestart(RestartAt + new Vector2(0f, y - CardTop), 66f, 0f, 1f + MathF.Sin(_time * 4f));
        }

        /// <summary>A card with the name of an ending and its line, and room for the moves below.</summary>
        private void DrawEnding(TEnding ending, float y, float width, bool found) {
            _pen.F = new Frame(new Vector2(Width / 2f, y + _cardHeight / 2f));
            _pen.Box(0, -8, 1000, _cardHeight, new Color(Palette.Ink, 0.5f), 48);
            _pen.Box(0, 0, 1000, _cardHeight, Palette.Cream, 48);
            DrawMedal(ending, new Vector2(145f, y + 125f), 70f, found);
            var (name, line) = found ? Text(ending) : ("???", Clue(ending));
            Fitted(name, new Vector2(240f, y + 52f), 82f, width, Palette.Ink);
            Fitted(line, new Vector2(242f, y + 146f), 40f, width + 10f, Palette.Hex(0x6B5078));
        }

        private bool IsPicked(TEnding ending) => _picked is TEnding p && EqualityComparer<TEnding>.Default.Equals(p, ending);

        protected bool CardIsUp => _announced != null;
        private const float _cardHeight = 370f;
        private float CardTop => _height - 420f;
        /// <summary>Where the card goes when it's for a medal, right above them.</summary>
        private float PickedTop => MedalsTop - _cardHeight;
        protected virtual float MedalsTop => _height - 312f;
        protected Vector2 RestartAt => CardIsUp ? new Vector2(935f, CardTop + 125f) : new Vector2(975f, _height - 125f);
        protected virtual Vector2 MedalAt(int i) {
            int top = (_endings.Length + 1) / 2;
            int row = i / top;
            int inRow = row == 0 ? top : _endings.Length - top;
            return new Vector2(Width / 2f + (i % top - (inRow - 1) / 2f) * 112f, _height - 240f + row * 108f);
        }

        private static readonly TEnding[] _endings = Enum.GetValues<TEnding>();

        protected readonly Progress<TMove, TEnding> _progress;
        protected TEnding? _announced, _picked;
        protected Spring _card;
        protected float _restartCharge;
        private bool _isNew;
    }
}
