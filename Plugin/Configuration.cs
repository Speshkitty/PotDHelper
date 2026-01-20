using Dalamud.Configuration;
using Dalamud.Logging;
using Dalamud.Plugin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace PotDHelper
{
    [Serializable]
    public class Configuration : IPluginConfiguration
    {
        public int Version { get; set; } = 2;

        [NonSerialized]
        private DalamudPluginInterface? pluginInterface;

        [NonSerialized]
        private Plugin? plugin;

        public void Initialize(DalamudPluginInterface pluginInterface, Plugin plugin)
        {
            this.pluginInterface = pluginInterface;
            this.plugin = plugin;
        }

        public void Save()
        {
            this.pluginInterface!.SavePluginConfig(this);
        }

        private LootLocation? GetLocationAtPoint(List<LootLocation> Data, Vector3 Location)
        {
            return Data.Find(loc => loc.GetVector3().Equals(Location));
        }

        private List<LootLocation>? GetLocationsInMap(Dictionary<ushort, List<LootLocation>> Data, ushort MapID)
        {
            Data.TryGetValue(MapID, out List<LootLocation>? locationList);
            return locationList;
        }
    }
}
