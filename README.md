![Static Badge](https://img.shields.io/badge/TShock-6.2.1-blue) ![Static Badge](https://img.shields.io/badge/License-GNU_GPL_v3-blue)
## <img width="28" height="30" alt="image" src="https://github.com/user-attachments/assets/019544a3-0778-453d-907c-521048cce89c"/> About Plugin
This plugin implements highlighting for mentions in Terraria chat on TShock servers, as well as support for pop-up messages above players.
The plugin is developed using __.NET 9__, based on TShock source code, and follows its standard plugin style.
Was developed for the [Anare Terraria server](https://terraria-servers.com/server/5633/).

*Features:*
<table width="100%">
  <tr>
    <td align="center" valign="middle" width="40%">
      <img width="360" src="https://github.com/user-attachments/assets/068a1eb9-55af-4727-8791-8c5ab2bbe811" alt="Ping in chat" />
    </td>
    <td align="center" valign="middle" width="60%">
      <img width="480" src="https://github.com/user-attachments/assets/9a478b60-a1da-402a-98c6-b192b66025cf" alt="Ping settings" />
      <br/><br/>
      <img width="480" src="https://github.com/user-attachments/assets/775d73f6-b28a-41a1-a084-bf065275166a" alt="Ping popup" />
    </td>
  </tr>
</table>

## <img width="32" height="28" alt="image" src="https://github.com/user-attachments/assets/ea551194-73c8-4ec1-ae6f-243e2eca75c9"/> Architecture
The plugin is divided into separate elements:
| Element | Description |
| --- | --- |
| `PingPlugin.cs` | Plugin entry point — inherits `TerrariaPlugin`, wires up `Handlers` and `Commands`, and cleans them up on dispose. |
| `Handlers.cs` | Hooks `PlayerHooks.PlayerChat`, scans each chat message for `@mentions` with a regex, and applies highlighting and popups. |
| `Commands.cs` | Registers the `/ping` command and handles its `allow` / `deny` subcommands, plus the help output. |
| `States.cs` | Stores the per-player "pings disabled" flag, with `IsDisabled` / `SetEnabled` helpers. |
| `Permissions.cs` | Defines the `ping.use` permission constant used to gate `/ping`. |
| `Utils.cs` | Shared helpers — the online/offline color constants and `SendFloatingMsg`, which sends the floating-text packet above a player. ||

Execution flow for the `/ping` command:
<img width="2518" height="630" alt="image" src="https://github.com/user-attachments/assets/4decc7a1-2dee-4382-88ad-49a010e2191c" />


## <img width="22" height="28" alt="image" src="https://github.com/user-attachments/assets/d4d6a276-6050-48b2-a872-3a8d005cc198" /> How to Install
Place the [plugin's .dll](https://github.com/andreyaree/PingMentions/releases) file inside the `ServerPlugins` directory (File `TShockAPI.dll` is also located there).

## <img width="32" height="26" alt="image" src="https://github.com/user-attachments/assets/1f095bbb-bd1f-431c-8bd9-1458ff58222b"/> How to Use
Open the chat, start a mention with the `@` symbol, and then type out the full nickname. For example:
> @Character

The plugin also provides commands to control the display of mentions:

*Don't forget to grant the `ping.use` permission.*
| Command | Permission | Description |
|---|---|---|
|/ping allow| ping.use | Allows others to mention you; your nickname will be highlighted in a bright green color when you are online, and in gray when you are offline. Additionally, pop-up messages will appear above you.|
|/ping deny | ping.use | It prevents you from being mentioned, does not highlight you, and no pop-up messages appear above you. |
