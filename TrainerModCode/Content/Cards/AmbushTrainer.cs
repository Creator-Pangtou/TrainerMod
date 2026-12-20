using System;
using System.Collections.Generic;
using System.Linq;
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
/// 连爪。沿用原突袭的模型 ID 和卡图路径。
///
/// 两种用法：正常打出＝打指定敌人；交给野兽＝由野兽**随机**挑一个可击中的敌人执行。
/// </summary>
public sealed class AmbushTrainer : TrainerCommandCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(3m, ValueProp.Move), new DynamicVar("Hits", 2m)];

    protected override string FallbackPortraitPath => ImageHelper.GetImagePath("atlases/card_atlas.sprites/necrobinder/unleash.tres");

    public AmbushTrainer() : base(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        Creature? target = cardPlay.Target;

        //拖到自己野兽身上 = 交付指令，不结算伤害。
        if (BeastCommands.IsOwnedBeast(target, Owner))
        {
            await BeastCommands.Deliver(choiceContext, Owner, target!, this);
            return;
        }

        ArgumentNullException.ThrowIfNull(target);

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
#if TRAINER_INTEGRATED
            .FromCard(this, cardPlay)
#else
            .FromCard(this)
#endif
            .Targeting(target)
            .WithHitCount(DynamicVars["Hits"].IntValue)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

    }

    public override async Task<bool> ExecuteAsBeast(PlayerChoiceContext choiceContext, Creature beast, int depth)
    {
        var combatState = beast.CombatState;
        if (combatState == null || !beast.IsAlive) return false;

        var target = Owner.RunState.Rng.CombatTargets.NextItem(combatState.HittableEnemies.ToList());
        if (target == null) return false;

        for (int hit = 0; hit < DynamicVars["Hits"].IntValue && target.IsAlive && beast.IsAlive; hit++)
        {
            await CreatureCmd.Damage(choiceContext, target, DynamicVars.Damage.BaseValue, ValueProp.Move, beast, this
#if TRAINER_INTEGRATED
            , null
#endif
            );
        }
        return true;
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Hits"].UpgradeValueBy(1m);
    }
}
