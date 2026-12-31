using System;

namespace GameProject {
    /// <summary>From the top of the house to the bottom. The cat and the smell of cheese go through them in that order.</summary>
    public enum Room { Attic, Bedroom, Parlor, Kitchen }
    public enum Trick { Cat, Cheese, Ghost, Lightning, Rain, Clock, Door, None }
    public enum Cat { Attic, Bedroom, Parlor, Kitchen, Hiding, Out }
    public enum Ghost { Asleep, Awake, Faded, Friend }
    public enum Kid { Asleep, Awake, Ladder, Climbing, Friend, Hiding, Out }
    public enum Cook { In, KnockedOut, Out }
    public enum Mouse { Hungry, Eaten, Full }

    /// <summary>One thing the player did. The room only matters for the tricks that go into one.</summary>
    public readonly record struct Prank(Trick Trick, Room Room);

    /// <summary>
    /// Everyone in the house and everything that scares them. Every move is an hour, and once it's done whoever
    /// is still there gets to do one thing by themselves.
    /// </summary>
    public readonly record struct House : IPuzzle<House, Prank> {
        public Cat Cat { get; init; }
        public Ghost Ghost { get; init; }
        public Kid Kid { get; init; }
        public Cook Cook { get; init; }
        public Mouse Mouse { get; init; }
        public bool Grandpa { get; init; }
        public bool Cheese { get; init; }
        public bool Door { get; init; }
        public bool Fire { get; init; }
        public bool Lights { get; init; }

        public static House New => new() { Cat = Cat.Kitchen, Grandpa = true, Cheese = true, Fire = true, Lights = true };
        public static Prank[] Moves => _moves;

        public bool Won => Cook == Cook.Out && Kid == Kid.Out && !Grandpa;
        public bool KidIsUp => Kid is Kid.Awake or Kid.Ladder or Kid.Climbing;
        /// <summary>Whether there's too much light in a room for a ghost.</summary>
        public bool Bright(Room room) => Lights || room == Room.Parlor && Fire;

        public bool TryDo(Prank move, out House next) => TryDo(move, out _, out next);

        /// <summary>Does the move. Also gives the house right after it, before anyone reacts by themselves.</summary>
        public bool TryDo(Prank move, out House hit, out House next) {
            hit = this;
            next = this;
            if (Won || !CanUse(move)) return false;

            hit = Apply(move);
            next = hit.Won ? hit : hit.Wait(this);
            return true;
        }

        /// <summary>Whether the thing you'd grab for this trick is there and ready.</summary>
        public bool CanUse(Trick trick) => trick switch {
            Trick.Cat => Cat <= Cat.Kitchen,
            Trick.Cheese => Cheese,
            Trick.Ghost => Ghost == Ghost.Awake,
            Trick.Door => !Door,
            _ => true,
        };
        public bool CanUse(Prank move) => CanUse(move.Trick) && move switch {
            { Trick: Trick.Cat } => (int)Cat != (int)move.Room,
            // That's where it lives.
            { Trick: Trick.Ghost } => move.Room != Room.Attic,
            _ => true,
        };

        public ulong Key() {
            ulong k = 0;
            void Add(int value, int size) => k = k * (ulong)size + (ulong)value;
            Add((int)Cat, 6); Add((int)Ghost, 4); Add((int)Kid, 7); Add((int)Cook, 3); Add((int)Mouse, 3);
            Add(Grandpa ? 1 : 0, 2); Add(Cheese ? 1 : 0, 2); Add(Door ? 1 : 0, 2); Add(Fire ? 1 : 0, 2); Add(Lights ? 1 : 0, 2);
            return k;
        }

        private House Apply(Prank move) => move.Trick switch {
            Trick.Cat => this with { Cat = (Cat)move.Room },
            Trick.Cheese => DropCheese(move.Room),
            Trick.Ghost => Haunt(move.Room),
            Trick.Lightning => Strike(),
            Trick.Rain => this with { Fire = false },
            Trick.Clock => Ring(),
            Trick.Door => this with { Door = true },
            _ => this,
        };

        private House DropCheese(Room room) {
            House h = this with { Cheese = false };
            // The cat hears a mouse from one room away.
            if (Cat <= Cat.Kitchen && Math.Abs((int)Cat - (int)room) <= 1) return h with { Cat = (Cat)room, Mouse = Mouse.Eaten };
            if (room == Room.Kitchen && Cook == Cook.In && Lights) return h with { Cook = Door ? Cook.Out : Cook.KnockedOut };
            return h with { Mouse = Mouse.Full };
        }

        private House Ring() => this with {
            Ghost = Ghost == Ghost.Asleep ? Ghost.Awake : Ghost,
            Kid = Kid == Kid.Asleep ? Lights ? Kid.Awake : Kid.Hiding : Kid,
        };

        private House Strike() {
            if (!Lights) return this;

            House h = this with { Lights = false };
            bool bolts = Cat <= Cat.Kitchen && Door;
            if (Cat <= Cat.Kitchen) h = h with { Cat = Door ? Cat.Out : Cat.Hiding };
            // The kid only goes out in the dark for the cat.
            if (KidIsUp) h = h with { Kid = bolts ? Kid.Out : Kid.Hiding };
            return h;
        }

        private House Haunt(Room room) {
            if (Bright(room)) return this with { Ghost = Ghost.Faded };
            return room switch {
                Room.Bedroom when Kid != Kid.Out => this with { Ghost = Ghost.Friend, Kid = Kid.Friend },
                Room.Parlor when Grandpa => this with { Grandpa = false, Door = true },
                _ => this,
            };
        }

        /// <summary>Only what was already going on before the move goes any further.</summary>
        private House Wait(House before) {
            House h = this;

            if (before.Cat == h.Cat && h.Cat <= Cat.Kitchen) {
                // It follows its nose, then it goes back to the fire.
                if (h.Cheese) h = h with { Cat = (Cat)Math.Min((int)h.Cat + 1, (int)Cat.Kitchen) };
                else if (h.Fire && h.Mouse != Mouse.Eaten) h = h with { Cat = h.Cat + Math.Sign((int)Cat.Parlor - (int)h.Cat) };
            }

            // Something is making noise in the attic.
            if (before.Kid == h.Kid && h.KidIsUp && h.Ghost == Ghost.Awake) {
                h = h.Kid == Kid.Climbing ? h with { Kid = Kid.Friend, Ghost = Ghost.Friend } : h with { Kid = h.Kid + 1 };
            }

            // Grandpa does one thing at a time, and he needs to see what he's doing.
            if (h.Grandpa && h.Lights) {
                if (!h.Fire) h = h with { Fire = !before.Fire };
                else if (before.Door && h.Door) h = h with { Door = false };
            }

            return h;
        }

        private static readonly Prank[] _moves = [
            new(Trick.Cat, Room.Attic), new(Trick.Cat, Room.Bedroom), new(Trick.Cat, Room.Parlor), new(Trick.Cat, Room.Kitchen),
            new(Trick.Cheese, Room.Attic), new(Trick.Cheese, Room.Bedroom), new(Trick.Cheese, Room.Parlor), new(Trick.Cheese, Room.Kitchen),
            new(Trick.Ghost, Room.Bedroom), new(Trick.Ghost, Room.Parlor), new(Trick.Ghost, Room.Kitchen),
            new(Trick.Lightning, Room.Attic), new(Trick.Rain, Room.Attic), new(Trick.Clock, Room.Bedroom), new(Trick.Door, Room.Parlor),
        ];
    }
}
