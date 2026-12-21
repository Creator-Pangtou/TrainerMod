using System.Collections.Generic;
using System.Linq;
using MegaCrit.Sts2.Core.Combat;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Animation;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using TrainerMod.Content.Powers;
using TrainerMod.Systems;

namespace TrainerMod.Content.Monsters;

/// <summary>
/// 狼：20 血，1 个指令栏位，**每回合结束时**执行一次指令。
///
/// 视觉借原版奥斯提（`creature_visuals/osty`）—— 它是唯一"跟随玩家的四足伙伴"，
/// 动画名也齐全（idle_loop / attack / cast / hurt / die / dead_loop）。
/// </summary>
public sealed class WolfModel : BeastModel
{
    public WolfModel() : base(hp: 20, baseSlotCount: 1, anchor: BeastAnchor.Behind) { }

    public override string? CustomVisualPath => SceneHelper.GetScenePath("creature_visuals/osty");

    /// <summary>奥斯提比人矮一头，放大一点更像一条狼。</summary>
    public override float VisualScale => 1.0f;

    public override CreatureAnimator? SetupCustomAnimationStates(MegaSprite controller)
        => SetupAnimationState(controller, "idle_loop", "die", false, "hurt", false, "attack", false, "cast", false);

    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (Creature == null || side != CombatSide.Player) return;
        var owner = Creature.PetOwner;
        if (owner == null || participants == null || !participants.Contains(owner.Creature)) return;

        // 在弃牌前结算。
        await BeastCommands.Act(choiceContext, owner, Creature);
    }

    public override PowerModel CreateCommandPower() => ModelDb.Power<WolfCommandPower>().ToMutable();
}
