using Microsoft.Xna.Framework;
using TShockAPI;

namespace Anare.Terraria.TShock.Ping
{
    public class Commands
    {
        /// <summary>
        /// Initializes commands with a name, a specific permission, and a handler.
        /// </summary>
        public static void Initialize() => TShockAPI.Commands.ChatCommands.Add(new Command(Permissions.UsePerm, Ping, "ping"));

        /// <summary>
        /// Handler for the /ping command.
        /// </summary>
        /// <param name="args">Arguments; words that come after a command.</param>
        private static void Ping(CommandArgs args)
        {
            var plr = args.Player;

            if (args.Parameters.Count == 0)
            {
                ShowHelp(plr);
                return;
            }
            switch (args.Parameters[0].ToLowerInvariant())
            {
                case "allow":
                    States.SetEnabled(plr, true);
                    plr.SendSuccessMessage("You have enabled ping mentions.");
                    break;

                case "deny":
                    States.SetEnabled(plr, false);
                    plr.SendSuccessMessage("You have disabled ping mentions.");
                    break;

                default:
                    ShowHelp(plr);
                    break;
            }
        }

        /// <summary>
        /// Shows /ping help in the chat to a player.
        /// </summary>
        /// <param name="plr">Player to whom the message is shown.</param>
        private static void ShowHelp(TSPlayer plr)
        {
            /*
             * We use the vanilla style for TShock help messages, with the formatting based on gbuff.
             * https://github.com/Pryaxis/TShock/blob/general-devel/TShockAPI/Commands.cs#L6597
             */
            plr.SendMessage($"Ping Syntax and Example. {"Anare Plugin".Color(TShockAPI.Utils.BoldHighlight)}", Color.White);
            plr.SendMessage($"{"ping".Color(TShockAPI.Utils.BoldHighlight)} <{"allow".Color(TShockAPI.Utils.RedHighlight)}|{"deny".Color(TShockAPI.Utils.RedHighlight)}>", Color.White);
            plr.SendMessage($"Example usage: {"ping".Color(TShockAPI.Utils.BoldHighlight)} {"allow".Color(TShockAPI.Utils.RedHighlight)}", Color.White);
        }
    }
}