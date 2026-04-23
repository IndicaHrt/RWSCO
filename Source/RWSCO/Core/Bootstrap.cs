using HarmonyLib;
using Verse;

namespace RWSCO
{
    [StaticConstructorOnStartup]
    public static class Bootstrap
    {
        static Bootstrap()
        {
            var harmony = new Harmony("IndicaHrt.RWSCO");
            harmony.PatchAll();
        }
    }
}
