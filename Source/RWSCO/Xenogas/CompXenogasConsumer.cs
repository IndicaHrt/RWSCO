using Verse;

namespace RWSCO
{
    public class CompProperties_XenogasConsumer : CompProperties
    {
        public float xenogasPerDay = 15f;

        public CompProperties_XenogasConsumer()
        {
            compClass = typeof(CompXenogasConsumer);
        }
    }

    public class CompXenogasConsumer : ThingComp
    {
        private bool networkAvailable = true;

        public CompProperties_XenogasConsumer Props => (CompProperties_XenogasConsumer)props;

        public bool NetworkAvailable => networkAvailable;

        public void SetNetworkAvailable(bool available)
        {
            networkAvailable = available;
        }

        public override string CompInspectStringExtra()
        {
            if (!networkAvailable)
                return "Xenogas network offline — building inactive.";
            return $"Xenogas draw: {Props.xenogasPerDay:F0}/day";
        }
    }
}
