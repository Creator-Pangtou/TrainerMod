using MegaCrit.Sts2.Core.HoverTips;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using TrainerMod.Content.Monsters;
using TrainerMod.Content.Powers;
using TrainerMod.Systems;
using TrainerMod.Content.Cards;

namespace TrainerMod.Content.Powers;

public abstract class LegionPower : TrainerPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}

public sealed class PursuitPower : LegionPower
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [TrainerHoverTips.Beasts];
    public override PowerType Type => PowerType.Debuff;
    public override PowerInstanceType InstanceType => PowerInstanceType.InstancedPerApplier;
    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props,
        Creature? dealer, CardModel? cardSource, CardPlay? cardPlay) =>
        target == Owner && Applier?.Player is { } player && BeastCommands.IsOwnedBeast(dealer,player)
            && props.IsPoweredAttack() ? 1.5m : 1m;
    public override async Task AfterSideTurnEnd(PlayerChoiceContext ctx, CombatSide side, IEnumerable<Creature> participants)
    {
        if (Applier != null && participants.Contains(Applier)) await PowerCmd.Decrement(this);
    }
    public static Creature? Select(Player player)
    {
        var targets = player.Creature.CombatState!.HittableEnemies.ToList();
        return targets.FirstOrDefault(e => e.Powers.OfType<PursuitPower>().Any(p => p.Applier == player.Creature))
            ?? player.RunState.Rng.CombatTargets.NextItem(targets);
    }
}

public sealed class ForelimbPower : LegionPower
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromCardWithCardHoverTips<AmbushTrainer>();

    private void Update(CardModel card)
    {
        if (card is AmbushTrainer && card.Owner == Owner.Player)
            card.DynamicVars["Hits"].BaseValue = (card.IsUpgraded ? 3 : 2) + Amount;
    }
    public override Task AfterPowerAmountChanged(PlayerChoiceContext ctx, PowerModel power, decimal amount,
        Creature? applier, CardModel? cardSource)
    {
        if (power == this && Owner.Player?.PlayerCombatState is { } state)
        {
            foreach (var card in state.AllCards) Update(card);
            foreach (var pet in BeastCommands.GetBeasts(Owner.Player))
                if (BeastCommands.GetCommandPower(pet) is { } commands)
                    for (int i = 0; i < commands.PeekCount(); i++)
                        if (commands.Peek(i)?.LiveCard is { } live) Update(live);
        }
        return Task.CompletedTask;
    }
    public override Task AfterCardEnteredCombat(CardModel card) { Update(card); return Task.CompletedTask; }
}

public sealed class SwiftOrdersPower : LegionPower {
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [TrainerHoverTips.Command,TrainerHoverTips.Beasts,TrainerHoverTips.Instinct];
 }

public sealed class BloodthirstTrainerPower : LegionPower
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<StrengthPower>()];

    public override async Task AfterCurrentHpChanged(Creature creature, decimal delta)
    {
        if (delta >= 0 || Owner.IsDead || Owner.CombatState is not { } state) return;
        for (int i = 0; i < Amount; i++)
        {
            var ally = Owner.Player!.RunState.Rng.CombatTargets.NextItem(state.Allies.Where(c => c.IsAlive).ToList());
            if (ally != null) await PowerCmd.Apply<StrengthPower>(new BlockingPlayerChoiceContext(), ally, 1, Owner, null);
        }
    }
    public override async Task AfterPlayerTurnStartEarly(PlayerChoiceContext ctx, Player player)
    {
        if (player == Owner.Player) await PowerCmd.Remove(this);
    }
}

public sealed class WatchFirePower : LegionPower
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(StaticHoverTip.Block)];

    public override async Task AfterCurrentHpChanged(Creature creature, decimal delta)
    {
        if (delta < 0 && Owner.IsAlive) await CreatureCmd.GainBlock(Owner, Amount, ValueProp.Unpowered, null);
    }
}

public sealed class PrimalWildnessPower : LegionPower
{
    private void Adjust(CardModel card)
    {
        if (card.Owner == Owner.Player && card.Type == CardType.Attack && !card.EnergyCost.CostsX
            && card.EnergyCost.GetWithModifiers((CostModifiers)0) == 1) card.EnergyCost.SetCustomBaseCost(0);
    }
    public override Task AfterApplied(Creature? applier, CardModel? source)
    {
        if (Owner.Player?.PlayerCombatState is { } state)
        {
            foreach (var card in state.AllCards) Adjust(card);
            foreach (var pet in BeastCommands.GetBeasts(Owner.Player))
                if (BeastCommands.GetCommandPower(pet) is { } commands)
                    for (int i = 0; i < commands.PeekCount(); i++)
                        if (commands.Peek(i)?.LiveCard is { } live) Adjust(live);
        }
        return Task.CompletedTask;
    }
    public override Task AfterCardEnteredCombat(CardModel card) { Adjust(card); return Task.CompletedTask; }
}

public sealed class IceTrapStrengthPower : TemporaryStrengthPower, ICustomPower
{
    public string CustomPackedIconPath => TrainerPowerIcons.Small;
    public string CustomBigIconPath => TrainerPowerIcons.Large;
    public string CustomBigBetaIconPath => TrainerPowerIcons.Large;
    public override AbstractModel OriginModel => ModelDb.Card<IceTrap>();
    protected override bool IsPositive => false;
}
