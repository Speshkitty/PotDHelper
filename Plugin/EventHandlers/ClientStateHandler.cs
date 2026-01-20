using System;
using System.Threading;
using System.Threading.Tasks;

namespace PotDHelper.EventHandlers
{
    internal class ClientStateHandler
    {
        internal static void TerritoryChanged(object? sender, ushort e)
        {

            if (Service.ClientState.LocalContentId != 0 && Service.ClientState.LocalPlayer != null)
            {
                Service.CharacterName = $"{Service.ClientState.LocalPlayer.Name}";
                Service.ServerName = $"{Service.ClientState.LocalPlayer.HomeWorld.GameData?.Name}";
            }

            if (!Plugin.IsValidArea(e)) { return; }

            Task.Factory.StartNew(async () =>
            {
                await Database.GetDataForZone(e);
            });
        }
    }
}
