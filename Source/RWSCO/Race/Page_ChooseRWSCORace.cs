using RimWorld;
using UnityEngine;
using Verse;

namespace RWSCO
{
    public class Page_ChooseRWSCORace : Page
    {
        public override string PageTitle => "Choose Your Race";

        public override void DoWindowContents(Rect rect)
        {
            DrawPageTitle(rect);
            DrawRaceCards(new Rect(rect.x, rect.y + 60f, rect.width, rect.height - 160f));
            DoBottomButtons(rect, "Next", null, null, true, false);
        }

        private void DrawRaceCards(Rect area)
        {
            float colWidth = (area.width - 16f) / 3f;

            Rect col0 = new Rect(area.x, area.y, colWidth, area.height);
            Rect col1 = new Rect(area.x + colWidth + 8f, area.y, colWidth, area.height);
            Rect col2 = new Rect(area.x + (colWidth + 8f) * 2f, area.y, colWidth, area.height);

            DrawRaceCard(col0, RWSCORace.Ironkin, "Ironkin", new Color(0.6f, 0.3f, 0.1f),
                "An industrial military civilization. Laborers build with industrial precision; the Iron Commander directs mechanized forces.\n\nSlow, durable, overwhelming.\n\nStart: 2 Laborers + 1 Iron Commander");

            DrawRaceCard(col1, RWSCORace.Aethori, "Aethori", new Color(0.2f, 0.3f, 0.8f),
                "An ancient psionic order. Architects research with uncanny speed; the Aethori Overseer commands energy constructs.\n\nFast, fragile, precise.\n\nStart: 2 Architects + 1 Aethori Overseer");

            DrawRaceCard(col2, RWSCORace.Vareth, "Vareth", new Color(0.4f, 0.1f, 0.5f),
                "A bio-organic swarm coordinated by Hive Controllers. Drones and tamed creatures wage war in numbers.\n\nCheap, numerous, relentless.\n\nStart: 3 Drones + 2 tamed Gnashers");
        }

        private void DrawRaceCard(Rect rect, RWSCORace race, string title, Color accentColor, string lore)
        {
            bool isSelected = GameComponent_RWSCOPlayerRace.Instance?.SelectedRace == race;

            GUI.color = isSelected
                ? new Color(0.22f, 0.22f, 0.22f, 0.92f)
                : new Color(0.13f, 0.13f, 0.13f, 0.85f);
            GUI.DrawTexture(rect, BaseContent.WhiteTex);
            GUI.color = Color.white;

            if (isSelected)
                Widgets.DrawBox(rect, 2);

            Rect headerRect = new Rect(rect.x, rect.y, rect.width, 35f);
            GUI.color = accentColor;
            GUI.DrawTexture(headerRect, BaseContent.WhiteTex);
            GUI.color = Color.white;

            Text.Font = GameFont.Medium;
            Rect titleLabelRect = new Rect(headerRect.x + 6f, headerRect.y + 4f, headerRect.width - 12f, headerRect.height);
            Widgets.Label(titleLabelRect, title);
            Text.Font = GameFont.Small;

            float contentY = rect.y + 35f;
            float placeholderHeight = 120f;
            Rect placeholderRect = new Rect(rect.x + 6f, contentY + 6f, rect.width - 12f, placeholderHeight);

            GUI.color = new Color(accentColor.r, accentColor.g, accentColor.b, 0.3f);
            GUI.DrawTexture(placeholderRect, BaseContent.WhiteTex);
            GUI.color = Color.gray;
            Text.Anchor = TextAnchor.MiddleCenter;
            Widgets.Label(placeholderRect, "[Art placeholder]");
            Text.Anchor = TextAnchor.UpperLeft;
            GUI.color = Color.white;

            float btnHeight = 32f;
            float lorePad = 6f;
            float loreY = contentY + placeholderHeight + lorePad * 2f;
            float loreHeight = rect.height - 35f - placeholderHeight - lorePad * 2f - btnHeight - lorePad * 2f;
            Rect loreRect = new Rect(rect.x + 6f, loreY, rect.width - 12f, loreHeight);

            Text.Font = GameFont.Small;
            Widgets.Label(loreRect, lore);

            float btnY = rect.yMax - btnHeight - lorePad;
            Rect btnRect = new Rect(rect.x + 6f, btnY, rect.width - 12f, btnHeight);
            string btnLabel = isSelected ? "✓ Selected" : $"Choose {title}";

            if (Widgets.ButtonText(btnRect, btnLabel))
            {
                if (GameComponent_RWSCOPlayerRace.Instance != null)
                    GameComponent_RWSCOPlayerRace.Instance.SelectedRace = race;
            }
        }

        protected override bool CanDoNext()
        {
            var comp = GameComponent_RWSCOPlayerRace.Instance;
            if (comp == null || !comp.RaceSelected)
            {
                Messages.Message("You must choose a race before continuing.", MessageTypeDefOf.RejectInput, false);
                return false;
            }
            return true;
        }
    }
}
