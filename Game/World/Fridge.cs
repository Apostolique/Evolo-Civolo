using System;

namespace GameProject {
    /// <summary>One thing the player did. Most of the food can go to more than one place.</summary>
    public enum Chore { Dial, Close, Bulb, Drive, BreadToShelf, BreadToFreezer, CheeseToMouse, CheeseToDriver, SauceToTruck, SauceToMouse, SauceToPenguin }

    /// <summary>
    /// A fridge with a truck in it. Nothing moves while the light is on. Everything that changes by itself does it when the
    /// door closes, and the dial picks what that is.
    /// </summary>
    public readonly record struct Fridge : IPuzzle<Fridge, Chore> {
        /// <summary>How many times the door can close before the milk turns. The good ending needs 2.</summary>
        public const int Length = 4;

        /// <summary>How often the door was closed.</summary>
        public int Nights { get; init; }
        public bool IsWarm { get; init; }
        public bool TruckIsFrozen { get; init; }
        /// <summary>It runs on hot sauce, and never freezes again after that.</summary>
        public bool IsSpicy { get; init; }
        public bool HasSauce { get; init; }
        public bool SauceIsFrozen { get; init; }
        /// <summary>The bread goes from the edge of the truck's shelf to the floor.</summary>
        public bool HasRamp { get; init; }
        public bool RampIsHard { get; init; }
        public bool HasCheese { get; init; }
        /// <summary>Until then it eats any bread it can get to.</summary>
        public bool MouseIsFull { get; init; }
        /// <summary>Whether the penguin left the freezer because of the heat.</summary>
        public bool PenguinIsOut { get; init; }
        /// <summary>Set as soon as something happened that there's no way back from.</summary>
        public FridgeEnding? End { get; init; }

        public static Fridge New => new() { TruckIsFrozen = true, HasSauce = true, SauceIsFrozen = true, HasCheese = true };
        public static Chore[] Moves { get; } = Enum.GetValues<Chore>();

        public bool Won => End == FridgeEnding.SpecialDelivery;

        public bool TryDo(Chore move, out Fridge next) {
            next = this;
            if (End != null || !CanUse(move)) return false;

            next = Apply(move);
            return true;
        }

        public bool CanUse(Chore move) => move switch {
            Chore.Drive => IsSpicy,
            Chore.BreadToShelf => !HasRamp,
            Chore.BreadToFreezer => !HasRamp && !PenguinIsOut,
            Chore.CheeseToMouse => HasCheese,
            Chore.CheeseToDriver => HasCheese && !TruckIsFrozen,
            Chore.SauceToTruck or Chore.SauceToMouse or Chore.SauceToPenguin => HasSauce && !SauceIsFrozen,
            _ => true,
        };

        public ulong Key() {
            ulong k = (ulong)(Nights * (FridgeEndings.Count + 1) + (End is FridgeEnding e ? (int)e + 1 : 0));
            foreach (bool b in (ReadOnlySpan<bool>)[IsWarm, TruckIsFrozen, IsSpicy, HasSauce, SauceIsFrozen, HasRamp, RampIsHard, HasCheese, MouseIsFull, PenguinIsOut]) k = k * 2 + (b ? 1u : 0u);
            return k;
        }

        private Fridge Apply(Chore move) => move switch {
            Chore.Dial => this with { IsWarm = !IsWarm },
            Chore.Close => Sleep(),
            Chore.Bulb => this with { End = FridgeEnding.LightsOut },
            Chore.Drive => this with { End = !HasRamp ? FridgeEnding.DropOff : !RampIsHard ? FridgeEnding.TooFresh : FridgeEnding.SpecialDelivery },
            Chore.BreadToShelf => this with { HasRamp = true },
            Chore.BreadToFreezer => this with { End = FridgeEnding.BreadSled },
            Chore.CheeseToMouse => this with { HasCheese = false, MouseIsFull = true },
            Chore.CheeseToDriver => this with { HasCheese = false, End = FridgeEnding.FoodComa },
            Chore.SauceToTruck => this with { HasSauce = false, IsSpicy = true },
            Chore.SauceToMouse => this with { HasSauce = false, End = FridgeEnding.HotStuff },
            _ => this with { HasSauce = false, End = FridgeEnding.Meltdown },
        };

        /// <summary>What they do when nobody's looking.</summary>
        private Fridge Sleep() {
            // The cold and the heat always do their part, whatever else happens.
            Fridge next = this with {
                Nights = Nights + 1,
                TruckIsFrozen = !IsWarm && !IsSpicy,
                SauceIsFrozen = !IsWarm && HasSauce,
                RampIsHard = !IsWarm && HasRamp,
                PenguinIsOut = IsWarm,
            };
            if (HasRamp && !MouseIsFull) return next with { HasRamp = false, RampIsHard = false, End = FridgeEnding.MidnightSnack };
            if (IsWarm && HasRamp) return next with { End = FridgeEnding.ScienceProject };
            if (IsWarm && PenguinIsOut) return next with { End = FridgeEnding.IceCreamTruck };
            return next.Nights == Length ? next with { End = FridgeEnding.PastItsDate } : next;
        }
    }
}
