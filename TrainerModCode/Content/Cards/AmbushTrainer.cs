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

public sealed class AmbushTrainer() : TrainerCommandCard(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy)
{
    private int? sharpenRound;
    internal void MakeFreeFromSharpen()
    {
        sharpenRound = Owner.Creature.CombatState?.RoundNumber;
        EnergyCost.SetThisTurnOrUntilPlayed(0);
    }

    internal void ConsumeSharpenOnDelivery()
    {
        if (sharpenRound is not { } round || Owner.Creature.CombatState?.RoundNumber != round) return;
        sharpenRound = null;
        if (EnergyCost.AfterCardPlayedCleanup()) InvokeEnergyCostChanged();
    }

    public override Task AfterCardPlayed(PlayerChoiceContext ctx, CardPlay play)
    {
        if (play.Card == this) sharpenRound = null;
        return Task.CompletedTask;
    }

    protected override string FallbackPortraitPath => ImageHelper.GetImagePath("atlases/card_atlas.sprites/necrobinder/unleash.tres");
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(3, ValueProp.Move), new HitCountVar("Hits", 2)];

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

        var target = TrainerMod.Content.Powers.PursuitPower.Select(Owner);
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
        DynamicVars["Hits"].UpgradeValueBy(1);
    }
}
