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
                for (int j = 0; j < 40; j++) {
                    Move[] able = [.. World.Moves.Where(m => w.TryDo(m, out _))];
                    if (able.Length == 0) break;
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
            var queue = new Queue<(World World, bool Buried, int Lost)>();
            queue.Enqueue((World.New, false, 0));
            while (queue.TryDequeue(out var at)) {
                foreach (Move move in World.Moves) {
                    if (!at.World.TryDo(move, out World next)) continue;
                    bool buried = at.Buried || at.World.Town > Town.None && next.Ground == Ground.Lava;
                    int lost = solver.CanWin(next) ? 0 : Math.Min(at.Lost + 1, Story.Mercy + 1);
                    if (next.Won || lost > Story.Mercy || lost > 0 && !Story.HasMoves(next)) found.Add(Endings.Of(next, buried));
                    if (!next.Won && seen.Add((next.Key(), buried, lost))) queue.Enqueue((next, buried, lost));
                }
            }
            Assert.Equal(Endings.Count, Enum.GetValues<Ending>().Length);
            Assert.Equal(Enum.GetValues<Ending>(), found.Order());
        }

        [Fact]
        public void TheMoveThatRuinedItIsRemembered() {
            Story story = Play(Erupt, Comet(Site.Lake), Rain(Site.Plain));
            Assert.Equal(Ground.Obsidian, story.World.Ground);
            Assert.Equal(2, story.Fatal);
            Assert.Null(story.Ending);
        }

        [Fact]
        public void AMoveThatDoesNothingTakesNoTime() {
            World hot = Play(Erupt).World;
            Assert.False(hot.TryDo(Sun(Site.Volcano), out World next));
            Assert.Equal(hot, next);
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
            Story story = Play(Erupt, Comet(Site.Lake), Sun(Site.Lake), River);
            int lake = story.World.Lake;
            Assert.True(story.TryDo(Rain(Site.Hill), out _));
            // The rain runs down to the lake and the river takes it right back out.
            Assert.Equal(lake, story.World.Lake);
            Assert.True(story.World.Leaking);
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
