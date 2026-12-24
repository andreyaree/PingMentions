using Microsoft.Xna.Framework;
using Terraria;
using TShockAPI;

namespace Anare.Terraria.TShock.Ping
{
    public static class Utils
    {
        /// <summary>
        /// Colors for highlighting pings: green for those who are online, and gray for those who are not.
        /// </summary>
        public const string OnlineHighlight = "00FF00";
        public const string OfflineHighlight = "DCDCDC";

        /// <summary>
        /// Sends a pop-up message near a player by creating a terraria 119 packet.
        /// </summary>
        /// <param name="plr">Message recipient.</param>
        /// <param name="r">Red color.</param>
        /// <param name="g">Green color.</param>
        /// <param name="b">Blue color.</param>
        /// <param name="msg">Text that will be shown.</param>
        public static void SendFloatingMsg(TSPlayer plr, byte r, byte g, byte b, string msg) =>
            NetMessage.SendData((int)PacketTypes.CreateCombatTextExtended, plr.Index, -1,
                global::Terraria.Localization.NetworkText.FromLiteral(msg),
                (int)new Color(r, g, b).PackedValue, plr.X + 16, plr.Y + 32);
    }
}
