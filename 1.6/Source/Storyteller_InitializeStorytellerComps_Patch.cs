using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;

namespace DannieDouble
{
    [HarmonyPatch(typeof(Storyteller), "InitializeStorytellerComps")]
    public static class Storyteller_InitializeStorytellerComps_Patch
    {
        public static bool Prefix(Storyteller __instance)
        {
            if (__instance.def != DefsOf.DD_DannieDouble) return true;

            var sourceDef = DannieDoubleMod.settings.engagingNarrative ? StorytellerDefOf.Cassandra : DefsOf.Randy;
            __instance.storytellerComps = new List<StorytellerComp>();
            foreach (var compProp in sourceDef.comps)
            {
                if (compProp.Enabled)
                {
                    var comp = (StorytellerComp)Activator.CreateInstance(compProp.compClass);
                    comp.props = compProp;
                    comp.Initialize();
                    __instance.storytellerComps.Add(comp);
                }
            }
            return false;
        }
    }
}
