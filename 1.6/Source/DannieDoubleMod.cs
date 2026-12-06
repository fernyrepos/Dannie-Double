using HarmonyLib;
using UnityEngine;
using Verse;

namespace DannieDouble
{
    public class DannieDoubleMod : Mod
    {
        public static DannieDoubleSettings settings;

        public DannieDoubleMod(ModContentPack pack) : base(pack)
        {
            settings = GetSettings<DannieDoubleSettings>();
            new Harmony("ferny.DannieDouble").PatchAll(System.Reflection.Assembly.GetExecutingAssembly());
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            var list = new Listing_Standard();
            list.Begin(inRect);
            if (list.ButtonText("DD_ResetToDefault".Translate()))
            {
                settings.mojoAmount = 2;
                settings.badEvents = true;
                settings.otherEvents = true;
                settings.duplicateEvent = true;
                settings.engagingNarrative = false;
            }
            list.Gap();
            list.Label("DD_HowMuchMojo".Translate());
            settings.mojoAmount = (int)list.Slider(settings.mojoAmount, 2, 10);
            list.Gap();
            list.CheckboxLabeled("DD_BadEvents".Translate(), ref settings.badEvents);
            list.CheckboxLabeled("DD_OtherEvents".Translate(), ref settings.otherEvents);
            list.Gap();
            list.Label("DD_SameEventRepeated".Translate());
            list.CheckboxLabeled("DD_DuplicateEvent".Translate(), ref settings.duplicateEvent);
            list.Gap();
            list.Label("DD_EngagingNarrative".Translate());
            list.CheckboxLabeled("DD_DisableRandom".Translate(), ref settings.engagingNarrative);
            list.End();
            base.DoSettingsWindowContents(inRect);
        }

        public override string SettingsCategory() => Content.Name;

        public override void WriteSettings()
        {
            base.WriteSettings();
            Find.Storyteller?.Notify_DefChanged();
        }
    }
}