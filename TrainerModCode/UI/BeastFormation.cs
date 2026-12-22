#if TRAINER_115
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.addons.mega_text;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Nodes.Screens.CardSelection;
using TrainerMod.Content.Cards;

namespace TrainerMod.UI;

[HarmonyPatch(typeof(NSimpleCardSelectScreen), "_Ready")]
internal static class BeastFormation
{
    // The native set is a draft. BoneWhistle commits it only after manual confirmation.
    private sealed record Draft(HashSet<CardModel> Selected, Font Font);
    private static readonly ConditionalWeakTable<NCardGrid, Draft> Drafts = new();

    internal static float RowX(float width, int count, int index)
    {
        float gap = Mathf.Min(342, (width - 300) / Mathf.Max(1, count - 1));
        return width/2 + (index - (count-1)*.5f)*gap;
    }

    private static void Postfix(NCardGrid ____grid, CardSelectorPrefs ____prefs,
        HashSet<CardModel> ____selectedCards, NConfirmButton ____confirmButton, MegaRichTextLabel ____infoLabel)
    {
        if (____prefs.ShouldGlowGold is not { } active || !____prefs.RequireManualConfirmation ||
            ____grid.SortedCards.Count == 0 || ____grid.SortedCards.Any(c => c is not BeastChoice)) return;
        foreach (var card in ____grid.SortedCards.Where(active).Take(____prefs.MaxSelect))
        {
            ____selectedCards.Add(card);
            ____grid.HighlightCard(card);
        }
        if (____selectedCards.Count >= ____prefs.MinSelect) ____confirmButton.Enable();
        Drafts.Add(____grid, new Draft(____selectedCards, ____infoLabel.GetThemeFont("normal_font")));
        Layout(____grid);
    }

    internal static bool IsTeam(NCardGrid grid) => Drafts.TryGetValue(grid, out _);

    internal static void Layout(NCardGrid grid)
    {
        if (!Drafts.TryGetValue(grid, out var draft)) return;
        var holders = grid.CurrentlyDisplayedCardHolders.ToArray();
        if (holders.Length == 0) return;
        var fresh = holders.Where(h => !h.HasNode(BeastRecruitment.Stage)).ToArray();
        if (fresh.Length > 0 && !BeastRecruitment.Present(fresh, draft.Font, true)) return;
        if (holders.All(h => Mathf.IsEqualApprox(h.Position.Y, holders[0].Position.Y)))
        {
            float width = ((Control)holders[0].GetParent()).Size.X;
            float y = Mathf.Max(holders[0].Position.Y, grid.Size.Y * .41f);
            for (int i = 0; i < holders.Length; ++i)
                holders[i].Position = new Vector2(RowX(width, holders.Length, i), y);
        }
        foreach (var holder in holders)
            if (holder.CardModel is { } model) Mark(grid, model, draft.Selected.Contains(model));
    }

    internal static void Mark(NCardGrid grid, CardModel card, bool active)
    {
        var mark = grid.GetCardHolder(card)?.GetNodeOrNull<Node2D>(BeastRecruitment.Stage + "/TeamMark");
        if (mark != null) mark.Visible = active;
    }
}

// Column changes replace pooled holders, so rebuild their visuals on reflow too.
[HarmonyPatch(typeof(NCardGrid), "InitGrid", new System.Type[] {})]
internal static class BeastGridReflow
{
    private static void Postfix(NCardGrid __instance) => BeastFormation.Layout(__instance);
}

[HarmonyPatch(typeof(NSimpleCardSelectScreen), "OnCardClicked")]
internal static class BeastTeamToggle
{
    private static void Postfix(NCardGrid ____grid, HashSet<CardModel> ____selectedCards, CardModel card)
    {
        if (card is BeastChoice && BeastFormation.IsTeam(____grid))
            BeastFormation.Mark(____grid, card, ____selectedCards.Contains(card));
    }
}

[HarmonyPatch(typeof(NCardGridSelectionScreen), "ShowCardDetail")]
internal static class SkipTeamCardPreview
{
    private static bool Prefix(NCardGrid ____grid, CardModel card) =>
        card is not BeastChoice || !BeastFormation.IsTeam(____grid);
}
#endif
