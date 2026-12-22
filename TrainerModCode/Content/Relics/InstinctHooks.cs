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

namespace TrainerMod.Content.Relics;

public sealed partial class BoneWhistle
{
    public override async Task BeforeSideTurnEnd(PlayerChoiceContext ctx, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player || !participants.Contains(Owner.Creature) ||
            Owner.Creature.CombatState is not { } state) return;
        await InstinctEngine.Grant(ctx, Owner, c => InstinctEngine.EndGain(BeastCommands.GetCommandPower(c)!, state.RoundNumber));
    }

    public override async Task AfterPlayerTurnStartEarly(PlayerChoiceContext ctx, Player player)
    {
        if (player != Owner) return;
        foreach (var rat in BeastCommands.GetBeasts(player).Where(c => c.Monster is RatModel))
            await CreatureCmd.Damage(ctx,rat,1,ValueProp.Unblockable | ValueProp.Unpowered,rat,null,null);
    }

    public override Task AfterDamageGiven(PlayerChoiceContext ctx, Creature? dealer, DamageResult result,
        ValueProp props, Creature target, CardModel? source)
    {
        var receiver = result.Receiver;
        if (receiver.Monster is not BearModel || receiver.PetOwner != Owner ||
            !props.IsPoweredAttack() || result.UnblockedDamage <= 0) return Task.CompletedTask;
        return InstinctEngine.Grant(ctx,Owner,c => c == receiver ? 3 : 0);
    }

    public override Task AfterCardGeneratedForCombat(CardModel card, Player? creator) =>
        creator == Owner ? InstinctEngine.Grant(new BlockingPlayerChoiceContext(),Owner,
            c => c.Monster is StitchedModel ? 2 : 0) : Task.CompletedTask;

#if TRAINER_115
    public override Task BeforeCardPlayed(CardPlay play)
    {
        if (play.Player != Owner || !play.IsFirstInSeries || Owner.Character is not Trainer ||
            play.Card.Type is not (CardType.Skill or CardType.Power)) return Task.CompletedTask;
        return CreatureCmd.TriggerAnim(Owner.Creature, play.Card.Type == CardType.Power ? "PowerUp" : "Cast", Owner.Character.CastAnimDelay);
    }
#endif

    public override Task AfterCardPlayed(PlayerChoiceContext ctx, CardPlay play)
    {
        if (play.Player != Owner) return Task.CompletedTask;
        int spent = play.Card is TrainerCommandCard && play.IsFirstInSeries ? play.Resources.EnergySpent : 0;
        if (spent == 0) return Task.CompletedTask;
        return InstinctEngine.Grant(ctx,Owner,c => c.Monster is ElephantModel ? spent : 0);
    }

    public override Task AfterEnergySpent(CardModel card, int amount)
    {
        // 指令的费用在落槽后统一结算，避免大象在替换前执行旧指令。
        if (card.Owner != Owner || amount <= 0 || card is TrainerCommandCard) return Task.CompletedTask;
        return InstinctEngine.Grant(new BlockingPlayerChoiceContext(),Owner,c => c.Monster is ElephantModel ? amount : 0);
    }
}
