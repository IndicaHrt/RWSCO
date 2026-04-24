using System.Linq;
using Verse;

namespace RWSCO
{
    public class PlaceWorker_OnXenogasGeyser : PlaceWorker
    {
        public override AcceptanceReport AllowsPlacing(BuildableDef def, IntVec3 center, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
        {
            if (map.thingGrid.ThingsListAt(center).Any(t => t.def.defName == "RWSCO_XenogasGeyser"))
                return AcceptanceReport.WasAccepted;
            return new AcceptanceReport("Must be placed on a xenogas geyser.");
        }
    }
}
