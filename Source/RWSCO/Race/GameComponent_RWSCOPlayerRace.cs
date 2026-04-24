using RimWorld;
using Verse;

namespace RWSCO
{
    public enum RWSCORace
    {
        None = 0,
        Ironkin,
        Aethori,
        Vareth
    }

    public class GameComponent_RWSCOPlayerRace : GameComponent
    {
        private RWSCORace selectedRace = RWSCORace.None;

        public GameComponent_RWSCOPlayerRace(Game game) : base(game) { }

        public static GameComponent_RWSCOPlayerRace Instance =>
            Current.Game?.GetComponent<GameComponent_RWSCOPlayerRace>();

        public RWSCORace SelectedRace
        {
            get => selectedRace;
            set => selectedRace = value;
        }

        public bool RaceSelected => selectedRace != RWSCORace.None;

        public override void ExposeData()
        {
            Scribe_Values.Look(ref selectedRace, "rwsco_selectedRace", RWSCORace.None);
        }
    }
}
