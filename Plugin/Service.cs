using Dalamud.Game;
using Dalamud.Game.ClientState;
using Dalamud.Game.ClientState.Objects;
using Dalamud.Game.ClientState.Party;
using Dalamud.Game.Command;
using Dalamud.Game.Gui;
using Dalamud.IoC;
using Dalamud.Plugin;
using Dalamud.Utility;
using System;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace PotDHelper
{
    public class Service
    {
        private static string characterName = "";
        private static string serverName = "";

        public static string CharacterName
        {
            get {
                if (characterName.IsNullOrWhitespace())
                {
                    CharacterName = ClientState.LocalPlayer!.Name.TextValue;
                }
                return characterName;
            }
            set
            {
                var byteArray = SHA256.ComputeHash(Encoding.UTF8.GetBytes(value));
                characterName = Convert.ToHexString(byteArray);
            }
        }
        public static string ServerName
        {
            get {
                if (serverName.IsNullOrWhitespace())
                {
                    ServerName = ClientState.LocalPlayer!.HomeWorld.GameData!.Name;
                }
                return serverName; 
            }
            set
            {
                var byteArray = SHA256.ComputeHash(Encoding.UTF8.GetBytes(value));
                serverName = Convert.ToHexString(byteArray);
            }
        }
        public static string Version = Assembly.GetCallingAssembly().GetName().Version!.ToString();

        [PluginService] public static DalamudPluginInterface PluginInterface { get; private set; } = null!;
        [PluginService] public static ChatGui Chat { get; private set; } = null!;
        [PluginService] public static ClientState ClientState { get; private set; } = null!;
        [PluginService] public static CommandManager Commands { get; private set; } = null!;
        [PluginService] public static GameGui GameGui { get; private set; } = null!;
        [PluginService] public static ObjectTable ObjectTable { get; private set; } = null!;
        [PluginService] public static Framework Framework { get; private set; } = null!;
        [PluginService] public static PartyList PartyList { get; private set; } = null!;
        public static SHA256 SHA256 { get; private set; } = SHA256.Create();
        public static Configuration Configuration { get; set; } = null!;
    }
}
