using System;
using Microsoft.Xna.Framework;

namespace GameProject {
    public partial class FridgeSprites {
        /// <summary>The whole fridge from the front, standing on the origin. It's 60 wide and 100 high.</summary>
        /// <param name="open">From 0 to 1.</param>
        public void Small(float open) {
            _p.Box(-20, 3, 8, 8, Palette.Hex(0x3A2038), 2);
            _p.Box(20, 3, 8, 8, Palette.Hex(0x3A2038), 2);
            _p.Box(0, 53, 60, 96, _paint, 9);
            if (open > 0.02f) {
                _p.Box(0, 53, 48, 84, Palette.Hex(0x7CC4D6), 4);
                _p.Box(0, 76, 48, 4, Palette.Hex(0xE3F6F8));
                _p.Box(0, 34, 48, 4, Palette.Hex(0xE3F6F8));
                _p.Box(30 + 13 * open, 53, 26 * open + 4, 100, _paint, 5);
                _p.Box(30 + 13 * open, 53, 18 * open, 86, Palette.Hex(0x5BAFC6), 3);
            } else {
                _p.Box(0, 70, 56, 3, Palette.Hex(0xA93A45));
                _p.Box(-20, 82, 5, 14, Palette.Cream, 2);
                _p.Box(-20, 50, 5, 26, Palette.Cream, 2);
            }
        }

        public void Icon(Chore move) {
            Frame f = _p.F;
            switch (move) {
                case Chore.Dial:
                    _p.F = f.Move(0, 0, 0, 0.56f);
                    Dial(0.5f);
                    break;
                case Chore.Close:
                    _p.F = f.Move(0, -38, 0, 0.74f);
                    Small(0f);
                    break;
                case Chore.Bulb:
                    _p.F = f.Move(0, 36, MathF.PI, 0.84f);
                    _art.Bulb(false, false);
                    break;
                case Chore.Drive:
                    _p.F = f.Move(4, -24, 0, 0.25f);
                    Truck(0f, 0f, Driver.Happy, true);
                    break;
                case Chore.BreadToShelf:
                    _p.F = f.Move(0, 0, 0.67f, 0.2f);
                    Bread(0f, 0f, 0f, 0f);
                    break;
                case Chore.BreadToFreezer:
                    _p.F = f.Move(0, 14, 0, 0.42f);
                    Flake(Palette.Hex(0x2F86D0));
                    _p.F = f.Move(0, -16, 0, 0.18f);
                    Bread(0f, 0f, 0f, 0f);
                    break;
                case Chore.CheeseToMouse:
                case Chore.CheeseToDriver:
                    _p.F = f.Move(-4, 2, 0, 0.52f);
                    Cheese();
                    Who(move == Chore.CheeseToMouse ? 0 : 1);
                    break;
                default:
                    _p.F = f.Move(-12, -32, 0, 0.54f);
                    Sauce();
                    Who(move == Chore.SauceToMouse ? 0 : move == Chore.SauceToTruck ? 1 : 2);
                    break;
            }
            _p.F = f;

            void Who(int who) {
                _p.F = f.Move(who == 0 ? 8 : 20, -32, 0, who == 0 ? 0.42f : 0.58f);
                if (who == 0) Mouse(0f, 0f, 0f, Rodent.Hungry);
                else if (who == 1) {
                    _p.Circle(0, 24, 27, Palette.Cream);
                    Head(0f, Driver.Toy);
                } else {
                    _p.F = f.Move(20, -36, 0, 0.36f);
                    Penguin(0f, 0f, Bird.Cool);
                }
            }
        }

