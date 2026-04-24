using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace RWSCO
{
    public class GameComponent_RWSCOXenogasNet : GameComponent
    {
        private float totalProduction;
        private float totalConsumption;
        private bool networkOnline = true;

        public GameComponent_RWSCOXenogasNet(Game game) : base(game) { }

        public static GameComponent_RWSCOXenogasNet Instance =>
            Current.Game?.GetComponent<GameComponent_RWSCOXenogasNet>();

        public float TotalProduction => totalProduction;
        public float TotalConsumption => totalConsumption;
        public bool NetworkOnline => networkOnline;

        public override void GameComponentTick()
        {
            if (Find.TickManager.TicksGame % 250 != 0) return;

            totalProduction = 0f;
            totalConsumption = 0f;

            foreach (Map map in Find.Maps)
            {
                foreach (Building building in map.listerBuildings.allBuildingsColonist)
                {
                    var producer = building.GetComp<CompXenogasProducer>();
                    if (producer != null && producer.IsActive)
                        totalProduction += producer.Props.xenogasPerDay;

                    var consumer = building.GetComp<CompXenogasConsumer>();
                    if (consumer != null)
                        totalConsumption += consumer.Props.xenogasPerDay;
                }
            }

            networkOnline = totalProduction >= totalConsumption;

            foreach (Map map in Find.Maps)
            {
                foreach (Building building in map.listerBuildings.allBuildingsColonist)
                {
                    var consumer = building.GetComp<CompXenogasConsumer>();
                    if (consumer != null)
                        consumer.SetNetworkAvailable(networkOnline);
                }
            }
        }

        public override void GameComponentOnGUI()
        {
            if (Current.ProgramState != ProgramState.Playing) return;

            GUI.color = networkOnline ? Color.cyan : Color.red;
            Widgets.Label(
                new Rect(UI.screenWidth - 310f, 10f, 300f, 30f),
                $"Xenogas: {totalProduction:F0} / {totalConsumption:F0} per day"
            );
            GUI.color = Color.white;
        }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref totalProduction, "xenogas_totalProduction", 0f);
            Scribe_Values.Look(ref totalConsumption, "xenogas_totalConsumption", 0f);
            Scribe_Values.Look(ref networkOnline, "xenogas_networkOnline", true);
        }
    }
}
