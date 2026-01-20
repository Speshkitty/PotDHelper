using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Dalamud.Logging;
using Newtonsoft.Json;

namespace PotDHelper
{
    static class Database
    {
        static internal Dictionary<ushort, List<LootLocation>> RetrievedData = new ();
        static Dictionary<ushort, DateTime> LastRetrieval = new();
        static string BaseURL = @"https://koeub4m101.execute-api.eu-west-2.amazonaws.com/Prod/api/location/";
        static HttpClient client = new();

        static Database()
        {
            
            /*List<LootLocation>? data = LoadDataForZone(Service.ClientState.TerritoryType);
            if (data != null) {
                RetrievedData[Service.ClientState.TerritoryType] = data;
            }*/
        }

        public static async void AddLocationToZone(ushort ZoneId, LootLocation Location)
        {
            var values = new Dictionary<string, string>
            {
                { "area", ZoneId.ToString() },
                { "X", Location.X.ToString() },
                { "Y", Location.Y.ToString() },
                { "Z", Location.Z.ToString() },
                { "HasTreasure", Location.TreasureFoundHere.ToString() },
                { "HasTrap", Location.TrapFoundHere.ToString() },
                { "CharacterName", $"{Service.CharacterName}" },
                { "Server", $"{Service.ServerName}" },
                { "Version", $"{Service.Version}" }
            };

            var content = new FormUrlEncodedContent(values!);
            try
            {
                PluginLog.Debug(
                    $"Attempting to send found" +
                    $"{(Location.TreasureFoundHere ? " treasure" : "")}{(Location.TreasureFoundHere && Location.TrapFoundHere ? "," : "")}{(Location.TrapFoundHere ? " trap" : "")}" +
                    $" at {ZoneId}:{Location.GetVector3()}"
                    );
                var resp = await client.PostAsync(BaseURL, content);
                string dataasd = await resp.Content.ReadAsStringAsync();
                PluginLog.Debug($"{resp.StatusCode} {dataasd}");
            }
            catch
            {
                PluginLog.Error($"Error sending Location at {ZoneId}:{Location.GetVector3()} to database!");
                return;
            }

            if (RetrievedData.TryGetValue(ZoneId, out List<LootLocation>? data))
            {
                int index = 0;
                if ((index = data.FindIndex(loc => loc.GetVector3().Equals(Location.GetVector3()))) != -1)
                {
                    data[index].NumTrapsSeen += Location.TrapFoundHere ? 1 : 0;
                    data[index].NumTreasureSeen += Location.TreasureFoundHere ? 1 : 0;
                }
                else
                {
                    data.Add(Location);
                }
            }
            else
            {
                RetrievedData[ZoneId] = new List<LootLocation>() { Location };
            }
        }

        public async static Task<List<LootLocation>> GetDataForZone(ushort ZoneId)
        {
            if(!Plugin.IsValidArea(ZoneId)) { return new List<LootLocation>(); }

            if (DataNeedsRefresh(ZoneId))
            {
                RetrievedData[ZoneId] = await GetDataForZoneFromDatabase(ZoneId);
                LastRetrieval[ZoneId] = DateTime.Now;
            }

            RetrievedData.TryGetValue(ZoneId, out List<LootLocation>? locationList);
            return locationList ?? new List<LootLocation>();
        }

        private static bool DataNeedsRefresh(ushort ZoneId)
        {
            if (LastRetrieval.TryGetValue(ZoneId, out DateTime lastGet))
            {
                return (DateTime.Now.AddMinutes(-5) > lastGet);
            }
            else
            {
                return true;
            }
        }

        public async static Task<List<LootLocation>> GetDataForZoneFromDatabase(ushort ZoneId)
        {
            try
            {
                string address = $"{BaseURL}{ZoneId}";
                PluginLog.Debug($"Sending lookup for zone {ZoneId}");

                var result = await client.GetAsync(address);
                string gotData = result.Content.ReadAsStringAsync().Result;

                List<LootLocation>? dataobject = JsonConvert.DeserializeObject<List<LootLocation>>(gotData);
                return dataobject ?? new List<LootLocation>();
            }
            catch
            {
                PluginLog.Error($"Error getting information for area {ZoneId}!");
                return new List<LootLocation>();
            }
            
        }

    }
}