        public void Icon(FridgeEnding ending) {
            Frame f = _p.F;
            switch (ending) {
                case FridgeEnding.SpecialDelivery:
                    _p.F = f.Move(0, -52, 0, 0.9f);
                    _p.Box(0, 10, 130, 24, Palette.Hex(0xE9B872));
                    _p.F = f.Move(4, -28, 0, 0.27f);
                    Truck(0f, 0f, Driver.Happy, true);
                    break;
                case FridgeEnding.DropOff:
                    _p.F = f.Move(-14, 8, 1.15f, 0.24f);
                    Truck(0f, 0f, Driver.Scared, false);
                    break;
                case FridgeEnding.TooFresh:
                    _p.F = f.Move(0, 8, 0, 0.22f);
                    Bread(0f, 1f, 0f, 0f);
                    _p.F = f.Move(2, -16, 0.15f, 0.19f);
                    Truck(0f, 0f, Driver.Dizzy, false);
                    break;
                case FridgeEnding.MidnightSnack:
                    _p.F = f.Move(-6, -34, 0, 0.62f);
                    Mouse(0f, 0f, 1f, Rodent.Full);
                    break;
                case FridgeEnding.IceCreamTruck:
                    _p.F = f.Move(4, 34, MathF.PI, 0.86f);
                    _art.IceCream(0f);
                    break;
                case FridgeEnding.HotStuff:
                    _p.F = f.Move(-20, -12, 0, 0.62f);
                    _art.Flame(0f, 1.1f);
                    _p.F = f.Move(-6, -28, 0, 0.66f);
                    Mouse(0f, 0f, 0f, Rodent.Fire);
                    break;
                case FridgeEnding.Meltdown:
                    _p.F = f.Move(0, -42, 0, 0.56f);
                    Penguin(0f, 1f, Bird.Fire);
                    _p.F = f;
                    _p.Box(0, -40, 110, 26, Palette.Water);
                    break;
                case FridgeEnding.LightsOut:
                    _p.Circle(0, 0, 50, Palette.Hex(0x1E1838));
                    _p.F = f.Move(-16, 14);
                    Eyes(1f, 8f, 6.5f);
                    _p.F = f.Move(18, -2);
                    Eyes(1f, 7f, 5.5f);
                    _p.F = f.Move(-10, -20);
                    Eyes(1f, 6f, 4.5f);
                    break;
                case FridgeEnding.BreadSled:
                    _p.F = f.Move(0, -24, 0.25f, 0.2f);
                    Bread(0f, 0f, 0f, 0f);
                    _p.F = f.Move(-2, -18, 0.25f, 0.42f);
                    Penguin(0f, 1f, Bird.Happy);
                    break;
                case FridgeEnding.ScienceProject:
                    _p.F = f.Move(0, -12, 0, 0.42f);
                    Bread(0f, 0f, 0f, 1f);
                    break;
                case FridgeEnding.FoodComa:
                    _p.F = f.Move(-8, -30, 0, 1.15f);
                    Head(0f, Driver.Asleep);
                    _p.F = f.Move(26, 26, 0, 0.9f);
                    _art.Zed(1f, Palette.Ink);
                    break;
                default:
                    _p.F = f.Move(0, -40, 0, 0.5f);
                    Milk(0f, 0, 1f, 1f);
                    break;
            }
            _p.F = f;
        }

        /// <summary>For the map: a small planet with the fridge on it, and who's in it.</summary>
        public void Planet(float t, float radius) {
            Frame f = _p.F;
            _p.Circle(0, 0, radius, Palette.Hex(0x2F8F9A));
            if (!_p.IsFlat) {
                _p.Circle(0, 0, radius - 24, Palette.Hex(0x236B80));
                _p.Circle(0, 0, 90, Palette.Hex(0x1A4A66));
            }
            _p.F = f.Move(-12, radius - 10, 0, 1.75f);
            Small(1f);
            _p.F = f.Move(-14, radius + 54, 0, 0.27f);
            Truck(t, 0f, Driver.Toy, false);
            _p.F = f.Move(-26, radius + 127, 0, 0.2f);
            Penguin(t, 0.5f + 0.5f * MathF.Sin(t * 5f), Bird.Cool);
            _p.F = f;
        }
    }
}
