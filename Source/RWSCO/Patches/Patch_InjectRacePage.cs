using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace RWSCO
{
    [HarmonyPatch(typeof(PageUtility), nameof(PageUtility.StitchTogether))]
    public static class Patch_InjectRacePage
    {
        [HarmonyPostfix]
        public static void Postfix(ref Page __result)
        {
            var racePage = new Page_ChooseRWSCORace();

            Page cur = __result;
            while (cur != null)
            {
                if (cur is Page_SelectScenario)
                {
                    racePage.next = cur.next;
                    cur.next = racePage;
                    return;
                }
                cur = cur.next;
            }

            racePage.next = __result;
            __result = racePage;
        }
    }
}
