using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using TrainerMod.Systems;

namespace TrainerMod.Content.Cards;

/// <summary>
/// 护主：1 费技能（指令）。驯兽师获得 4(6) 点格挡。
///
/// `TargetType.AnyAlly` 是为了能拖到野兽身上交付；空放时补丁会把目标设成自己，
/// 走"获得格挡"分支。
/// </summary>
public sealed class GuardMaster : TrainerCommandCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(4m, ValueProp.Move)];

    protected override string FallbackPortraitPath => ImageHelper.GetImagePath("atlases/card_atlas.sprites/necrobinder/defend_necrobinder.tres");

    public GuardMaster() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyAlly) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        Creature? target = cardPlay.Target;

        if (BeastCommands.IsOwnedBeast(target, Owner))
        {
            await BeastCommands.Deliver(choiceContext, Owner, target!, this);
            return;
        }

        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
    }

    /// <summary>野兽执行时：按野兽敏捷结算，最终格挡转给主人。</summary>
    public override async Task<bool> ExecuteAsBeast(PlayerChoiceContext choiceContext, Creature beast, int depth)
    {
        if (!beast.IsAlive) return false;
        await CreatureCmd.GainBlock(beast, DynamicVars.Block, null, fast: true);
        return true;
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(2m);
    }
}
