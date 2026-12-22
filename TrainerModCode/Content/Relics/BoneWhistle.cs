using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using TrainerMod.Content.Monsters;
using TrainerMod.Content.Powers;
using TrainerMod.Systems;
using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Entities.RestSite;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;
using TrainerMod.Content.Cards;
using TrainerMod.Localization;

namespace TrainerMod.Content.Relics;

[Pool(typeof(TrainerRelicPool))]
public sealed partial class BoneWhistle : CustomRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Starter;
    public override bool SpawnsPets => true;
    public override bool AddsPet => true;
    protected override string IconBaseName => "bone_flute";

    // 位序与下方列表一一对应，存档兼容要求新物种只追加。
    [SavedProperty] public int RecruitedBeasts { get; set; }
    [SavedProperty] public int ActiveBeasts { get; set; }
    private int Roster => RecruitedBeasts | 1;
    private int Team => ActiveBeasts == 0 ? 1 : ActiveBeasts & Roster;
    private static IReadOnlyList<BeastChoice> Choices => [
        ModelDb.Card<WolfChoice>(),
        ModelDb.Card<RatChoice>(),
        ModelDb.Card<TurtleChoice>(),
        ModelDb.Card<RabbitChoice>(),
        ModelDb.Card<HawkChoice>(),
        ModelDb.Card<StitchedChoice>(),
        ModelDb.Card<FoxChoice>(),
        ModelDb.Card<BearChoice>(),
        ModelDb.Card<LionChoice>(),
        ModelDb.Card<ElephantChoice>(),
    ];
    protected override IEnumerable<MegaCrit.Sts2.Core.HoverTips.IHoverTip> ExtraHoverTips =>
        [TrainerHoverTips.Awaken, TrainerHoverTips.Act];

    private BeastChoice Option(BeastChoice model) =>
        (BeastChoice)Owner.RunState.CreateCard(model, Owner);

    public override async Task BeforeCombatStart()
    {
        var ctx = new BlockingPlayerChoiceContext();
        foreach (var choice in Choices.Where(c => (Team & c.Bit) != 0))
            await choice.Summon(ctx, Owner);
    }

    public override async Task BeforeCombatRewardOffered(RewardsSet rewards, CombatRoom room)
    {
        if (rewards.Player != Owner) return;
        int start = RewardStart(room.RoomType);
        // 一档只会招募一次，已拥有该档的任一成员即为领取标志。
        if (start == 0) return;
        var options = Choices.Skip(start).Take(3).Select(Option).ToList();
        if (await CardSelectCmd.FromChooseACardScreen(new BlockingPlayerChoiceContext(), options, Owner)
            is not BeastChoice chosen) return;
        Recruit(start, chosen.Bit);
    }

    internal int RewardStart(RoomType room)
    {
        int start = room switch { RoomType.Monster => 1, RoomType.Elite => 4, RoomType.Boss => 7, _ => 0 };
        return start > 0 && (Roster & (7 << start)) == 0 ? start : 0;
    }

    internal void Recruit(int start, int bit)
    {
        if (start is not (1 or 4 or 7) || (Roster & (7 << start)) != 0 ||
            !System.Numerics.BitOperations.IsPow2(bit) || (bit & (7 << start)) == 0) return;
        int team = Team;
        RecruitedBeasts |= bit;
        if (System.Numerics.BitOperations.PopCount((uint)team) < 3) ActiveBeasts = team | bit;
    }

    internal bool SetTeam(int mask)
    {
        if ((mask & ~Roster) != 0 || System.Numerics.BitOperations.PopCount((uint)mask) is < 1 or > 3) return false;
        ActiveBeasts = mask;
        return true;
    }

    public override bool TryModifyRestSiteOptions(Player player, ICollection<RestSiteOption> options)
    {
        if (player != Owner) return false;
        options.Add(new LegionOption(player, this));
        return true;
    }

    private sealed class LegionOption(Player player, BoneWhistle whistle) : RestSiteOption(player)
    {
        public override string OptionId => "TRAINER_LEGION";
        public override async Task<bool> OnSelect()
        {
            var options = Choices.Where(c => (whistle.Roster & c.Bit) != 0).Select(whistle.Option).ToList();
            var prefs = new CardSelectorPrefs(new LocString("cards", TrainerStrings.Prefix + "TEAM.prompt"), 1, Math.Min(3, options.Count))
            {
                RequireManualConfirmation = true, Cancelable = true,
                ShouldGlowGold = c => c is BeastChoice beast && (whistle.Team & beast.Bit) != 0
            };
            var picked = (await CardSelectCmd.FromSimpleGrid(new BlockingPlayerChoiceContext(), options, Owner, prefs))
                .OfType<BeastChoice>().ToArray();
            if (picked.Length is >= 1 and <= 3)
                whistle.SetTeam(picked.Aggregate(0, (mask, b) => mask | b.Bit));
            // 返回 false 保留休息处行动与本选项，允许重新编队。
            return false;
        }
    }

    [HarmonyPatch(typeof(RestSiteOption), "get_IconPath")]
    internal static class LegionIconPatch
    {
        private static void Postfix(RestSiteOption __instance, ref string __result)
        {
            if (__instance is LegionOption) __result = ImageHelper.GetImagePath("ui/rest_site/option_lift.png");
        }
    }
}
