using System;
using System.Numerics;

namespace FloorVisualizer
{
    [Serializable]
    public class LootLocation : IEquatable<LootLocation>
    {
        [NonSerialized]
        private float x;
        [NonSerialized]
        private float y;
        [NonSerialized]
        private float z;

        public float X { get { return MathF.Round(x, 3); } set { this.x = value; } }
        public float Y { get { return MathF.Round(y, 3); } set { this.y = value; } }
        public float Z { get { return MathF.Round(z, 3); } set { this.z = value; } }

        [NonSerialized]
        private Vector3 Vector3;

        internal bool TrapFoundHere { get { return NumTrapsSeen > 0; } }
        internal bool TreasureFoundHere { get { return NumTreasureSeen > 0; } }

        public int NumTrapsSeen { get; set; } = 0;
        public int NumTreasureSeen { get; set; } = 0;

        public LootLocation(Vector3 position, int NumTrapsSeen, int NumTreasureSeen)
        {
            X = position.X;
            Y = position.Y;
            Z = position.Z;
            Vector3 = new Vector3(X, Y, Z);
            this.NumTreasureSeen = NumTreasureSeen;
            this.NumTrapsSeen = NumTrapsSeen;
        }

        public Vector3 GetVector3()
        {
            if(Vector3 == Vector3.Zero)
            {
                Vector3 = new Vector3(X, Y, Z);
            }
            return Vector3;
        }

        public bool Equals(LootLocation? other)
        {
            return Vector3.Equals(other?.GetVector3());
        }
    }
}
