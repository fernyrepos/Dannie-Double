using Verse;

namespace DannieDouble
{
    public class DannieDoubleSettings : ModSettings
    {
        public int mojoAmount = 2;
        public bool badEvents = true;
        public bool otherEvents = true;
        public bool duplicateEvent = true;
        public bool engagingNarrative = false;
        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref mojoAmount, "mojoAmount", 2);
            Scribe_Values.Look(ref badEvents, "badEvents", true);
            Scribe_Values.Look(ref otherEvents, "otherEvents", true);
            Scribe_Values.Look(ref duplicateEvent, "duplicateEvent", true);
            Scribe_Values.Look(ref engagingNarrative, "engagingNarrative", false);
        }
    }
}
