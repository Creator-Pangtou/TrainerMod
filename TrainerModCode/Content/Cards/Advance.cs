using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using TrainerMod.Systems;
using MegaCrit.Sts2.Core.HoverTips;

namespace TrainerMod.Content.Cards;

/// <summary>
/// 推进：2(1) 费技能（罕见，指令）。所有野兽行动一次。**不会执行推进。**
///
/// 防递归：执行器带一个 `depth`，玩家直接打出推进时以 `depth = 1` 广播；
/// 任何在 `depth &gt; 0` 下被执行的"推进"直接空过。
/// </summary>
public sealed class Advance : TrainerCommandCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [TrainerHoverTips.Act];

    public Advance() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.AnyAlly) { }

    protected override string FallbackPortraitPath => ImageHelper.GetImagePath("atlases/card_atlas.sprites/necrobinder/death_march.tres");

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        //拖到自己野兽身上 = 交付；其余情况（含空放指向自己）＝ 立即广播。
        if (BeastCommands.IsOwnedBeast(cardPlay.Target, Owner))
        {
            await BeastCommands.Deliver(choiceContext, Owner, cardPlay.Target!, this);
            return;
        }

        await BeastCommands.ExecuteAll(choiceContext, Owner, depth: 1);
    }

    public override async Task<bool> ExecuteAsBeast(PlayerChoiceContext choiceContext, Creature beast, int depth)
    {
        //"不会执行推进"：在广播里被捡到的推进不再生效。
        if (depth > 0) return true;

        await BeastCommands.ExecuteAll(choiceContext, Owner, depth: 1);
        return true;
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
