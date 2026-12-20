using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using TrainerMod.Content.Powers;
using TrainerMod.Keywords;
using TrainerMod.Systems;

namespace TrainerMod.Content.Cards;

/// <summary>
/// 亢奋：1(0) 费能力（罕见）。选择一只野兽，它每次执行指令时多执行一次。
///
/// 不是指令牌，但**要能拖到野兽身上** —— 靠 <see cref="TrainerCard.CanTargetOwnBeast"/> 开绿灯。
/// 效果是给那只野兽挂 <see cref="FervorPower"/>（层数 = 额外次数）。
/// </summary>
public sealed class Fervor : TrainerCard
{
    public override bool CanTargetOwnBeast => true;

    /// <summary>卡面提到「指令」，要能给玩家查词条说明。</summary>
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(TrainerKeywords.Command)];

    public Fervor() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.AnyAlly) { }

    protected override string FallbackPortraitPath => ImageHelper.GetImagePath("atlases/card_atlas.sprites/necrobinder/rabid.tres");

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        Creature? target = cardPlay.Target;
        if (!BeastCommands.IsOwnedBeast(target, Owner)) return;

        await PowerCmd.Apply<FervorPower>(choiceContext, target!, 1m, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
