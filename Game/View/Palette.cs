using Microsoft.Xna.Framework;

namespace GameProject {
    /// <summary>The colors of the sky and the planet at one point in its story.</summary>
    public readonly struct Era {
        public Era(uint sky0, uint sky1, uint sky2, uint sky3, uint sky4, uint crust, uint mantle, uint deep) {
            Sky0 = Palette.Hex(sky0);
            Sky1 = Palette.Hex(sky1);
            Sky2 = Palette.Hex(sky2);
            Sky3 = Palette.Hex(sky3);
            Sky4 = Palette.Hex(sky4);
            Crust = Palette.Hex(crust);
            Mantle = Palette.Hex(mantle);
            Deep = Palette.Hex(deep);
        }
        private Era(Color[] c) {
            (Sky0, Sky1, Sky2, Sky3, Sky4, Crust, Mantle, Deep) = (c[0], c[1], c[2], c[3], c[4], c[5], c[6], c[7]);
        }

        // The sky goes out from the planet, so 0 is the one that touches it.
        public readonly Color Sky0, Sky1, Sky2, Sky3, Sky4, Crust, Mantle, Deep;

        public static Era Lerp(in Era a, in Era b, float t) => new([
            Color.Lerp(a.Sky0, b.Sky0, t), Color.Lerp(a.Sky1, b.Sky1, t), Color.Lerp(a.Sky2, b.Sky2, t),
            Color.Lerp(a.Sky3, b.Sky3, t), Color.Lerp(a.Sky4, b.Sky4, t),
            Color.Lerp(a.Crust, b.Crust, t), Color.Lerp(a.Mantle, b.Mantle, t), Color.Lerp(a.Deep, b.Deep, t),
        ]);
    }

    public static class Palette {
        public static readonly Color Ink = Hex(0x2A1B3D);
        public static readonly Color Cream = Hex(0xFFF3DC);
        public static readonly Color Lava = Hex(0xFF6B35);
        public static readonly Color LavaHot = Hex(0xFFD23F);
        public static readonly Color Water = Hex(0x2EA8D9);
        public static readonly Color WaterLight = Hex(0x8FE3F5);
        public static readonly Color Ice = Hex(0xCDEFFA);
        public static readonly Color Leaf = Hex(0x3FB56B);
        public static readonly Color LeafDark = Hex(0x23805A);
        public static readonly Color Soil = Hex(0x5A3448);
        public static readonly Color Sand = Hex(0xE9B872);
        public static readonly Color Bone = Hex(0xF5E6CC);
        public static readonly Color Stone = Hex(0x9A8FA8);
        public static readonly Color StoneDark = Hex(0x6F6480);
        public static readonly Color Wood = Hex(0x8A4B38);
        public static readonly Color Red = Hex(0xE8413C);
        public static readonly Color Skin = Hex(0xF0B98A);

        public static readonly Era Rock = new(0x7B5A8C, 0x64477A, 0x4C3466, 0x352350, 0x21163A, 0x8E6F96, 0x6D4F7C, 0x4E3564);
        public static readonly Era Molten = new(0xFF9152, 0xF0663F, 0xC23F48, 0x7E2A4C, 0x3D1840, 0x7A4560, 0xA8443F, 0x7C2F48);
        public static readonly Era Sea = new(0x74D3C9, 0x46AFBB, 0x2C83A3, 0x215A84, 0x17355F, 0x8A6E9C, 0x674E82, 0x4A3568);
        public static readonly Era Green = new(0xFFD488, 0xFFB585, 0xF59482, 0xD87389, 0x9A4F85, 0x9C6B7E, 0x7C4F72, 0x573760);
        public static readonly Era People = new(0xFFC46B, 0xF98E5B, 0xDB5B61, 0x93406F, 0x47285E, 0x8F5A70, 0x70426A, 0x4E2E58);
        public static readonly Era City = new(0x5D6BE8, 0x4650C4, 0x35399C, 0x272A72, 0x171848, 0x5F5794, 0x463F7C, 0x322C62);
        public static readonly Era Asleep = new(0x8C93A6, 0x747B91, 0x5D6379, 0x474C61, 0x32364A, 0x7E7A8C, 0x625E72, 0x4A465A);

        public static Color Hex(uint c) => new((int)(c >> 16 & 0xFF), (int)(c >> 8 & 0xFF), (int)(c & 0xFF));

        public static Era EraOf(World w) {
            if (w.Town == Town.Bright) return City;
            if (w.Folk == Folk.Human) return People;
            if (w.Heat >= 2) return Molten;
            if (w.Ground is Ground.Grass or Ground.Forest or Ground.Fire or Ground.Swamp) return Green;
            if (w.Lake > 0) return Sea;
            return Rock;
        }

        public static Color SiteColor(Site site) => site switch {
            Site.Volcano => Hex(0xD9574A),
            Site.Plain => Hex(0x4FAE6A),
            Site.Lake => Hex(0x3B9FD0),
            _ => Hex(0x93849F),
        };
    }
}
