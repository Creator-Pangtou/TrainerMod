using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using TrainerMod.Content.Monsters;
using TrainerMod.Keywords;
using TrainerMod.Systems;

namespace TrainerMod.Content.Cards;

/// <summary>
/// 飞鹰盘旋：1 费技能（罕见）。唤醒 1 只鹰；将一张随机（**已升级的**）指令牌加入手牌。
///
/// 随机源：自己卡池里的原生指令牌，走 `RunState.Rng.CombatCardGeneration`
/// （联机两端消费同一条随机流）。仅升级版会升级生成的指令牌。
/// </summary>
public sealed class HawkCircle : TrainerCard
{
    /// <summary>卡面提到「唤醒」「鹰」「指令」，三者都要 hover（指令虽然没挂在这张牌上，但玩家需要能查）。</summary>
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        TrainerHoverTips.Awaken,
        TrainerHoverTips.Hawk,
        TrainerHoverTips.Act,
        HoverTipFactory.FromKeyword(TrainerKeywords.Command),
    ];

    public HawkCircle() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    protected override string FallbackPortraitPath => ImageHelper.GetImagePath("atlases/card_atlas.sprites/event/byrd_swoop.tres");

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await BeastCommands.Awaken<HawkModel>(choiceContext, Owner);

        var pool = ModelDb.CardPool<TrainerCardPool>().AllCards
            .Where(TrainerKeywords.IsCommand)
            .ToList();

        if (pool.Count == 0) return;

        var model = Owner.RunState.Rng.CombatCardGeneration.NextItem(pool);
        if (model == null) return;

        var card = Owner.Creature.CombatState?.CreateCard(model, Owner);
        if (card == null) return;

        if (IsUpgraded) CardCmd.Upgrade(card);
        await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, Owner);
    }
}
