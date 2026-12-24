# About Plugin
This plugin implements highlighting for mentions in Terraria chat on TShock servers, as well as support for pop-up messages above players.
The plugin is developed using .NET 9, based on TShock source code, and follows its standard plugin style.
Was developed for the [Anare Terraria server](https://terraria-servers.com/server/5633/).

*Screenshots:*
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

# How to Install
Place the [plugin's .dll](https://github.com/andreyaree/PingMentions/releases) file inside the `ServerPlugins` directory (File TShockAPI.dll is also located there).

# How to Use
Open the chat, start a mention with the @ symbol, and then type out the full nickname. For example:
> @Character

The plugin also provides commands to control the display of mentions:

*Don't forget to grant the ping.use permission.*
| Command | Permission | Description |
|---|---|---|
|/ping allow| ping.use | Allows others to mention you; your nickname will be highlighted in a bright green color when you are online, and in gray when you are offline. Additionally, pop-up messages will appear above you.|
|/ping deny | ping.use | It prevents you from being mentioned, does not highlight you, and no pop-up messages appear above you. |
