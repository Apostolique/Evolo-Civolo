using System.Collections.Generic;
using GameProject;
using Xunit;
using static GameProject.Commute;

namespace Tests {
    public class MetroTests : PuzzleTests<Metro, Commute, MetroEnding> {
        protected override Metro Start => Metro.New;
        protected override MetroEnding? End(Metro metro) => metro.End;
        protected override (string, string) Text(MetroEnding ending) => (MetroEndings.Name(ending), MetroEndings.Line(ending));
        private static Commute[] ToMuseum => [Paper, Ticket, Go, Flowers, Go];
        private static Commute[] ToSchool => [.. ToMuseum, Hat, Broom, Milk, Go];
        protected override Commute[] Good => [.. ToSchool, Go, GetOff];
        protected override Dictionary<MetroEnding, Commute[]> Runs => new() {
            [MetroEnding.GreenerPastures] = Good,
            [MetroEnding.CitySlicker] = [GetOff],
            [MetroEnding.AllYouCanEat] = [Paper, Go, GetOff],
            [MetroEnding.Mooseum] = [.. ToMuseum, GetOff],
            [MetroEnding.TeachersPet] = [.. ToSchool, GetOff],
            [MetroEnding.EndOfTheLine] = [.. ToSchool, Go, Go],
            [MetroEnding.DressDown] = [Go],
            [MetroEnding.FareDodger] = [Paper, Go, Flowers, Go, Hat, Broom, Milk, Go],
            [MetroEnding.HolyCow] = [.. ToMuseum, Broom, Milk, Go],
            [MetroEnding.MilkRun] = [.. ToMuseum, Broom, Go],
            [MetroEnding.PileUp] = [Brake],
        };

        // Someone who sees it happen once should be able to count on it.
        [Fact]
        public void SheEatsOnEveryRide() {
            foreach (Metro m in Reachable()) {
                if (m.End != null || m.Stop == Metro.Stops - 1) continue;
                m.TryDo(Go, out Metro next);
                if (m.Meal == null) Assert.Equal(MetroEnding.DressDown, next.End);
                else Assert.Equal(m.Milk + 1, next.Milk);
            }
        }
    }
}
