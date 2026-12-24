using TShockAPI;

namespace Anare.Terraria.TShock.Ping
{
    public class States
    {
        private const string PingState = "Ping.Disabled";

        /// <summary>
        /// Checks whether the display of pings is enabled; if it is, it returns true.
        /// </summary>
        /// <param name="plr">Player whose state we are checking.</param>
        /// <returns></returns>
        public static bool IsDisabled(TSPlayer plr)
        {
            if (plr == null) return true;
            return plr.GetData<bool>(PingState);
        }

        /// <summary>
        /// Sets the state for a player: enables or disables it.
        /// </summary>
        /// <param name="plr">Player whose state we are changing.</param>
        /// <param name="enabled">Whether to turn it on or not.</param>
        public static void SetEnabled(TSPlayer plr, bool enabled) => plr?.SetData(PingState, !enabled);
    }
}
