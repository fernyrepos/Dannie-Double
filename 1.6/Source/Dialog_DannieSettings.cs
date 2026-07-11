using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace DannieDouble
{
    [HotSwappable]
    public class Dialog_DannieSettings : Window
    {
        public override Vector2 InitialSize => new Vector2(860f, 600f);
        private const float PortraitWidth = 310f;
        private const float Spacing = 24f;
        private const float ResetWidth = 140f;
        private const float ButtonHeight = 32f;
        private Page_SelectStoryteller storytellerPage;
        public Dialog_DannieSettings(Page_SelectStoryteller storytellerPage = null)
        {
            this.storytellerPage = storytellerPage;
            doCloseX = false;
            forcePause = true;
            absorbInputAroundWindow = true;
            closeOnAccept = false;
            layer = WindowLayer.Super;
        }
        public override void DoWindowContents(Rect inRect)
        {
            var settings = DannieDoubleMod.settings;
            Text.Font = GameFont.Medium;
            Text.Anchor = TextAnchor.MiddleCenter;
            Widgets.Label(new Rect(0f, 10f, inRect.width, 42f), "DD_SettingsTitle".Translate());
            Text.Font = GameFont.Small;
            Text.Anchor = TextAnchor.UpperLeft;
            var portraitRect = new Rect(10f, 60f, PortraitWidth, 420f);
            var settingsRect = new Rect(portraitRect.xMax + Spacing, 60f, inRect.width - PortraitWidth - Spacing - 20f, 420f);
            Widgets.DrawTextureFitted(portraitRect, Find.Storyteller.def.portraitLargeTex, 1f);
            var resetRect = new Rect(settingsRect.xMax - ResetWidth, settingsRect.y, ResetWidth, 30f);
            if (Widgets.ButtonText(resetRect, "DD_ResetToDefault".Translate()))
            {
                settings.mojoAmount = 2;
                settings.badEvents = true;
                settings.otherEvents = true;
                settings.duplicateEvent = true;
                settings.engagingNarrative = false;
            }
            var currentY = settingsRect.y + 50f;
            Widgets.Label(new Rect(settingsRect.x, currentY, settingsRect.width, 48f), "DD_HowMuchMojo".Translate());
            currentY += 50f;
            var sliderRect = new Rect(settingsRect.x, currentY, settingsRect.width - 50, 16f);
            settings.mojoAmount = (int)Widgets.HorizontalSlider(sliderRect, settings.mojoAmount, 2, 10, true);
            Text.Font = GameFont.Tiny;
            var textRect = new Rect(settingsRect.x, currentY + 20f, sliderRect.width, 16f);
            Widgets.Label(textRect, ("DD_Mojo" + settings.mojoAmount).Translate());
            Text.Font = GameFont.Small;
            currentY += 45f;
            Widgets.Label(new Rect(settingsRect.x, currentY, settingsRect.width, 24f), "DD_WhichEvents".Translate());
            currentY += 28f;
            var badRect = new Rect(settingsRect.x, currentY, 150f, 30f);
            settings.badEvents = DrawCheckbox(badRect, "DD_BadEvents".Translate(), settings.badEvents);
            var otherRect = new Rect(settingsRect.x + 160f, currentY, 150f, 30f);
            settings.otherEvents = DrawCheckbox(otherRect, "DD_OtherEvents".Translate(), settings.otherEvents);
            currentY += 45f;
            Widgets.Label(new Rect(settingsRect.x, currentY, settingsRect.width, 24f), "DD_SameEventRepeated".Translate());
            currentY += 28f;
            var dupRect = new Rect(settingsRect.x, currentY, 200f, 30f);
            settings.duplicateEvent = DrawCheckbox(dupRect, "DD_DuplicateEvent".Translate(), settings.duplicateEvent);
            currentY += 45f;
            Widgets.Label(new Rect(settingsRect.x, currentY, settingsRect.width, 32f), "DD_EngagingNarrative".Translate());
            currentY += 32f;
            var narrativeRect = new Rect(settingsRect.x, currentY, 250f, 30f);
            settings.engagingNarrative = DrawCheckbox(narrativeRect, "DD_DisableRandom".Translate(), settings.engagingNarrative);
            var bottomY = inRect.height - 45f;
            var backBtnRect = new Rect(10f, bottomY, 110f, ButtonHeight);
            if (Widgets.ButtonText(backBtnRect, "GoBack".Translate()))
            {
                Close();
            }
            var nextBtnRect = new Rect(inRect.width - 120f, bottomY, 110f, ButtonHeight);
            var nextLabel = storytellerPage != null ? "Next".Translate() : "CloseButton".Translate();
            if (Widgets.ButtonText(nextBtnRect, nextLabel))
            {
                if (storytellerPage != null) storytellerPage.DoNext();
                Close();
            }
            var descTextRect = new Rect(nextBtnRect.x - 360f, bottomY - 2f, 340f, 36f);
            Text.Anchor = TextAnchor.MiddleRight;
            Text.Font = GameFont.Tiny;
            GUI.color = Color.gray;
            Widgets.Label(descTextRect, "CanChangeStorytellerSettingsDuringPlay".Translate());
            GUI.color = Color.white;
            Text.Font = GameFont.Small;
            Text.Anchor = TextAnchor.UpperLeft;
        }
        private bool DrawCheckbox(Rect rect, string label, bool value)
        {
            var iconSize = 24f;
            var iconRect = new Rect(rect.x, rect.y + (rect.height - iconSize) / 2f, iconSize, iconSize);
            var textRect = new Rect(rect.x + iconSize + 8f, rect.y, rect.width - iconSize - 8f, rect.height);
            var originalColor = GUI.color;
            GUI.color = value ? Color.green : Color.red;
            GUI.DrawTexture(iconRect, value ? Widgets.CheckboxOnTex : Widgets.CheckboxOffTex);
            GUI.color = originalColor;
            Text.Anchor = TextAnchor.MiddleLeft;
            Widgets.Label(textRect, label);
            Text.Anchor = TextAnchor.UpperLeft;
            if (Widgets.ButtonInvisible(rect))
            {
                SoundDefOf.Checkbox_TurnedOn.PlayOneShotOnCamera();
                return !value;
            }
            return value;
        }
        public override void PostClose()
        {
            base.PostClose();
            Find.Storyteller?.Notify_DefChanged();
        }
    }
}
