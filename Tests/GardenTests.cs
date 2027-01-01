using System.Collections.Generic;
using GameProject;
using static GameProject.Carry;

namespace Tests {
    public class GardenTests : PuzzleTests<Garden, Carry, GardenEnding> {
        protected override Garden Start => Garden.New;
        protected override GardenEnding? End(Garden garden) => garden.End;
        protected override (string, string) Text(GardenEnding ending) => (GardenEndings.Name(ending), GardenEndings.Line(ending));
        protected override Carry[] Good => [AcornSpring, RainSpring, SunSpring, SunSummer, IceSummer, ManSummer];
        protected override Dictionary<GardenEnding, Carry[]> Runs => new() {
            [GardenEnding.SummerBreak] = Good,
            [GardenEnding.Meltdown] = [ManSummer],
            [GardenEnding.Slush] = [AcornSpring, RainSpring, SunSpring, SunSummer, ManSummer],
            [GardenEnding.OffSeason] = [SunSpring, ManSummer],
            [GardenEnding.NosedOut] = [ManSpring],
            [GardenEnding.FallGuy] = [ManAutumn],
            [GardenEnding.Nuts] = [AcornSpring, IceSummer, RainSpring],
            [GardenEnding.ColdFeet] = [SunSpring, RainSpring, AcornSpring],
            [GardenEnding.SquirreledAway] = [AcornWinter],
            [GardenEnding.RainedOff] = [RainSummer],
            [GardenEnding.SnowedIn] = [RainWinter],
            [GardenEnding.PopCorn] = [SunAutumn],
            [GardenEnding.RudeAwakening] = [SunWinter],
            [GardenEnding.ColdSnap] = [IceSpring],
            [GardenEnding.HappyNewYear] = [RainSpring, SunSpring, SunSummer, SunSpring, SunSummer, SunSpring, SunSummer, SunSpring, SunSummer, IceSummer],
        };
    }
}
