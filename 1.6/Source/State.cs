using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace DannieDouble
{
    public static class State
    {
        public static HashSet<FiringIncident> executingEvents = new HashSet<FiringIncident>();
        public static void Clear()
        {
            executingEvents = new HashSet<FiringIncident>();
        }
        public static void TriggerEvents(FiringIncident original, int mojo)
        {
            executingEvents.Add(original);
            if (!Find.Storyteller.TryFire(original))
            {
                executingEvents.Remove(original);
                return;
            }
            for (int i = 1; i < mojo; i++)
            {
                FiringIncident nextEvent = null;
                if (DannieDoubleMod.settings.duplicateEvent)
                {
                    var parmsCopy = original.parms.ShallowCopy();
                    parmsCopy.forced = true;
                    nextEvent = new FiringIncident(original.def, original.source, parmsCopy);
                }
                else
                {
                    var target = original.parms.target;
                    var p = StorytellerUtility.DefaultParmsNow(original.def.category, target);
                    p.forced = true;
                    if (DefDatabase<IncidentDef>.AllDefsListForReading.Where(d => !d.hidden && d.TargetAllowed(target) && d.category == original.def.category && d.Worker.CanFireNow(p)).TryRandomElementByWeight(d => Mathf.Max(0.01f, d.Worker.BaseChanceThisGame * d.Worker.ChanceFactorNow(target)), out var chosenDef))
                    {
                        var parms = StorytellerUtility.DefaultParmsNow(chosenDef.category, target);
                        parms.forced = true;
                        if (parms.points >= 0f) parms.points *= new FloatRange(0.5f, 1.5f).RandomInRange;
                        nextEvent = new FiringIncident(chosenDef, original.source, parms);
                    }
                }
                if (nextEvent != null)
                {
                    if (nextEvent.def.Worker.TryExecute(nextEvent.parms))
                    {
                        nextEvent.parms.target.StoryState.Notify_IncidentFired(nextEvent);
                        Find.Storyteller.lastIncidentTick = GenTicks.TicksGame;
                    }
                }
            }
        }
    }
}
