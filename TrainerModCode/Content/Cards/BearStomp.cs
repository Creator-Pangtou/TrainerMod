using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using TrainerMod.Content.Monsters;
using TrainerMod.Systems;

namespace TrainerMod.Content.Cards;

/// <summary>
/// 巨熊重踏：3 费技能（罕见）。唤醒一只熊。消耗。
/// 升级后获得「保留」（设计稿：括号里的（保留））。
/// </summary>
public sealed class BearStomp : TrainerCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    /// <summary>卡面提到「唤醒」与「熊」，两者都要 hover（熊的说明取自它身上的状态 power）。</summary>
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [TrainerHoverTips.Awaken, TrainerHoverTips.Bear, TrainerHoverTips.Act];

    public BearStomp() : base(3, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    protected override string FallbackPortraitPath => ImageHelper.GetImagePath("atlases/card_atlas.sprites/event/maul.tres");

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await BeastCommands.Awaken<BearModel>(choiceContext, Owner);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}
