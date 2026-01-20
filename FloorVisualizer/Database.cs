using Newtonsoft.Json;

namespace FloorVisualizer
{
    static class Database
    {
        static internal Dictionary<ushort, List<LootLocation>> RetrievedData = new();
        static Dictionary<ushort, DateTime> LastRetrieval = new();
        static string BaseURL = @"https://koeub4m101.execute-api.eu-west-2.amazonaws.com/Prod/api/location/";
        static HttpClient client = new();

        public async static Task<List<LootLocation>> GetDataForZone(ushort ZoneId)
        {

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
                return DateTime.Now.AddMinutes(-5) > lastGet;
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

                var result = await client.GetAsync(address);
                string gotData = result.Content.ReadAsStringAsync().Result;

                List<LootLocation>? dataobject = JsonConvert.DeserializeObject<List<LootLocation>>(gotData);
                return dataobject ?? new List<LootLocation>();
            }
            catch
            {
                return new List<LootLocation>();
            }

        }
    }
}
