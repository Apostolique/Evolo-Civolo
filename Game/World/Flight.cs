using System;

namespace GameProject {
    /// <summary>One thing the player did. The salad can go to four different places.</summary>
    public enum Stunt { NoseDown, NoseUp, Shake, Sign, Exit, FeedGiraffe, FeedCaptain, FeedKid, FeedGoose }

    /// <summary>
    /// A plane that nobody is flying. The aisle has four places, from the tail to the cockpit door. Whatever is on wheels
    /// rolls when the plane tips, and can't go through anything else. Tipping also changes how high the plane is.
    /// </summary>
    public readonly record struct Flight : IPuzzle<Flight, Stunt> {
        /// <summary>When it gets to the airport. The good ending takes 7 moves.</summary>
        public const int Length = 13;
        /// <summary>There's no air left up there. 0 is the sea.</summary>
        public const int Top = 4;
        public const int Front = 3, Cockpit = 4, Gone = -1;
        private const int _hatch = 2;

        public int Time { get; init; }
        public int Altitude { get; init; }
        /// <summary>Where the captain is, asleep in a chair with wheels.</summary>
        public int Captain { get; init; }
        /// <summary>Where the coffee is, or <see cref="Gone"/>.</summary>
        public int Cart { get; init; }
        public bool CaptainIsAwake { get; init; }
        /// <summary>Whether the seat belt sign is off. The kid gets up then.</summary>
        public bool Unbuckled { get; init; }
        /// <summary>The kid broke what kept the cart in place, so now it rolls.</summary>
        public bool CartIsLoose { get; init; }
        public bool BinIsOpen { get; init; }
        public bool Salad { get; init; }
        /// <summary>Until then its head is in the middle of the aisle.</summary>
        public bool GiraffeIsFed { get; init; }
        /// <summary>How far the kid got, from the seat to the cockpit.</summary>
        public int Kid { get; init; }
        /// <summary>Set as soon as something happened that there's no way back from.</summary>
        public FlightEnding? End { get; init; }

        public static Flight New => new() { Altitude = 2, Cart = Front };
        public static Stunt[] Moves { get; } = Enum.GetValues<Stunt>();

        public bool Won => End == FlightEnding.SmoothLanding;
        public bool HasCart => Cart != Gone;

        public bool TryDo(Stunt move, out Flight next) => TryDo(move, out _, out next);

        /// <summary>Does the move. Also gives the plane right after it, before the kid does anything.</summary>
        public bool TryDo(Stunt move, out Flight hit, out Flight next) {
            hit = this;
            next = this;
            if (End != null || !CanUse(move)) return false;

            hit = Apply(move);
            next = hit.Wait();
            return true;
        }

        public bool CanUse(Stunt move) => move switch {
            Stunt.Exit => HasCart,
            Stunt.FeedGiraffe or Stunt.FeedCaptain or Stunt.FeedKid or Stunt.FeedGoose => Salad,
            _ => true,
        };

        public ulong Key() {
            ulong k = 0;
            void Add(int value, int size) => k = k * (ulong)size + (ulong)value;
            Add(Time, Length + 1); Add(Altitude, Top + 1); Add(Captain, 5); Add(Cart + 1, 5); Add(Kid, 5); Add(End is FlightEnding e ? (int)e + 1 : 0, FlightEndings.Count + 1);
            Add(CaptainIsAwake ? 1 : 0, 2); Add(Unbuckled ? 1 : 0, 2); Add(CartIsLoose ? 1 : 0, 2); Add(BinIsOpen ? 1 : 0, 2); Add(Salad ? 1 : 0, 2); Add(GiraffeIsFed ? 1 : 0, 2);
            return k;
        }

        private Flight Apply(Stunt move) => move switch {
            Stunt.NoseDown => Dive(),
            Stunt.NoseUp => Climb(),
            Stunt.Shake => !BinIsOpen ? this with { BinIsOpen = true, Salad = true }
                : this with { End = GiraffeIsFed ? FlightEnding.AirSick : FlightEnding.Convertible },
            Stunt.Sign => this with { Unbuckled = !Unbuckled },
            Stunt.Exit => OpenTheDoor(),
            Stunt.FeedGiraffe => this with { Salad = false, GiraffeIsFed = true },
            Stunt.FeedCaptain => this with { Salad = false, End = FlightEnding.SpaDay },
            Stunt.FeedKid => this with { Salad = false, End = FlightEnding.FoodFight },
            _ => this with { Salad = false, End = FlightEnding.FrequentFlyers },
        };

        private Flight Dive() {
            int cart = HasCart ? Front : Gone;
            int last = HasCart ? cart - 1 : Front;
            if (!GiraffeIsFed) last = Math.Min(last, _hatch - 1);

            Flight next = this with { Altitude = Altitude - 1, Cart = cart, Captain = Math.Max(Captain, last) };
            if (next.Altitude == 0) return next with { End = FlightEnding.Submarine };
            // The door only opens for someone who has the key and isn't snoring.
            return next.Captain == Front && CaptainIsAwake ? next with { Captain = Cockpit, End = FlightEnding.SmoothLanding } : next;
        }
        private Flight Climb() {
            int cart = HasCart && CartIsLoose ? 1 : Cart;
            Flight next = this with {
                Altitude = Altitude + 1, Captain = 0, Cart = cart,
                CaptainIsAwake = CaptainIsAwake || cart == 1,
            };
            return next.Altitude == Top ? next with { End = FlightEnding.SeventhHeaven } : next;
        }
        /// <summary>Everything that nothing holds goes out. The captain is only safe far from the door.</summary>
        private Flight OpenTheDoor() {
            Flight next = CartIsLoose ? this with { Cart = Gone } : this;
            if (Unbuckled || Captain >= _hatch) return next with { End = FlightEnding.FreeFall };
            if (!GiraffeIsFed) return next with { End = FlightEnding.FreshAir };
            return next.HasCart || CaptainIsAwake ? next : next with { End = FlightEnding.NoRefills };
        }

        private Flight Wait() {
            if (End != null) return this;

            // Nobody walks past a giraffe.
            int kid = !Unbuckled ? 0 : GiraffeIsFed ? Kid + 1 : 1;
            Flight next = this with { Time = Time + 1, Kid = kid, CartIsLoose = CartIsLoose || kid > 0 && GiraffeIsFed };
            if (kid >= 2 && HasCart && !CaptainIsAwake) return next with { End = FlightEnding.DoubleEspresso };
            if (kid == Cockpit) return next with { End = FlightEnding.UnaccompaniedMinor };
            return next.Time == Length ? next with { End = FlightEnding.RoundTrip } : next;
        }
    }
}
