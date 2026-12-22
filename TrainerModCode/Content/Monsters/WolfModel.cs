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
/// 独立版使用狼的 Spine 骨架，保留奥斯提场景作为缺资源时的后备。
/// </summary>
public sealed class WolfModel : BeastModel
{
    public WolfModel() : base(hp: 20, anchor: BeastAnchor.Ground) { }

    public override string? CustomVisualPath => SceneHelper.GetScenePath("creature_visuals/osty");

#if TRAINER_115
    public override MegaCrit.Sts2.Core.Nodes.Combat.NCreatureVisuals? CreateCustomVisuals()
        => TrainerMod.UI.CombatVisuals.Create("wolf", 0.175f, 237, 144);
#endif

    public override CreatureAnimator? SetupCustomAnimationStates(MegaSprite controller)
    {
#if TRAINER_115
        if (controller.HasAnimation("death") && controller.HasAnimation("idle_loop"))
            return SetupAnimationState(controller, "idle_loop", "death", false, "hurt", false, "attack", false, "cast", false);
#endif
        return SetupAnimationState(controller, "idle_loop", "die", false, "hurt", false, "attack", false, "cast", false);
    }

    public override PowerModel CreateCommandPower() => ModelDb.Power<WolfCommandPower>().ToMutable();
}
