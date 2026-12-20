using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Animation;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using TrainerMod.Content.Powers;
using TrainerMod.Systems;

namespace TrainerMod.Content.Monsters;

/// <summary>
/// 熊：30 血，**两个指令栏位**，回合结束时**两格各执行一次**。
///
/// BearCommandPower 按奥斯提的规则承受主人未格挡的攻击伤害，溢出伤害由引擎结算。
/// </summary>
public sealed class BearModel : BeastModel
{
    public BearModel() : base(hp: 30, baseSlotCount: 2, anchor: BeastAnchor.Front) { }

    /// <summary>借原版 `ceremonial_beast`（大型四足兽，体量与熊最接近）。</summary>
    public override string? CustomVisualPath => SceneHelper.GetScenePath("creature_visuals/ceremonial_beast");

    public override float VisualScale => 0.55f;

    /// <summary>借来的 `ceremonial_beast` 是敌人模型，脸朝左；镜像成朝右。</summary>
    public override bool FlipHorizontally => true;

    /// <summary>借来的脊柱动画名不确定，先全部指到 idle，换真美术时再补 attack/cast 名。</summary>
    public override CreatureAnimator? SetupCustomAnimationStates(MegaSprite controller)
        => SetupAnimationState(controller, "idle_loop");

    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (Creature == null || side != CombatSide.Player) return;
        var owner = Creature.PetOwner;
        if (owner == null || participants == null || !participants.Contains(owner.Creature)) return;

        //设计稿（作者补充）：两个栏位各执行一次。
        await BeastCommands.Act(choiceContext, owner, Creature);
    }

    public override PowerModel CreateCommandPower() => ModelDb.Power<BearCommandPower>().ToMutable();
}
