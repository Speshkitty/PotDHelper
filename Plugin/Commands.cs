using Dalamud.Data;
using Dalamud.Game;
using Dalamud.Game.Command;
using Dalamud.Logging;
using System;
using System.Numerics;
using System.Reflection;

namespace PotDHelper
{
    class Commands
    {
        private Plugin plugin;
        public Commands(Plugin _plugin)
        {
            plugin = _plugin;
            Service.Commands.AddHandler("/ploc", new CommandInfo(PLocCommand)
            {
                HelpMessage = "Prints your current map ID and location",
                ShowInHelp = false
            });
        }

        public void Dispose()
        {
            Service.Commands.RemoveHandler("/ploc");
        }

        private void PLocCommand(string command, string args)
        {
            Service.Chat.Print($"map: {Service.ClientState.TerritoryType}, pos: {Service.ClientState.LocalPlayer?.Position}");
        }
    }
}
