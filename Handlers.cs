using System.Text.RegularExpressions;
using TerrariaApi.Server;
using TShockAPI.Hooks;

namespace Anare.Terraria.TShock.Ping
{
    public class Handlers
    {
        /// <summary>
        /// Subscribe to events and specify a handler.
        /// </summary>
        /// <param name="registrator">Reference to the plugin itself.</param>
        public static void Initialize(TerrariaPlugin registrator) => PlayerHooks.PlayerChat += OnChat;

        /// <summary>
        /// Unsubscribing from events.
        /// </summary>
        /// <param name="registrator">Reference to the plugin itself.</param>
        public static void Dispose(TerrariaPlugin registrator) => PlayerHooks.PlayerChat -= OnChat;

        /// <summary>
        /// Regex pattern for finding words that start with @.
        /// </summary>
        public static readonly Regex Regex = new Regex(@"(?<!\S)@(\w+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        /// <summary>
        /// Message handler intercepts all messages and searches for mentions using a regex pattern.
        /// </summary>
        /// <param name="args">Event arguments.</param>
        public static void OnChat(PlayerChatEventArgs args)
        {
            /*
             * For each incoming chat message, we run a regex to find all mentions and iterate them backwards so match positions remain valid.
             */
            if (args.Handled) return;

            string text = args.TShockFormattedText;
            if (string.IsNullOrEmpty(text)) return;

            if (args.Player == null) return;

            var matches = Regex.Matches(text);
            if (matches.Count == 0) return;

            string result = text;

            for (int i = matches.Count - 1; i >= 0; i--)
            {
                Match match = matches[i];
                string mentioned = match.Groups[1].Value;

                string? replacement = Resolve(mentioned, args.RawText ?? text);
                if (replacement == null) continue;

                result = string.Concat(
                    result.AsSpan(0, match.Index),
                    replacement,
                    result.AsSpan(match.Index + match.Length));
            }

            if (result != text)
            {
                args.TShockFormattedText = result;
            }
        }

        /// <summary>
        /// Modifies messages by coloring player mentions based on whether the player is offline or not.
        /// </summary>
        /// <param name="mentioned">Player who was pinged.</param>
        /// <param name="msg">Full message.</param>
        /// <returns></returns>
        private static string? Resolve(string mentioned, string msg)
        {
            foreach (var plr in TShockAPI.TShock.Players)
            {
                if (plr != null && plr.Active && !string.IsNullOrEmpty(plr.Name) &&
                    string.Equals(plr.Name, mentioned, StringComparison.OrdinalIgnoreCase))
                {
                    if (States.IsDisabled(plr))
                        return null;

                    Utils.SendFloatingMsg(plr, 0, 255, 0, msg);
                    return $"[c/{Utils.OnlineHighlight}:@{plr.Name}]";
                }
            }

            var account = TShockAPI.TShock.UserAccounts.GetUserAccountByName(mentioned);
            if (account != null)
            {
                return $"[c/{Utils.OfflineHighlight}:@{account.Name}]";
            }

            return null;
        }
    }
}
