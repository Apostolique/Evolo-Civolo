using System;
using System.Collections.Generic;
using System.Linq;
using GameProject;
using Xunit;

namespace Tests {
    public class WorldTests {
        private static readonly Move Erupt = new(Power.Erupt, Site.Volcano);
        private static readonly Move Moon = new(Power.Moon, Site.Lake);
        private static readonly Move River = new(Power.River, Site.Plain);
        private static Move Comet(Site s) => new(Power.Comet, s);
        private static Move Sun(Site s) => new(Power.Sun, s);
        private static Move Rain(Site s) => new(Power.Rain, s);
        private static Move Zap(Site s) => new(Power.Lightning, s);
        private static Move Drop(Site s) => new(Power.Boulder, s);

        private static readonly Move[] Ape = [
            Erupt, Comet(Site.Lake), Sun(Site.Lake), Zap(Site.Lake), Rain(Site.Plain), Rain(Site.Plain),
            Moon, Sun(Site.Lake), Sun(Site.Lake),
        ];
        private static readonly Move[] Good = [.. Ape, Zap(Site.Plain), River, Drop(Site.Plain), Zap(Site.Plain), Erupt];

        // The last move of each one is the one that ends the run.
        private static readonly Dictionary<Ending, Move[]> Runs = new() {
            [Ending.Civolo] = Good,
            [Ending.Pompeii] = [.. Ape, Zap(Site.Plain), River, Erupt],
            [Ending.StoneAge] = [.. Ape, Zap(Site.Plain), Drop(Site.Plain)],
            [Ending.DinoWorld] = [
                Erupt, Comet(Site.Lake), Sun(Site.Lake), Zap(Site.Lake), Rain(Site.Plain), Moon, Sun(Site.Lake),
            ],
            [Ending.Apes] = [.. Ape, Drop(Site.Lake)],
            [Ending.Grounded] = [.. Ape, Zap(Site.Plain), River, Drop(Site.Plain), Rain(Site.Plain), Rain(Site.Plain)],
            [Ending.SmallTown] = [.. Ape, Zap(Site.Plain), River, Drop(Site.Lake)],
            [Ending.Fossils] = [.. Ape, Drop(Site.Plain)],
            [Ending.Pressure] = [Drop(Site.Volcano)],
            [Ending.Bullseye] = [Comet(Site.Plain)],
            [Ending.Glass] = [Erupt, Comet(Site.Lake), Rain(Site.Plain)],
            [Ending.Snowball] = [Comet(Site.Lake), Moon],
            [Ending.FishBowl] = [Erupt, Comet(Site.Lake), Sun(Site.Lake), Zap(Site.Lake), Moon],
            [Ending.DustBowl] = [Comet(Site.Hill)],
            [Ending.LonelyRock] = [Moon, Erupt, Drop(Site.Lake), Erupt],
        };
        public static TheoryData<Ending> AllEndings => [.. Enum.GetValues<Ending>()];

        private static Story Play(params Move[] moves) {
            var story = new Story(new Solver());
            foreach (Move move in moves) Assert.True(story.TryDo(move, out _), $"{move} did nothing");
            return story;
        }

        [Fact]
        public void TheGoodEndingWorks() {
            Story story = Play(Good);
            Assert.True(story.World.Won);
            Assert.Equal(Ending.Civolo, story.Ending);
            Assert.Equal(-1, story.Fatal);
        }

        [Fact]
        public void NothingShorterMakesIt() => Assert.Equal(Good.Length, new Solver().Distance(World.New));

        [Fact]
        public void RandomMovesNeverMakeIt() {
            var random = new Random(1);
            for (int i = 0; i < 20000; i++) {
                World w = World.New;
                for (int j = 0; j < Story.Length; j++) {
                    Move[] able = [.. World.Moves.Where(m => w.TryDo(m, out _))];
                    w.TryDo(able[random.Next(able.Length)], out w);
                }
                Assert.False(w.Won);
            }
        }

        [Fact]
        public void EveryWorldIsSound() {
            var keys = new Dictionary<ulong, World>();
            foreach (World w in Reachable()) {
                Assert.True(keys.TryAdd(w.Key(), w), "Two worlds share a key");
                Assert.InRange(w.Magma, 0, World.MaxMagma);
                Assert.InRange(w.Heat, 0, World.MaxHeat);
                Assert.InRange(w.Lake, 0, World.MaxLake);
                Assert.InRange(w.Cloud, 0, World.MaxCloud);
                Assert.Equal(w.Folk == Folk.Human, w.Town != Town.None);
                if (w.Lake == 0) Assert.Equal(Life.None, w.Life);
            }
        }

