using HarmonyLib;
using RimWorld;
using Verse;

namespace DannieDouble
{
    [HarmonyPatch(typeof(Page_SelectStoryteller), "CanDoNext")]
    public static class Page_SelectStoryteller_CanDoNext_Patch
    {
        public static void Postfix(Page_SelectStoryteller __instance, ref bool __result)
        {
            if (__result && __instance.storyteller == DefsOf.DD_DannieDouble)
            {
                Find.WindowStack.Add(new Dialog_DannieSettings(__instance));
                __result = false;
            }
        }
    }
}
