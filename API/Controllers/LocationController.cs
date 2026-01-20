using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace API.Controllers
{
    [Route("api/[controller]")]
    public class LocationController : ControllerBase
    {
        // GET api/values/5
        [HttpGet("{mapId}")]
        public string Get(int mapId)
        {

            return JsonConvert.SerializeObject(Database.GetLocationsForArea(mapId));
        }

        // POST api/values
        [HttpPost]
        public string Post()
        {
            IFormCollection nvc = Request.Form;
            if (nvc.Count == 0)
            {
                Response.StatusCode = 415;
                return "Invalid form data!";
            }

            int Area;
            float X;
            float Y;
            float Z;
            bool HasTreasure;
            bool HasTrap;
            string CharacterName;
            string Server;
            string Version;
            try
            {
                Area = int.Parse(nvc["area"]);
                X = float.Parse(nvc["x"]);
                Y = float.Parse(nvc["y"]);
                Z = float.Parse(nvc["z"]);
                HasTreasure = bool.Parse(nvc["HasTreasure"]);
                HasTrap = bool.Parse(nvc["HasTrap"]);
                CharacterName = nvc["CharacterName"];
                Server = nvc["Server"];
                Version = nvc["Version"];
            }
            catch
            {
                Response.StatusCode = 415;
                return "Invalid form data!";
            }


            float usableX = X;
            float usableY = Y;
            float usableZ = Z;

            /*if(usableX > 1000 || usableZ > 1000 || usableX < -1000 || usableZ < -1000)
            {
                usableX /= 1000;
                usableY /= 1000;
                usableZ /= 1000;
            }*/

            Location newData = new Location() { X = usableX, Y = usableY, Z = usableZ, NumTreasureSeen = HasTreasure ? 1 : 0, NumTrapsSeen = HasTrap ? 1 : 0, MapID = Area };

            if (newData == null || newData.AsVector3.Equals(Vector3.Zero))
            {
                Response.StatusCode = 415;
                return $"Invalid data {newData}!";
            }

            if (string.IsNullOrWhiteSpace(CharacterName) || string.IsNullOrWhiteSpace(Server))
            {
                Response.StatusCode = 415;
                return $"No character or servername!!";
            }

            Database.UpsertLocation(ref newData);
            /*
            if (newData.ID != 0)
            {
                if(newData.TrapFoundHere || newData.TreasureFoundHere)
                {
                    Database.UpdateLocation(newData.ID, newData.TrapFoundHere, newData.TreasureFoundHere);
                }
            }
            else
            {
                //check DB for existing location here
                Database.AddNewLocation(ref newData);
            }*/
            Database.AddAudit(newData, CharacterName, Server, Version);
            return newData.ID.ToString();
        }
    }
}