        [Fact]
        public void EveryEndingCanBeFound() {
            var solver = new Solver();
            var found = new HashSet<Ending>();
            var seen = new HashSet<(ulong, bool, int)>();
            var queue = new Queue<(World World, bool Buried, int Lost, int Moves)>();
            queue.Enqueue((World.New, false, 0, 0));
            while (queue.TryDequeue(out var at)) {
                foreach (Move move in World.Moves) {
                    if (!at.World.TryDo(move, out World next)) continue;
                    bool buried = at.Buried || at.World.Town > Town.None && next.Ground == Ground.Lava;
                    int moves = at.Moves + 1;
                    int lost = at.Lost == 0 && solver.CanWin(next, Story.Length - moves) ? 0 : at.Lost + 1;
                    Ending ending = Endings.Of(next, buried);
                    bool ended = next.Won || lost > 0 && ending != Ending.LonelyRock || lost > Story.Mercy || moves == Story.Length;
                    if (ended) found.Add(ending);
                    if (!ended && seen.Add((next.Key(), buried, lost))) queue.Enqueue((next, buried, lost, moves));
                }
            }
            Assert.Equal(Endings.Count, Enum.GetValues<Ending>().Length);
            Assert.Equal(Enum.GetValues<Ending>(), found.Order());
        }

        [Theory]
        [MemberData(nameof(AllEndings))]
        public void EachEndingHasARun(Ending ending) {
            Story story = Play(Runs[ending]);
            Assert.Equal(ending, story.Ending);
            Assert.Equal(ending == Ending.Civolo, story.World.Won);
            int fatal = ending switch {
                Ending.Civolo => -1,
                Ending.LonelyRock => story.Moves.Count - 1 - Story.Mercy,
                _ => story.Moves.Count - 1,
            };
            Assert.Equal(fatal, story.Fatal);
        }

        [Fact]
        public void ALostPlanetCanStillTurnIntoSomething() {
            Story story = Play(Moon);
            Assert.Equal(0, story.Fatal);
            Assert.Null(story.Ending);
            Assert.True(story.TryDo(Comet(Site.Plain), out _));
            Assert.Equal(Ending.Bullseye, story.Ending);
        }

        [Fact]
        public void ACorkedVolcanoBlowsAfterTheEnding() {
            Story story = Play(Runs[Ending.Pressure]);
            Assert.True(story.GoOn(out _, out _));
            Assert.Equal(Boulder.Gone, story.World.Boulder);
            Assert.False(story.GoOn(out _, out _));
        }

        [Fact]
        public void TheDinoStarvesAfterTheEnding() {
            Story story = Play(Runs[Ending.DinoWorld]);
            Assert.Equal(Folk.Dino, story.World.Folk);
            while (story.GoOn(out _, out _)) { }
            Assert.Equal(Folk.Bones, story.World.Folk);
            Assert.Equal(Ground.Soil, story.World.Ground);
        }

        [Fact]
        public void ThePlanetSettlesDownAfterEveryEnding() {
            var solver = new Solver();
            var random = new Random(3);
            for (int i = 0; i < 2000; i++) {
                var story = new Story(solver);
                Assert.False(story.GoOn(out _, out _));
                while (story.Ending == null) {
                    // Mostly good moves, so it gets far enough to have something to lose.
                    Move move = World.Moves[random.Next(World.Moves.Length)];
                    if (!story.World.TryDo(move, out World next)) continue;
                    if (random.Next(10) > 0 && !solver.CanWin(next, Story.Length - story.Moves.Count - 1)) continue;
                    story.TryDo(move, out _);
                }
                Ending? ending = story.Ending;
                int moves = story.Moves.Count;
                for (int steps = 0; story.GoOn(out _, out _); steps++) Assert.True(steps < 5);
                Assert.Equal(ending, story.Ending);
                Assert.Equal(moves, story.Moves.Count);
            }
        }

        [Fact]
        public void EveryEndingHasItsOwnText() {
            Ending[] endings = Enum.GetValues<Ending>();
            Assert.Distinct(endings.Select(Endings.Name));
            Assert.Distinct(endings.Select(Endings.Line));
        }

        [Fact]
        public void TheMoveThatRuinedItIsRemembered() {
            Story story = Play(Erupt, Comet(Site.Lake), Rain(Site.Plain));
            Assert.Equal(Ground.Obsidian, story.World.Ground);
            Assert.Equal(2, story.Fatal);
            Assert.Equal(Ending.Glass, story.Ending);
        }

        [Fact]
        public void AMoveThatDoesNothingStillTakesTime() {
            World hot = Play(Erupt).World;
            Assert.True(hot.TryDo(Sun(Site.Volcano), out World hit, out World next));
            Assert.Equal(hot, hit);
            Assert.Equal(hot.Heat - 1, next.Heat);
        }

        [Fact]
        public void ThereIsAlwaysAMove() {
            foreach (World w in Reachable()) {
                if (w.Won) continue;
                Assert.Contains(World.Moves, m => w.TryDo(m, out _));
            }
        }

        [Fact]
        public void EveryRunEnds() {
            var solver = new Solver();
            var random = new Random(2);
            for (int i = 0; i < 2000; i++) {
                var story = new Story(solver);
                while (story.Ending == null) {
                    story.TryDo(World.Moves[random.Next(World.Moves.Length)], out _);
                    Assert.True(story.Moves.Count <= Story.Length);
                }
                Assert.False(story.TryDo(Sun(Site.Hill), out _));
            }
        }

