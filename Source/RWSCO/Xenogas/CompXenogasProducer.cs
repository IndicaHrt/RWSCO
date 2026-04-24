using RimWorld;
using Verse;

namespace RWSCO
{
    public class CompProperties_XenogasProducer : CompProperties
    {
        public float xenogasPerDay = 50f;

        public CompProperties_XenogasProducer()
        {
            compClass = typeof(CompXenogasProducer);
        }
    }

    public class CompXenogasProducer : ThingComp
    {
        private CompPowerTrader powerComp;

        public CompProperties_XenogasProducer Props => (CompProperties_XenogasProducer)props;

        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            base.PostSpawnSetup(respawningAfterLoad);
            powerComp = parent.GetComp<CompPowerTrader>();
        }

        public bool IsActive => powerComp == null || powerComp.PowerOn;
    }
}
