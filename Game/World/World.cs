using System;
using System.Collections.Generic;

namespace GameProject {
    public enum Site { Volcano, Plain, Lake, Hill }
    public enum Power { Erupt, Comet, Sun, Rain, Lightning, Moon, River, Boulder, None }
    public enum Ground { Rock, Lava, Soil, Grass, Forest, Fire, Swamp, Desert, Obsidian, Crater }
    public enum Life { None, Cells, Fish }
    public enum Folk { None, Newt, Dino, Ape, Human, Bones }
    public enum Town { None, Camp, Village, City, Bright }
    public enum Boulder { Hill, Tower, Henge, Cork, Sunk, Fallen, Dust, Gone }

    /// <summary>One thing the player did. The site only matters for the powers that aim at one.</summary>
    public readonly record struct Move(Power Power, Site Site);

    /// <summary>
    /// The whole planet. Every move makes it one age older, even one that does nothing else, so whatever is
    /// already there gets a chance to grow, cool down, leak or starve.
    /// </summary>
    public readonly record struct World : IPuzzle<World, Move> {
        public const int MaxMagma = 2;
        public const int MaxHeat = 3;
        public const int MaxLake = 6;
        public const int MaxCloud = 2;

        public int Magma { get; init; }
        public int Heat { get; init; }
        public int Lake { get; init; }
        public int Cloud { get; init; }
        public bool Ice { get; init; }
        public bool Comet { get; init; }
        public bool Moon { get; init; }
        public bool River { get; init; }
        public bool Won { get; init; }
        public Ground Ground { get; init; }
        public Life Life { get; init; }
        public Folk Folk { get; init; }
        public Town Town { get; init; }
        public Boulder Boulder { get; init; }

        public static World New => new() { Magma = MaxMagma, Comet = true };

        /// <summary>The town settled down, so the river goes to its fields instead of over the edge.</summary>
        public bool Leaking => River && Town < Town.Village && Lake > 0;
        public bool Stormy => Cloud == MaxCloud;

        public static Move[] Moves { get; } = AllMoves();

        /// <summary>Does the move. Returns false when what you'd grab for it isn't there, and no time goes by.</summary>
        public bool TryDo(Move move, out World next) => TryDo(move, out _, out next);

        /// <summary>Same, with the planet right after the move, before it gets older.</summary>
        public bool TryDo(Move move, out World hit, out World next) {
            hit = this;
            next = this;
            if (Won || !CanUse(move.Power)) return false;

            hit = Apply(move);
            next = hit.Won ? hit : hit.Age(this);
            return true;
        }

        /// <summary>Whether the thing you'd grab for this power is there and ready.</summary>
        public bool CanUse(Power power) => power switch {
            Power.Erupt => Magma > 0,
            Power.Comet => Comet,
            Power.Sun => true,
            Power.Rain => Cloud > 0,
            Power.Lightning => Cloud > 0,
            Power.Moon => !Moon,
            Power.River => Lake > 0 && !Ice && !River,
            Power.Boulder => Boulder == Boulder.Hill,
            // Time can always go by.
            _ => true,
        };

        public ulong Key() {
            ulong k = 0;
            void Add(int value, int size) => k = k * (ulong)size + (ulong)value;
            Add(Magma, 3); Add(Heat, 4); Add(Lake, 7); Add(Cloud, 3);
            Add(Ice ? 1 : 0, 2); Add(Comet ? 1 : 0, 2); Add(Moon ? 1 : 0, 2); Add(River ? 1 : 0, 2); Add(Won ? 1 : 0, 2);
            Add((int)Ground, 10); Add((int)Life, 3); Add((int)Folk, 6); Add((int)Town, 5); Add((int)Boulder, 8);
            return k;
        }

        private World Apply(Move move) => move.Power switch {
            Power.Erupt => Erupt(),
            Power.Comet => DropComet(move.Site),
            Power.Sun => Shine(move.Site),
            Power.Rain => (this with { Cloud = Cloud - 1 }).RainOn(move.Site),
            Power.Lightning => Strike(move.Site),
            Power.Moon => Tide(),
            Power.River => Dig(),
            Power.Boulder => DropBoulder(move.Site),
            _ => this,
        };

        private World Erupt() {
            if (Town == Town.Bright) return this with { Magma = Magma - 1, Won = true };

            return this with {
                Magma = Magma - 1,
                Heat = MaxHeat,
                Ice = false,
                River = false,
                Ground = Ground.Lava,
                Folk = Folk == Folk.None ? Folk.None : Folk.Bones,
                Town = Town.None,
                Boulder = Boulder switch {
                    Boulder.Tower or Boulder.Henge => Boulder.Fallen,
                    Boulder.Cork => Boulder.Gone,
                    _ => Boulder,
                },
            };
        }

        private World DropComet(Site site) {
            World w = this with { Comet = false };
            return site switch {
                // On a warm planet, some of it goes straight up as steam.
                Site.Lake => Heat > 0 ? w with { Lake = MaxLake - 1, Cloud = 1 } : w with { Lake = MaxLake, Ice = true },
                Site.Volcano => w with { Magma = 0, Heat = 0, Cloud = MaxCloud },
                Site.Plain => w with { Ground = Ground.Crater },
                _ => w with { Boulder = Boulder == Boulder.Hill ? Boulder.Dust : Boulder },
            };
        }

        private World Shine(Site site) {
            // The storm is in the way, so it takes the heat and half of it is gone.
            if (Stormy) return this with { Cloud = Cloud - 1 };
            if (site == Site.Lake) {
                if (Ice) return this with { Ice = false };
                if (Lake > 0) return this with { Lake = Lake - 1, Cloud = Cloud + 1 };
                return this;
            }
            if (site != Site.Plain) return this;

            // The river keeps the fields wet for as long as there's water in it.
            if (Town == Town.Village) return Lake > 0 ? this with { Lake = Lake - 1 } : this with { Town = Town.Camp };
            if (Town != Town.None) return this;
            return Ground switch {
                Ground.Swamp => this with { Ground = Ground.Forest },
                Ground.Soil or Ground.Grass => this with { Ground = Ground.Desert, Folk = Folk == Folk.None ? Folk.None : Folk.Bones },
                _ => this,
            };
        }

        private World RainOn(Site site) {
            if (site == Site.Volcano && Heat > 0) {
                return this with { Heat = 0, Ground = Ground == Ground.Lava ? Ground.Soil : Ground };
            }
            // Bare rock doesn't hold water, it runs down to the lake.
            if (site != Site.Plain || Ground == Ground.Rock) return this with { Lake = Math.Min(MaxLake, Lake + 1) };

            if (Town == Town.Camp) return this with { Town = Town.None, Folk = Folk.Ape };
            if (Town != Town.None) return this;
            return Ground switch {
                Ground.Lava => this with { Ground = Ground.Obsidian },
                Ground.Desert => this with { Ground = Ground.Soil },
                Ground.Soil => this with { Ground = Ground.Grass },
                Ground.Grass or Ground.Fire => this with { Ground = Ground.Forest },
                Ground.Forest => this with { Ground = Ground.Swamp },
                _ => this,
            };
        }

        private World Strike(Site site) {
            // A small cloud only has a spark in it, and that's the end of the cloud.
            if (!Stormy) return this with { Cloud = 0 };

            switch (site) {
                case Site.Volcano:
                    return CanUse(Power.Erupt) ? Erupt() : this;
                case Site.Lake:
                    if (Lake == 0) return this;
                    return this with { Life = Life == Life.None ? Life.Cells : Life.None };
                case Site.Hill:
                    return Boulder == Boulder.Hill ? this with { Boulder = Boulder.Dust } : this;
            }

            if (Town == Town.City) return this with { Town = Town.Bright };
            if (Town == Town.Bright) return this with { Town = Town.City };
            if (Town != Town.None) {
                return this with { Town = Town.None, Folk = Folk.Bones, Ground = Ground.Soil };
            }
            if (Ground == Ground.Forest) {
                if (Folk == Folk.Ape) return this with { Folk = Folk.Human, Town = Town.Camp, Ground = Ground.Grass };
                return this with { Ground = Ground.Fire, Folk = Folk == Folk.None ? Folk.None : Folk.Bones };
            }
            if (Ground == Ground.Grass) {
                return this with { Ground = Ground.Soil, Folk = Folk == Folk.None ? Folk.None : Folk.Bones };
            }
            return Ground switch {
                // Swamp gas.
                Ground.Swamp => this with { Ground = Ground.Fire, Folk = Folk == Folk.None ? Folk.None : Folk.Bones },
                Ground.Desert => this with { Ground = Ground.Obsidian },
                Ground.Obsidian => this with { Ground = Ground.Rock },
                _ => this,
            };
        }

        private World Tide() {
            World w = this with { Moon = true };
            if (Life != Life.Fish || Lake < 2 || Folk is not (Folk.None or Folk.Bones)) return w;
            return w with { Folk = Ground is Ground.Grass or Ground.Forest or Ground.Swamp ? Folk.Newt : Folk.Bones };
        }

        private World Dig() {
            World w = this with { River = true, Lake = Lake - 1 };
            if (Town == Town.Camp && Boulder != Boulder.Henge) return w with { Town = Town.Village };
            return Ground switch {
                Ground.Lava => w with { Ground = Ground.Obsidian },
                Ground.Soil => w with { Ground = Ground.Grass },
                _ => w,
            };
        }

        private World DropBoulder(Site site) {
            switch (site) {
                case Site.Volcano: return this with { Boulder = Boulder.Cork };
                case Site.Lake: return this with { Boulder = Boulder.Sunk };
            }

            if (Town == Town.Village) return this with { Town = Town.City, Boulder = Boulder.Tower };
            if (Town == Town.Camp) return this with { Boulder = Boulder.Henge };
            return this with {
                Boulder = Boulder.Fallen,
                Folk = Folk == Folk.None ? Folk.None : Folk.Bones,
                Ground = Ground is Ground.Forest or Ground.Fire ? Ground.Grass : Ground,
            };
        }

        /// <summary>Only what was already there before the move gets older.</summary>
        private World Age(World before) {
            World w = this;

            if (before.Heat > 0 && w.Heat == before.Heat) w = w with { Heat = w.Heat - 1 };
            if (w.Heat == 0 && w.Ground == Ground.Lava) w = w with { Ground = Ground.Soil };
            if (before.Ground == Ground.Fire && w.Ground == Ground.Fire) w = w with { Ground = Ground.Soil };

            if (before.River && w.River) {
                if (w.Town == Town.Camp && w.Lake > 0 && w.Boulder != Boulder.Henge) {
                    w = w with { Town = Town.Village, Lake = w.Lake - 1 };
                } else if (w.Leaking) {
                    w = w with { Lake = w.Lake - 1 };
                }
            }

            if (w.Lake == 0) w = w with { Life = Life.None };
            else if (before.Life == Life.Cells && w.Life == Life.Cells && w.Lake >= 2) w = w with { Life = Life.Fish };

            if (before.Folk == w.Folk) {
                w = w.Folk switch {
                    Folk.Newt when w.Ground is Ground.Forest or Ground.Swamp => w with { Folk = Folk.Ape },
                    Folk.Newt when w.Ground == Ground.Grass => w with { Folk = Folk.Dino },
                    Folk.Dino => w.Ground switch {
                        Ground.Forest or Ground.Swamp => w with { Ground = Ground.Grass },
                        Ground.Grass => w with { Ground = Ground.Soil },
                        _ => w with { Folk = Folk.Bones },
                    },
                    _ => w,
                };
            }

            return w;
        }

        private static Move[] AllMoves() {
            var moves = new List<Move> {
                new(Power.Erupt, Site.Volcano),
                new(Power.Moon, Site.Lake),
                new(Power.River, Site.Plain),
            };
            foreach (Power p in new[] { Power.Comet, Power.Sun, Power.Rain, Power.Lightning, Power.Boulder }) {
                foreach (Site s in Enum.GetValues<Site>()) moves.Add(new Move(p, s));
            }
            // That's where it already is.
            moves.Remove(new Move(Power.Boulder, Site.Hill));
            return [.. moves];
        }
    }
}
