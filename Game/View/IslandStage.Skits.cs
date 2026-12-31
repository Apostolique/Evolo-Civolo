using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class IslandStage {
        private const float _others = Scripts.Others;

        private void UpdateScripts(float dt) {
            foreach (Actor who in new[] { _castaway, _crab, _barrel, _gull, _nut, _half, _flying }) who.Update(dt);
            if (_gullIsHome && !_gull.Moving) _gull.At = GullHome;
            if (!_sharkIsBusy) {
                float x = 105f + MathF.Sin(_time * 0.7f) * 78f;
                _sharkX = MathHelper.Lerp(_sharkX, _jaws.Target > 0f ? _sharkX : x, 1f - MathF.Exp(-3f * dt));
            }

            _scripts.Update(dt);
            if (!_scripts.Any) _rush = false;
        }

        /// <summary>What the player did, then the water, then what everyone thinks of it.</summary>
        private IEnumerable<float> Play(Nudge move, Island was, Island hit, Island next) {
            foreach (float wait in Act(move, was, hit)) yield return wait;
            yield return _others;
            Show(hit);

            if (hit.End == null) {
                _sounds.Chime(_day.Moves.Count - 1);
                foreach (float wait in Rise(hit, next)) yield return wait;
                if (next.End is IslandEnding late) {
                    foreach (float wait in TooBad(late, hit)) yield return wait;
                }
                yield return _others;
                Show(next);
            }

            if (next.End is not IslandEnding ending) yield break;
            yield return ending == IslandEnding.BonVoyage ? 2.6f : 1.1f;
            Announce(ending);
        }
        private void Show(Island island) {
            _shown = island;
            Settle();
        }

        /// <summary>The water comes up, and brings something or takes something.</summary>
        private IEnumerable<float> Rise(Island was, Island next) {
            _tide.Target = next.Tide;
            _sounds.Wave();
            yield return 0.4f;
            _shown = was with { Tide = next.Tide };

            if (!was.ShortsAreHere && _shown.ShortsAreHere) {
                _drift.Target = 1f;
                _squawk = 1f;
                _sounds.Quack();
                yield return 0.7f;
            }
            if (!was.SharkIsHere && _shown.SharkIsHere) {
                _sharkX = -120f;
                _fin.Target = 1f;
                _sounds.Lurk();
                yield return 0.9f;
            }
            if (was.FireIsLit && !_shown.FireIsLit) {
                _fire.Target = 0f;
                _sounds.Sizzle();
                _particles.Burst(P(OnGround(_fireX) + new Vector2(0f, 20f)), 16, 170f, 1.2f, 15f, new Color(Palette.Cream, 0.6f), -200f, 16f);
                yield return 0.25f;
            }
            if (_aboard || was.Castaway == Castaway.Asleep) yield break;
            if (_shown.Aboard && (next.End is null or IslandEnding.Atlantis)) {
                foreach (float wait in GetsOn()) yield return wait;
            } else if (CampX(was.Tide) != CampX(next.Tide)) {
                yield return Walk(_castaway, 300f, CampX(next.Tide));
            }
        }
        private IEnumerable<float> GetsOn() {
            _pose = Pose.Standing;
            // Around the fire.
            Vector2 deck = RaftAt + new Vector2(66f, 0f);
            yield return Walk(_castaway, 380f, _fireX + 40f);
            yield return _castaway.Go(420f, Arc(_castaway.At, deck, 90f));
            _aboard = true;
            _castaway.Put(_castaway.At, true);
            _sounds.Creak();
            _lift.Velocity -= 2f;
            yield return 0.25f;
        }

        /// <summary>What goes wrong once the water is up.</summary>
        private IEnumerable<float> TooBad(IslandEnding ending, Island was) => ending switch {
            IslandEnding.LooseEnds => TheCrabCuts(),
            IslandEnding.ToughNut => NobodyCanOpenIt(was),
            IslandEnding.NewFriend => MakesAFriend(LooseX(0)),
            IslandEnding.JustADoor => ItSinks(),
            IslandEnding.NiceShorts => TheSharkGetsDressed(),
            IslandEnding.Atlantis => TheIslandIsGone(),
            _ => [],
        };

        private IEnumerable<float> TheCrabCuts() {
            _claws.Target = 1f;
            yield return 0.2f;
            yield return Walk(_crab, 260f, _raftX - 118f);
            for (int i = 0; i < 4; i++) {
                _claws.Velocity = 8f;
                _sounds.Tick();
                _particles.Burst(P(_crab.At + new Vector2(60f, 60f)), 3, 160f, 0.4f, 5f, Palette.Sand, 500f);
                yield return 0.16f;
            }
            _broken = true;
            _sounds.Creak();
            yield return 0.12f;
            _sounds.Thud(-0.2f);
            _shake = 12f;
            Puff(OnGround(_raftX), 14);
            _squawk = 1f;
            yield return 0.5f;
        }

        private IEnumerable<float> NobodyCanOpenIt(Island was) {
            if (was.Castaway == Castaway.Asleep) {
                foreach (float wait in OnTheHead()) yield return wait;
            }
            _pose = Pose.Gnawing;
            _castaway.Left = false;
            for (int i = 0; i < 3; i++) {
                _sounds.Thud(0.5f + 0.1f * i);
                Hop(_castaway);
                _particles.Burst(P(_castaway.At + new Vector2(38f, 92f)), 4, 200f, 0.4f, 6f, Palette.LavaHot, 400f);
                yield return 0.4f;
            }
            _sounds.Boing(-0.3f);
            yield return 0.3f;
        }

        private IEnumerable<float> MakesAFriend(float x) {
            _pose = Pose.Standing;
            if (_aboard) {
                _castaway.Put(RaftAt + new Vector2(66f, 0f), true);
                _aboard = false;
                yield return _castaway.Go(420f, Arc(_castaway.At, OnGround(_raftX + 130f), 60f));
            }
            yield return Walk(_castaway, 340f, x - 60f) + 0.1f;
            _castaway.Left = false;
            for (int i = 0; i < 5; i++) {
                _sounds.Pop(0.1f * i);
                _particles.Burst(P(OnGround(x) + new Vector2(0f, 26f)), 5, 170f, 0.5f, 6f, i % 2 == 0 ? Palette.Red : Palette.Leaf, 200f);
                yield return 0.13f;
            }
            _nut.Shown = false;
            _shown = _shown with { End = IslandEnding.NewFriend };
            _heartTime = 0f;
            _heartAt = OnGround(x) + new Vector2(-20f, 100f);
            _sounds.Shine();
            yield return 0.9f;
            _pose = Pose.Sitting;
        }

        private IEnumerable<float> ItSinks() {
            _sounds.Creak();
            for (int i = 0; i < 10; i++) {
                for (int j = 0; j < 3; j++) Bubble(new Vector2(_raftX + Particles.Range(-100f, 100f), Ground(_raftX) + 16f));
                if (i % 3 == 0) _sounds.Pop(-0.4f);
                yield return 0.09f;
            }
            _sunk = true;
            _gullIsHome = false;
            _squawk = 1f;
            _sounds.Quack();
            yield return _gull.Go(520f, GullHome);
        }

        private IEnumerable<float> TheSharkGetsDressed() {
            _sharkIsBusy = true;
            for (float t = 0f; t < 1f; t += 0.1f) {
                _sharkX = MathHelper.Lerp(_sharkX, ShortsAt.X + 60f, 0.4f);
                yield return 0.05f;
            }
            _sounds.Splash();
            Splash(ShortsAt.X, 16);
            _drift.Set(0f);
            _fin.Target = 0f;
            yield return 0.7f;
            _sharkIsDressed = true;
            _sharkX = 130f;
            _fin.Target = 1f;
            _jaws.Target = 1f;
            _sounds.Splash();
            Splash(_sharkX, 18);
            yield return 0.4f;
            _sounds.Shine();
            yield return 0.5f;
            _sharkIsBusy = false;
        }

        private IEnumerable<float> TheIslandIsGone() {
            _tide.Target = _underwater;
            _sounds.Wave();
            if (!_aboard) {
                _castaway.Fright = 1f;
                _pose = Pose.Standing;
                yield return _castaway.Go(420f, OnGround(_treeX - 20f), _treetop);
                _castaway.Fright = 0f;
            }
            yield return 1.1f;
        }

        private IEnumerable<float> Act(Nudge move, Island was, Island hit) => move switch {
            { Tool: Tool.Tree } => TheTreeShakes(was, hit),
            { Tool: Tool.Barrel } => TheBarrelRolls(hit),
            { Tool: Tool.Cloud } => TheCloudBlows(was, hit),
            { Spot: Spot.Fire } => IntoTheFire(move.Tool),
            { Tool: Tool.Bottle, Spot: Spot.Castaway } => HappyHour(),
            { Tool: Tool.Bottle, Spot: Spot.Crab } => TheCrabMovesIn(),
            { Tool: Tool.Bottle } => TheMailGoesOut(was),
            { Tool: Tool.Shorts, Spot: Spot.Raft } => TheSailGoesUp(),
            { Tool: Tool.Shorts } => PutsThemOn(),
            { Tool: Tool.Coconut, Spot: Spot.Crab } => TheCrabGetsOne(was, hit),
            { Tool: Tool.Coconut, Spot: Spot.Castaway } => TheCastawayGetsOne(was, hit),
            { Tool: Tool.Coconut } => OverboardItGoes(was, hit),
            _ => [],
        };

        private IEnumerable<float> TheTreeShakes(Island was, Island hit) {
            _bendSpeed += 500f;
            _sounds.Whoosh();
            for (int i = 0; i < 12; i++) DropLeaf();
            yield return 0.12f;
            if (hit.Coconuts == was.Coconuts) {
                // That was all of it.
                _squawk = 1f;
                yield return 0.5f;
                yield break;
            }
            if (was.Castaway == Castaway.Asleep) {
                foreach (float wait in OnTheHead()) yield return wait;
                yield break;
            }
            _shown = _shown with { Coconuts = hit.Coconuts };
            Fall(hit.Coconuts);
            Vector2 to = OnGround(LooseX(was.Loose));
            yield return _nut.Go(1000f, to);
            _sounds.Thud(0.3f);
            Puff(to, 6);
            yield return _nut.Go(300f, Arc(to, to, 34f));
            _nut.Shown = false;
            _shown = _shown with { Loose = hit.Loose };
        }
        /// <summary>It hangs right over whoever is sleeping there.</summary>
        private IEnumerable<float> OnTheHead() {
            Vector2 head = OnGround(_napX + 50f) + new Vector2(0f, 44f), to = OnGround(LooseX(0));
            _shown = _shown with { Coconuts = 1 };
            Fall(1);
            yield return _nut.Go(1000f, head);
            _sounds.Thud(0.8f);
            _sounds.Boing();
            _shake = 9f;
            _particles.Burst(P(head), 12, 340f, 0.6f, 8f, Palette.LavaHot, 500f);
            _bump.Target = 1f;
            _pose = Pose.Standing;
            _castaway.Left = true;
            _castaway.Fright = 1f;
            Hop(_castaway);
            yield return _nut.Go(420f, Arc(head, to, 110f));
            _nut.Shown = false;
            _shown = _shown with { Loose = 1, Castaway = Castaway.Hungry };
            _sounds.Thud(0.3f);
            yield return 0.35f;
            _castaway.Fright = 0f;
            yield return Walk(_castaway, 260f, _campX);
            _castaway.Left = true;
            _pose = Pose.Sitting;
        }
        private void Fall(int i) {
            _nut.Put(new Vector2(_treeX, Ground(_treeX)) + IslandSprites.Nut(i, _bend), true);
        }

        private IEnumerable<float> TheBarrelRolls(Island hit) {
            _barrel.At = new Vector2(_barrelX - _pull * 26f, _barrel.At.Y);
            _pull = 0f;
            _sounds.Creak();
            var path = new List<Vector2>();
            for (float x = _barrel.At.X; x > _raftX + 100f; x -= 14f) {
                // It clears the fire.
                float up = 78f * Hop(Ramp(x, _fireX - 58f, _fireX + 82f));
                path.Add(new Vector2(x, Ground(x) + _barrelSize + up));
            }
            float way = _barrel.Go(620f, path.ToArray());
            if (hit.End == IslandEnding.SpeedBump) {
                yield return 0.16f;
                _pose = Pose.Flat;
                _sounds.Thud(-0.3f);
                _sounds.Boing(-0.5f);
                _shake = 16f;
                Puff(OnGround(_napX), 12);
                yield return way - 0.16f;
            } else {
                for (float t = 0f; t < way; t += 0.12f) {
                    if ((int)(t / 0.12f) % 2 == 0) _sounds.Thud(-0.5f);
                    yield return MathF.Min(0.12f, way - t);
                }
            }
            _barrel.Shown = false;
            _shown = _shown with { Barrel = true };
            _lift.Target = 1f;
            _sounds.Thud();
            _shake = MathF.Max(_shake, 8f);
            Puff(OnGround(_raftX + 60f), 10);
            _squawk = 1f;
            yield return 0.45f;
        }

        private IEnumerable<float> TheCloudBlows(Island was, Island hit) {
            _blowing = true;
            _breath = 1f;
            _gust = 1f;
            _sounds.Whoosh();
            for (int i = 0; i < 14; i++) {
                for (int j = 0; j < 2; j++) {
                    var from = new Vector2(CloudHome.X - 20f, CloudHome.Y + 20f);
                    Vector2 to = P(Particles.Range(120f, 760f), Particles.Range(200f, 640f));
                    _particles.Add(from, (to - from) / 0.45f, 0.45f, 5f, new Color(Color.White, 0.75f), streak: true);
                }
                _bendSpeed -= 60f;
                _breath = 1f - i / 14f;
                if (i == 5 && hit.End == IslandEnding.Barbecue) _scripts.Run(SparksFly(was));
                yield return 0.04f;
            }
            _blowing = false;
            if (hit.End == IslandEnding.Barbecue) yield break;
            if (hit.End == null) {
                yield return 0.4f;
                yield break;
            }

            if (hit.Won) {
                _leaving = true;
                _squawk = 1f;
                _sounds.Won();
                for (int i = 0; i < 6; i++) {
                    Color c = i % 3 == 0 ? Palette.LavaHot : i % 3 == 1 ? Palette.Cream : Palette.Hex(0xFF7FA5);
                    _particles.Burst(P(180f + i * 140f, 560f + i % 3 * 190f), 14, 600f, 1.3f, 11f, c, 300f);
                    yield return 0.12f;
                }
                yield break;
            }
            foreach (float wait in TheSharkEats()) yield return wait;
        }
        private IEnumerable<float> TheSharkEats() {
            _sharkIsBusy = true;
            _fin.Target = 0f;
            _sounds.Lurk();
            for (int i = 0; i < 12; i++) {
                _away = 0.14f * Smooth(i / 11f);
                yield return 0.05f;
            }
            Vector2 raft = RaftAt;
            _sharkX = raft.X - 150f;
            _bite.Set(1f);
            _fin.Target = 1f;
            _jaws.Target = 1f;
            _sounds.Splash();
            Splash(_sharkX, 22);
            _castaway.Put(raft + new Vector2(66f, 0f), true);
            _castaway.Fright = 1f;
            _aboard = false;
            _pose = Pose.Standing;
            _sounds.Shriek(-0.2f);
            _gullIsHome = false;
            _squawk = 1f;
            _gull.Go(620f, _treetop + new Vector2(0f, 40f));
            float flight = _castaway.Go(900f, Arc(_castaway.At, OnGround(CampX(_shown.Tide)), 330f));
            yield return 0.3f;
            _eaten = true;
            _away = 0f;
            _bite.Target = 0f;
            _sounds.Thud(-0.4f);
            _sounds.Boom();
            _shake = 20f;
            _particles.Burst(P(raft), 20, 460f, 0.9f, 9f, Palette.Wood, 900f);
            yield return MathF.Max(0f, flight - 0.3f);
            _sounds.Thud(0.2f);
            _castaway.Fright = 0f;
            _castaway.Left = true;
            yield return 0.4f;
            _sharkIsBusy = false;
        }

        // The fire doesn't care whether it was meant for it.
        private IEnumerable<float> SparksFly(Island was) {
            _fire.Target = 2f;
            _sounds.Sizzle();
            Vector2 fire = OnGround(_fireX) + new Vector2(0f, 60f);
            Vector2 to = was.Sail ? RaftAt + new Vector2(20f, 130f) : _treetop;
            for (int i = 0; i < 16; i++) {
                Vector2 way = (P(to) - P(fire)) / 0.5f;
                _particles.Add(P(fire), way + new Vector2(Particles.Range(-90f, 90f), Particles.Range(-90f, 90f)), 0.5f, 8f, i % 2 == 0 ? Palette.LavaHot : Palette.Lava);
                yield return 0.03f;
            }
            _burnt = was.Sail ? Tool.Shorts : Tool.Tree;
            _sounds.Boom();
            _shake = 14f;
            _particles.Burst(P(to), 30, 380f, 0.9f, 15f, Palette.Lava, -200f, 10f);
            _particles.Burst(P(to), 16, 240f, 1.6f, 18f, new Color(Palette.Ink, 0.5f), -200f, 16f);
            if (was.Sail) _squawk = 1f;
            foreach (float wait in AShipGoesBy(was)) yield return wait;
        }
        private IEnumerable<float> AShipGoesBy(Island was) {
            yield return 0.3f;
            if (was.Castaway == Castaway.Asleep) {
                _castaway.Fright = 1f;
                _pose = Pose.Standing;
                Hop(_castaway);
                yield return 0.4f;
                _castaway.Fright = 0f;
                yield return Walk(_castaway, 320f, _campX);
            } else if (_aboard) {
                _aboard = false;
                _castaway.Put(OnGround(_campX), true);
            }
            _castaway.Left = true;
            _pose = Pose.Waving;
            _ship.Target = 1f;
            yield return 1.1f;
            _sounds.Horn();
            yield return 1.2f;
        }

        private IEnumerable<float> IntoTheFire(Tool tool) {
            Vector2 fire = OnGround(_fireX) + new Vector2(0f, 20f);
            Take(tool);
            foreach (float wait in Throw(tool, fire)) yield return wait;
            Island was = _shown;
            _fire.Target = 2f;
            _fire.Velocity = 14f;
            _shake = 18f;
            _sounds.Boom();
            _particles.Burst(P(fire), 34, 620f, 0.9f, 13f, Palette.LavaHot, 500f);
            _particles.Burst(P(fire), 18, 300f, 1.5f, 18f, new Color(Palette.Ink, 0.5f), -260f, 18f);
            foreach (float wait in AShipGoesBy(was)) yield return wait;
        }

        private IEnumerable<float> HappyHour() {
            bool asleep = _shown.Castaway == Castaway.Asleep;
            Take(Tool.Bottle);
            _flying.At = new Vector2(_held.X, _ground - _held.Y);
            _flying.Shown = true;
            _tool = Tool.Bottle;
            yield return _flying.Go(900f, CastawayAt + new Vector2(asleep ? 50f : 0f, 80f));
            _pouring = true;
            for (int i = 0; i < 4; i++) {
                _sounds.Pop(-0.3f + 0.12f * i);
                _particles.Add(P(_flying.At + new Vector2(-24f, -14f)), new Vector2(-20f, 120f), 0.35f, 7f, Palette.Hex(0xE08A3C), 500f);
                _belly.Target = (i + 1) / 4f;
                yield return 0.24f;
            }
            _pouring = false;
            _flying.Shown = false;
            if (!asleep) yield return Walk(_castaway, 200f, _napX);
            _pose = Pose.Siesta;
            _sounds.Boing(-0.4f);
            yield return 0.6f;
        }

        private IEnumerable<float> TheCrabMovesIn() {
            Take(Tool.Bottle);
            foreach (float wait in Throw(Tool.Bottle, _crab.At)) yield return wait;
            _sounds.Tick();
            _claws.Velocity = 10f;
            _heartTime = 0f;
            _heartAt = _crab.At + new Vector2(0f, 90f);
            yield return 0.35f;
            _shown = _shown with { CrabIsHome = true };
            Puff(_crab.At, 8);
            _sounds.Pop(0.5f);
            Hop(_crab);
            yield return 0.6f;
        }

        private IEnumerable<float> TheMailGoesOut(Island was) {
            Take(Tool.Bottle);
            foreach (float wait in Throw(Tool.Bottle, new Vector2(95f, Level))) yield return wait;
            _sounds.Splash();
            Splash(95f, 12);
            _flying.Shown = true;
            _tool = Tool.Bottle;
            yield return _flying.Go(300f, new Vector2(-180f, Level)) + 0.5f;
            _sounds.Tick();
            yield return _flying.Go(420f, new Vector2(150f, Level + 4f));
            _sounds.Splash();
            if (was.Castaway == Castaway.Asleep) Hop(_castaway);
            _pose = Pose.Standing;
            yield return _flying.Go(700f, Arc(_flying.At, OnGround(_campX) + new Vector2(0f, 70f), 200f));
            _flying.Shown = false;
            _castaway.Put(OnGround(_campX), true);
            _castaway.Left = true;
            _pose = Pose.Reading;
            _sounds.Shine();
            _heartTime = 0f;
            _heartAt = _castaway.At + new Vector2(0f, 170f);
            yield return 1f;
        }

        private IEnumerable<float> TheSailGoesUp() {
            _drift.Set(0f);
            foreach (float wait in Throw(Tool.Shorts, RaftAt + new Vector2(0f, 70f))) yield return wait;
            _sail.Set(0f);
            _sail.Target = 1f;
            _shown = _shown with { Sail = true };
            _sounds.Whoosh();
            yield return 0.25f;
            _squawk = 1f;
            _sounds.Quack();
            Hop(_gull);
            yield return 0.45f;
        }
        private IEnumerable<float> PutsThemOn() {
            _drift.Set(0f);
            foreach (float wait in Throw(Tool.Shorts, CastawayAt)) yield return wait;
            _shown = _shown with { Sail = true, End = IslandEnding.NiceShorts };
            _sail.Set(0f);
            Puff(_castaway.At + new Vector2(0f, 40f), 10);
            _sounds.Pop();
            _pose = Pose.Standing;
            _dressed = true;
            Hop(_castaway);
            yield return 0.4f;
            _sounds.Shine();
            yield return Walk(_castaway, 220f, _campX + 70f);
            yield return Walk(_castaway, 220f, _campX);
        }

        private IEnumerable<float> TheCrabGetsOne(Island was, Island hit) {
            Take(Tool.Coconut);
            foreach (float wait in Throw(Tool.Coconut, _crab.At + new Vector2(20f, 60f))) yield return wait;
            if (was.CrabIsHome) {
                _sounds.Boing(0.6f);
                Hop(_crab);
                foreach (float wait in RollsBack(_flying.At, was.Loose)) yield return wait;
                yield break;
            }

            _claws.Target = 1f;
            _nut.Put(_flying.At, true);
            for (int i = 0; i < 3; i++) {
                _claws.Velocity = 9f;
                _sounds.Tick();
                yield return 0.13f;
            }
            _nut.Shown = false;
            _half.Put(_crab.At + new Vector2(84f, -2f), true);
            _sounds.Thud(0.7f);
            _particles.Burst(P(_crab.At + new Vector2(30f, 80f)), 14, 300f, 0.7f, 8f, Palette.Cream, 700f);
            _claws.Target = 0f;
            yield return 0.2f;

            // There's always room for one more.
            _pose = Pose.Standing;
            if (_aboard) {
                _castaway.Put(RaftAt, true);
                _aboard = false;
            }
            yield return Walk(_castaway, 470f, _half.At.X + 34f);
            for (int i = 0; i < 4; i++) {
                _sounds.Pop(0.2f + 0.1f * i);
                Hop(_castaway);
                _particles.Burst(P(_half.At + new Vector2(20f, 60f)), 4, 170f, 0.4f, 5f, Color.White, 500f);
                yield return 0.16f;
            }
            _half.Shown = false;
            _belly.Target = 1f;
            _bump.Target = 0f;
            _heartTime = 0f;
            _heartAt = _castaway.At + new Vector2(0f, 150f);
            _squawk = 1f;
            yield return 0.3f;
            yield return Walk(_castaway, 400f, hit.End == null ? CampX(was.Tide) : _napX);
            if (hit.End == null) yield break;
            _belly.Target = 1.5f;
            _pose = Pose.Siesta;
            _sounds.Boing(-0.4f);
            yield return 0.5f;
        }

        private IEnumerable<float> TheCastawayGetsOne(Island was, Island hit) {
            Take(Tool.Coconut);
            if (hit.End == IslandEnding.NewFriend) {
                float x = CastawayAt.X + 90f;
                foreach (float wait in Throw(Tool.Coconut, OnGround(x) + new Vector2(0f, 24f))) yield return wait;
                _nut.Put(OnGround(x) + new Vector2(0f, 24f), true);
                foreach (float wait in MakesAFriend(x)) yield return wait;
                yield break;
            }
            foreach (float wait in Throw(Tool.Coconut, CastawayAt + new Vector2(0f, 20f))) yield return wait;
            _pose = Pose.Gnawing;
            for (int i = 0; i < 2; i++) {
                _sounds.Thud(0.6f);
                Hop(_castaway);
                yield return 0.35f;
            }
            _sounds.Boing(-0.3f);
            _pose = _shown.FireIsLit ? Pose.Sitting : Pose.Standing;
            foreach (float wait in RollsBack(CastawayAt, was.Loose)) yield return wait;
        }

        private IEnumerable<float> OverboardItGoes(Island was, Island hit) {
            Take(Tool.Coconut);
            var sea = new Vector2(95f, Level);
            if (hit.SharkIsFull != was.SharkIsFull) {
                _sharkIsBusy = true;
                _sharkX = 112f;
                _jaws.Target = 1f;
                _bite.Target = 1f;
                _sounds.Splash();
                Splash(_sharkX, 18);
                foreach (float wait in Throw(Tool.Coconut, new Vector2(_sharkX + 62f, Level + 62f))) yield return wait;
                _bite.Target = 0f;
                _bite.Velocity = -12f;
                _sounds.Thud(0.3f);
                _shake = 10f;
                yield return 0.3f;
                _shown = _shown with { SharkIsFull = true };
                _sounds.Pop(-0.6f);
                _heartTime = 0f;
                _heartAt = new Vector2(_sharkX + 60f, Level + 130f);
                yield return 0.8f;
                _jaws.Target = 0f;
                _fin.Target = 0f;
                _sounds.Splash();
                Splash(_sharkX, 10);
                yield return 0.4f;
                _sharkIsBusy = false;
                yield break;
            }
            foreach (float wait in Throw(Tool.Coconut, sea)) yield return wait;
            _sounds.Splash();
            Splash(sea.X, 12);
            yield return 0.5f;
            _sounds.Wave();
            foreach (float wait in RollsBack(sea, was.Loose)) yield return wait;
        }

        /// <summary>It's not where it was anymore.</summary>
        private void Take(Tool tool) {
            if (tool == Tool.Coconut) _shown = _shown with { Loose = _shown.Loose - 1 };
            else if (tool == Tool.Bottle) _bottleIsOut = true;
            else _drift.Set(0f);
        }
        /// <summary>From the hand to there.</summary>
        private IEnumerable<float> Throw(Tool tool, Vector2 to) {
            _tool = tool;
            _flying.Put(new Vector2(_held.X, _ground - _held.Y), true);
            yield return _flying.Go(1100f, to);
            _flying.Shown = false;
        }
        private IEnumerable<float> RollsBack(Vector2 from, int loose) {
            Vector2 to = OnGround(LooseX(loose - 1));
            _nut.Put(from, true);
            yield return _nut.Go(760f, Arc(from, to, 150f));
            _nut.Shown = false;
            _shown = _shown with { Loose = loose };
            _sounds.Thud(0.4f);
            yield return 0.1f;
        }

        /// <summary>Along the ground. Returns how long it takes.</summary>
        private static float Walk(Actor who, float speed, float x) {
            var path = new List<Vector2>();
            float side = MathF.Sign(x - who.At.X);
            for (float at = who.At.X + side * 24f; (x - at) * side > 0f; at += side * 24f) path.Add(OnGround(at));
            path.Add(OnGround(x));
            return who.Go(speed, path.ToArray());
        }
        private static Vector2[] Arc(Vector2 from, Vector2 to, float height) {
            var path = new Vector2[14];
            for (int i = 0; i < path.Length; i++) {
                float p = (i + 1f) / path.Length;
                path[i] = Vector2.Lerp(from, to, p) + new Vector2(0f, Hop(p) * height);
            }
            return path;
        }
        private void Hop(Actor who) {
            _hopper = who;
            _hopTime = 0f;
        }
        private void Puff(Vector2 at, int count) => _particles.Burst(P(at), count, 170f, 0.5f, 10f, new Color(Palette.Cream, 0.7f), 0f, 10f);

        private readonly Scripts _scripts = new();
        private Actor _hopper;
        private float _hopTime = 1f, _heartTime = 9f;
        private Vector2 _heartAt;
        /// <summary>What <see cref="_flying"/> looks like.</summary>
        private Tool _tool;
        private bool _pouring, _bottleIsOut, _rush;
    }
}
