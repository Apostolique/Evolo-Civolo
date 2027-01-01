using System;
using System.Linq;
using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>A parcel with nothing in it that could help, so the title has to. The rules live in <see cref="Parcel"/>.</summary>
    public partial class ParcelStage : PuzzleStage<Parcel, Letter, ParcelEnding> {
        public ParcelStage(Kit kit) : base(kit, kit.Save.Parcel, Parcel.New) {
            _set = new ParcelSprites(_pen, _art, _font);
            _man = Add();
            _cat = Add();
            _tool = Add();
            _lid = Add(90f, 11f);
            _fold = Add(260f, 15f);
            _lift = Add(20f, 7f);
            _iris = Add(30f, 11f);

            // Every letter of the title, where it would be if it was only a title.
            const string title = "OUT OF THE BOX";
            float WidthOf(string text) => _font.MeasureString(text, 1f).X + text.Count(c => c == ' ') * 0.2f;
            _size = 1000f / WidthOf(title);
            _letters = [.. Enumerable.Range(0, title.Length).Where(i => title[i] != ' ').Select(i => new Tile(title[i].ToString(), 40f + _size * (WidthOf(title[..i]) + WidthOf(title[i].ToString()) / 2f)))];
            _rings = [.. _letters.Where(l => l.Text == "O")];
            _tees = [.. _letters.Where(l => l.Text == "T")];

            _manGrip = new Grip {
                At = () => _man.At(_floor) - new Vector2(0f, 95f), Half = new Vector2(70f, 105f), Can = () => _shown.CanUse(Letter.Climb) || _shown.CanUse(Letter.Go),
                Drops = [Letter.Climb, Letter.Go], Tap = () => Greet(_man), Draw = () => { _pen.F = _pen.F.Move(0f, -95f, 0f, ManScale); _set.Man(_time, 0f, 1f); },
            };
            Begin([
                .. _letters.Select(GripOf), _manGrip,
                new Grip { At = () => _man.At(_floor) - new Vector2(0f, 95f), Half = new Vector2(70f, 105f), Tap = () => Greet(_man) },
                new Grip { At = () => _cat.At(_floor) - new Vector2(0f, 100f), Half = new Vector2(190f, 110f), Tap = () => Greet(_cat) },
                new Grip { At = () => Spot(BoxX, 215f), Half = new Vector2(330f, 230f), Tap = () => Greet(_lid) },
            ]);
        }
        private Grip GripOf(Tile tile) {
            (Letter[] drops, Letter hint) = tile.Text switch {
                "O" => (new[] { Letter.Yarn, Letter.Hole }, Letter.Yarn),
                "U" => ([Letter.Arch, Letter.Cup], Letter.Arch),
                "T" => ([Letter.Pillar, Letter.Pick], Letter.Pillar),
                "F" => ([Letter.Flag], Letter.Flag),
                "H" => ([Letter.Ladder], Letter.Ladder),
                "E" => ([Letter.Comb], Letter.Comb),
                "B" => ([Letter.Wake], Letter.Wake),
                _ => (new[] { Letter.Snip, Letter.Tape, Letter.Close }, Letter.Close),
            };
            Grip grip = null;
            // The hint only shows that it comes off, and only for the ones that can't go wrong.
            return grip = tile.Grip = new Grip {
                At = () => TitleAt(tile), Half = new Vector2(45f, 68f), Can = () => !IsGone(tile) && drops.Any(_shown.CanUse), Drops = drops,
                Draw = () => { _held = tile; _set.Yellow(tile.Text, _size * 1.25f); }, Tap = () => { Poke(tile); _sounds.Boing(0.3f); },
                Hint = tile.Text is "U" or "T" or "H" ? hint : null, Finger = p => TitleAt(tile) - new Vector2(0f, 150f * p),
            };
        }
        private void Greet(object who) {
            Poke(who);
            if (who == _cat) _sounds.Meow(-0.3f);
            else if (who == _man) _sounds.Boing(-0.1f);
            else _sounds.Thud(0.2f);
        }
        private Vector2 TitleAt(Tile tile) => new(tile.X, _floor + 138f);
        /// <summary>Whether that letter is somewhere else by now.</summary>
        private bool IsGone(Tile tile) => tile == _flying || tile.Text switch {
            "O" => Array.IndexOf(_rings, tile) < _shown.Rolled + (_end == ParcelEnding.TightFit ? 1 : 0),
            "T" => Array.IndexOf(_tees, tile) < (_shown.HasPillar ? 1 : 0) + (_end == ParcelEnding.BottomedOut ? 1 : 0),
            "U" => _shown.HasArch || _end == ParcelEnding.Catpuccino,
            "H" => _shown.HasLadder,
            "B" => _shown.IsAwake,
            "F" => _end == ParcelEnding.HomeSweetHome,
            "E" => _end == ParcelEnding.FurReal,
            _ => _end == ParcelEnding.Closed,
        };

        protected override void Settle() {
            _flying = null;
            _walks = _runs = false;
            _lid.Target = _end is ParcelEnding.TradingPlaces or ParcelEnding.IfItFits ? 1f : 0f;
            _fold.Target = _end == ParcelEnding.Folded ? 1f : 0f;
            _lift.Target = _end == ParcelEnding.Shipped ? 1f : 0f;
            _iris.Target = _end == ParcelEnding.Closed ? 1f : 0f;
            _man.Go(ManX, 12f);
            if (_shown.IsAway) _cat.Go(OutX, 0f);
            else _cat.Go(BoxX + 20f, BoxHeight + 12f);
            switch (_end) {
                case ParcelEnding.TradingPlaces:
                    _man.Go(OutX - 10f, 0f);
                    _cat.Go(BoxX, 12f);
                    break;
                case ParcelEnding.IfItFits:
                    _man.Go(BoxX - 236f, 30f, 1.35f);
                    _cat.Go(BoxX + 20f, 46f);
                    break;
                case ParcelEnding.Folded:
                    _man.Go(OutX - 138f, 40f, MathF.PI / 2f);
                    _cat.Go(BoxX + 20f, BoxHeight * 0.2f + 12f);
                    break;
                case ParcelEnding.PickOfTheLitter:
                    _cat.Go(OutX + 24f, 0f);
                    _man.Go(OutX - 106f, 8f, 0.22f);
                    break;
                case ParcelEnding.LowCeiling:
                    _man.Go(LadderX + 8f, BoxHeight - 196f);
                    break;
                case ParcelEnding.BottomedOut:
                    _man.Go(_tees[_shown.HasPillar ? 1 : 0].X, -206f);
                    break;
                case ParcelEnding.Catpuccino:
                    _cat.Go(OutX, 0f);
                    break;
                case ParcelEnding.FurReal:
                    _man.Go(ManX, 12f);
                    break;
            }
        }

        protected override void Trail(float dt) {
            switch (_end) {
                case ParcelEnding.TradingPlaces:
                    for (int i = 0; i < Times(3f, dt); i++) _particles.Add(Spot(BoxX + Particles.Range(-120f, 120f), 420f), new Vector2(Particles.Range(-30f, 30f), -130f), 1.5f, 10f, Palette.Hex(0xF2607E));
                    break;
                case ParcelEnding.FurReal:
                    for (int i = 0; i < Times(6f, dt); i++) _particles.Add(Spot(Particles.Range(300f, 1000f), 640f), new Vector2(Particles.Range(-40f, 40f), 40f), 2.4f, 7f, ParcelSprites.Fluff, 60f);
                    break;
                case ParcelEnding.Catpuccino:
                    for (int i = 0; i < Times(5f, dt); i++) _particles.Add(Spot(OutX + Particles.Range(-60f, 60f), 420f), new Vector2(Particles.Range(-14f, 14f), -90f), 1.6f, 9f, Palette.Cream);
                    break;
            }
        }

        protected override (Vector2 At, float Radius) Target(Letter move) => move switch {
            Letter.Arch or Letter.Snip => (Spot(ArchX, 120f), 92f),
            Letter.Hole => (Spot(ArchX, 200f), 92f),
            Letter.Go => (Spot(ArchX, 100f), 92f),
            Letter.Pillar => (Spot(PillarX, 190f), 92f),
            Letter.Ladder => (Spot(LadderX, 150f), 88f),
            Letter.Climb => (Spot(LadderX, 300f), 88f),
            Letter.Tape => (Spot(BoxX, BoxHeight), 100f),
            Letter.Wake or Letter.Comb or Letter.Cup => (_cat.At(_floor) - new Vector2(0f, 100f), 130f),
            Letter.Yarn => (Spot(OutX, 110f), 118f),
            _ => (_man.At(_floor) - new Vector2(0f, 105f), 82f),
        };
        private Vector2 Spot(float x, float height) => new(x, _floor - height);
        private const float ManScale = 1.25f, BoxX = 430f, BoxHeight = 430f;
        private const float LadderX = 212f, ManX = 322f, PillarX = 450f, ArchX = 628f, OutX = 922f;

        protected override string Title => "OUT OF THE BOX";
        protected override string Goal => "Get him out. There's nothing in there that helps.";
        protected override void DrawTitle() {
            if (_picked == null) Centered(Goal, Width / 2f, _floor + 224f, 38f, 900f, Palette.Cream);
        }
        protected override float Pause(ParcelEnding ending) => ending == ParcelEnding.TradingPlaces ? 2f : 1.4f;
        protected override ParcelEnding? End(Parcel state) => state.End;
        protected override bool CanUse(Parcel state, Letter move) => state.End == null && state.CanUse(move);
        protected override bool IsGood(ParcelEnding ending) => ending == ParcelEnding.TradingPlaces;
        protected override (string Name, string Line) Text(ParcelEnding ending) => (ParcelEndings.Name(ending), ParcelEndings.Line(ending));
        protected override Color ColorOf(Letter move) => move switch {
            Letter.Cup or Letter.Comb or Letter.Wake => Palette.Hex(0xBFE3DC),
            Letter.Pick or Letter.Flag or Letter.Close or Letter.Climb => Palette.Hex(0xF9C8BE),
            _ => ParcelSprites.Gold,
        };
        protected override void Icon(Letter move) => _set.Icon(move);
        protected override void Icon(ParcelEnding ending) => _set.Icon(ending);
        protected override void Broken() {
            _pen.Circle(0, 0, 50, Palette.Cream);
            _pen.Circle(0, 0, 44, Palette.Hex(0xF9C8BE));
            Frame f = _pen.F;
            _pen.F = f.Move(0, -62, 0, 0.62f);
            _set.Man(_time, 0f, 1f);
            _pen.F = f;
        }

        /// <summary>A letter of the title.</summary>
        private class Tile(string text, float x) {
            public readonly string Text = text;
            public readonly float X = x;
            public Grip Grip;
        }
        private readonly ParcelSprites _set;
        private readonly Tile[] _letters;
        /// <summary>The ones that were used come first.</summary>
        private readonly Tile[] _rings, _tees;
        private readonly float _size;
        private readonly Grip _manGrip;
        private readonly Thing _man, _cat;
        /// <summary>The letter that's doing something.</summary>
        private readonly Thing _tool;
        private readonly Soft _lid, _fold, _lift, _iris;
        private Tile _held, _flying;
    }
}