        [Fact]
        public void WastingTimeEndsTheRun() {
            int spare = Story.Length - Good.Length;
            Story story = Play([.. Enumerable.Repeat(Sun(Site.Hill), spare)]);
            Assert.Equal(-1, story.Fatal);

            for (int i = 0; i <= Story.Mercy; i++) {
                Assert.Null(story.Ending);
                Assert.True(story.TryDo(Sun(Site.Hill), out _));
            }
            Assert.Equal(spare, story.Fatal);
            Assert.Equal(Ending.LonelyRock, story.Ending);
        }

        [Fact]
        public void TheLastMoveCanStillMakeIt() {
            Story story = Play([.. Enumerable.Repeat(Sun(Site.Hill), Story.Length - Good.Length), .. Good]);
            Assert.Equal(Story.Length, story.Moves.Count);
            Assert.Equal(Ending.Civolo, story.Ending);
        }

        [Fact]
        public void ASmallCloudOnlyHasASpark() {
            World w = Play(Erupt, Comet(Site.Lake)).World;
            Assert.Equal(1, w.Cloud);
            Assert.True(w.TryDo(Zap(Site.Lake), out World hit, out _));
            Assert.Equal(w with { Cloud = 0 }, hit);
        }

        [Fact]
        public void ACorkOnlyHoldsUntilTheNextEruption() {
            World w = Play(Drop(Site.Volcano)).World;
            Assert.True(w.TryDo(Erupt, out w));
            Assert.Equal(Boulder.Gone, w.Boulder);
            Assert.Equal(Ground.Lava, w.Ground);
        }

        [Fact]
        public void AColdPlanetFreezesTheComet() {
            World w = Play(Comet(Site.Lake)).World;
            Assert.True(w.Ice);
            Assert.Equal(0, w.Cloud);
            Assert.False(Play(Comet(Site.Lake), Sun(Site.Lake)).World.Ice);
        }

        [Fact]
        public void NewtsNeedTreesToBecomeApes() {
            Move[] start = [Erupt, Comet(Site.Lake), Sun(Site.Lake), Zap(Site.Lake), Rain(Site.Plain)];
            Assert.Equal(Folk.Ape, Play([.. start, Rain(Site.Plain), Moon, Sun(Site.Lake)]).World.Folk);
            Assert.Equal(Folk.Dino, Play([.. start, Moon, Sun(Site.Lake)]).World.Folk);
        }

        [Fact]
        public void AnEarlyRiverLeaks() {
            World w = Play(Erupt, Comet(Site.Lake), Sun(Site.Lake), River).World;
            Assert.True(w.TryDo(Rain(Site.Hill), out World next));
            // The rain runs down to the lake and the river takes it right back out.
            Assert.Equal(w.Lake, next.Lake);
            Assert.True(next.Leaking);
        }

        [Fact]
        public void AStoneBeforeAFarmIsAHenge() {
            Story story = Play([.. Ape, Zap(Site.Plain), Drop(Site.Plain)]);
            Assert.Equal(Boulder.Henge, story.World.Boulder);
            Assert.Equal(Ape.Length + 1, story.Fatal);
        }

        [Fact]
        public void AnEruptionBuriesTheTown() {
            Story story = Play([.. Ape, Zap(Site.Plain), River, Erupt]);
            Assert.Equal(Town.None, story.World.Town);
            Assert.Equal(Folk.Bones, story.World.Folk);
        }

        [Fact]
        public void ARiverKeepsTheVillageAliveUntilItsDry() {
            World w = Play([.. Ape, Zap(Site.Plain), River, Rain(Site.Hill), Rain(Site.Hill)]).World;
            Assert.True(w.Lake > 0);
            while (w.Lake > 0) {
                int lake = w.Lake;
                Assert.True(w.TryDo(Sun(Site.Plain), out w));
                Assert.Equal(Town.Village, w.Town);
                Assert.Equal(lake - 1, w.Lake);
            }
            Assert.True(w.TryDo(Sun(Site.Plain), out w));
            Assert.Equal(Town.Camp, w.Town);
        }

        [Fact]
        public void NoMoveTearsATownDownJustToRebuildIt() {
            foreach (World w in Reachable()) {
                foreach (Move move in World.Moves) {
                    if (!w.TryDo(move, out World hit, out World next) || hit.Town == w.Town) continue;
                    Assert.NotEqual(w.Town, next.Town);
                }
            }
        }

        private static List<World> Reachable() {
            var seen = new HashSet<World> { World.New };
            var all = new List<World> { World.New };
            for (int i = 0; i < all.Count; i++) {
                foreach (Move move in World.Moves) {
                    if (all[i].TryDo(move, out World next) && seen.Add(next)) all.Add(next);
                }
            }
            return all;
        }
    }
}
