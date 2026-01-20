using Newtonsoft.Json;
using System;
using System.Numerics;

namespace API
{
    public class Location
    {
        private float x;
        private float y;
        private float z;

        public float X { get { return MathF.Round(x, 3); } set { this.x = value; } }
        public float Y { get { return MathF.Round(y, 3); } set { this.y = value; } }
        public float Z { get { return MathF.Round(z, 3); } set { this.z = value; } }

        public int ID { get; set; }
        public int MapID { get; set; }

        public int NumTrapsSeen { get; set; } = 0;
        public int NumTreasureSeen { get; set; } = 0;

        [JsonIgnore] public bool TrapFoundHere { get => NumTrapsSeen > 0; }
        [JsonIgnore] public bool TreasureFoundHere { get => NumTreasureSeen > 0; }
        [JsonIgnore] public int NumTimesSeen { get => NumTrapsSeen + NumTreasureSeen; }
        [JsonIgnore] public Vector3 AsVector3 { get => new Vector3(X, Y, Z); }
    }
}
