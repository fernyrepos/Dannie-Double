using HarmonyLib;
using RimWorld;
using Verse;

namespace DannieDouble
{
    [HarmonyPatch(typeof(Storyteller), "TryFire")]
    public static class Storyteller_TryFire_Patch
    {
        public static bool IsThreatIncident(this IncidentDef def)
        {
            return def.category == IncidentCategoryDefOf.ThreatBig
                || def.category == IncidentCategoryDefOf.ThreatSmall
                || def.category == IncidentCategoryDefOf.DiseaseHuman
                || def.category == DefsOf.DiseaseAnimal
                || def.category == IncidentCategoryDefOf.DeepDrillInfestation
                || def.IsAnomalyIncident
                || def.letterDef == LetterDefOf.ThreatBig
                || def.letterDef == LetterDefOf.NegativeEvent
                || def.letterDef == LetterDefOf.ThreatSmall;
        }
        public static bool Prefix(FiringIncident fi, ref bool __result)
        {
            if (Find.Storyteller?.def != DefsOf.DD_DannieDouble || fi.def.hidden || fi.def.Worker.CanFireNow(fi.parms) is false || fi.def.questScriptDef != null || fi.def.category == IncidentCategoryDefOf.GiveQuest) return true;
            if (State.executingEvents.Contains(fi))
            {
                State.executingEvents.Remove(fi);
                return true;
            }
            var isBad = fi.def.IsThreatIncident();
            if ((isBad && DannieDoubleMod.settings.badEvents) || (!isBad && DannieDoubleMod.settings.otherEvents))
            {
                State.TriggerEvents(fi, DannieDoubleMod.settings.mojoAmount);
                __result = true;
                return false;
            }
            return true;
        }
    }
}
