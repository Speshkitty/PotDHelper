using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PotDHelper
{
    internal static class Findables
    {
        internal const uint SILVER_CHEST = 2007357;
        internal const uint GOLD_BEAM = 2007542;
        internal const uint HOARD_CHEST = 2007543;

        internal const uint TRAP_EXPLOSIVE = 2007182;
        internal const uint TRAP_LURING = 2007183;
        internal const uint TRAP_ENERVATION = 2007184;
        internal const uint TRAP_IMPEDING = 2007185;
        internal const uint TRAP_FROG = 2007186;
        internal const uint TRAP_OTTER = 2007186;
        internal const uint TRAP_OWLET = 2007186;

        internal static bool IsHoardTreasure(uint objectId)
        {
            return objectId.Equals(GOLD_BEAM) || objectId.Equals(HOARD_CHEST);
        }

        internal static bool IsTrap(uint objectId)
        {
            return objectId.Equals(TRAP_EXPLOSIVE) ||
                objectId.Equals(TRAP_LURING) ||
                objectId.Equals(TRAP_ENERVATION) ||
                objectId.Equals(TRAP_IMPEDING) ||
                objectId.Equals(TRAP_FROG) ||
                objectId.Equals(TRAP_OTTER) ||
                objectId.Equals(TRAP_OWLET);
        }

        internal static bool IsFindable(uint objectId)
        {
            return objectId.Equals(SILVER_CHEST) ||
                IsHoardTreasure(objectId) ||
                IsTrap(objectId);
        }
    }

   
}
