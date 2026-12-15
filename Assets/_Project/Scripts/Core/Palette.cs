using UnityEngine;

namespace SpaceShooter3D.Core
{
    /// <summary>
    /// Single source of truth for the SpaceShooter3D art bible palette.
    /// </summary>
    public static class Palette
    {
        public static readonly Color VoidBg = Hex("#070B18");
        public static readonly Color SpaceAmbientSky = Hex("#142244");
        public static readonly Color SpaceAmbientEquator = Hex("#0D152B");
        public static readonly Color SpaceAmbientGround = Hex("#090914");

        public static readonly Color HullPrimary = Hex("#C8D6E5");
        public static readonly Color HullSecondary = Hex("#2B3B5E");
        public static readonly Color PlayerLaser = Hex("#2EF2FF");

        public static readonly Color EnemyPrimary = Hex("#E83E5A");
        public static readonly Color EnemySecondary = Hex("#5E2238");
        public static readonly Color BossAccent = Hex("#9B51E0");
        public static readonly Color DangerBullet = Hex("#FF3B6B");

        public static readonly Color XpGem = Hex("#2EE68A");
        public static readonly Color GoldAccent = Hex("#FFD147");
        public static readonly Color PurpleGem = Hex("#B86BFF");
        public static readonly Color OrangeAccent = Hex("#FF9F43");
        public static readonly Color UiPanel = Hex("#10172B");
        public static readonly Color UiText = Hex("#F2F6FF");

        private static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out Color c);
            return c;
        }
    }
}
