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
using MegaCrit.Sts2.Core.Animation;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using TrainerMod.Content.Cards;
using TrainerMod.Content.Piles;
using TrainerMod.UI;

namespace TrainerMod.Content.Monsters;

public abstract class LegionBeast(int hp, float size) : BeastModel(hp, 1, BeastAnchor.Behind)
{
    public override string? CustomVisualPath => SceneHelper.GetScenePath("creature_visuals/osty");
    public override float VisualScale => size;
    public override CreatureAnimator? SetupCustomAnimationStates(MegaSprite controller)
        => SetupAnimationState(controller, "idle_loop", "die", false, "hurt", false, "attack", false, "cast", false);

    public override async Task BeforeSideTurnEnd(PlayerChoiceContext ctx, CombatSide side, IEnumerable<Creature> participants)
    {
        if (this is RatModel or LionModel || side != CombatSide.Player || Creature?.PetOwner is not { } player ||
            !Creature.IsAlive || !participants.Contains(player.Creature)) return;
        if (this is TurtleModel && BeastCommands.GetCommandPower(Creature)?.Peek(0)?.LiveCard == null)
            await CreatureCmd.GainBlock(player.Creature, 3, ValueProp.Unpowered, null);
        await BeastCommands.Act(ctx, player, Creature);
    }
}

public sealed class RatModel() : LegionBeast(6, 0.52f)
{
    public override PowerModel CreateCommandPower() => ModelDb.Power<RatCommandPower>().ToMutable();
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext ctx, Player player)
    {
        if (IsOwnedBy(player)) await BeastCommands.Act(ctx, player, Creature);
    }
}

public sealed class TurtleModel() : LegionBeast(16, 0.8f)
{
    public override PowerModel CreateCommandPower() => ModelDb.Power<TurtleCommandPower>().ToMutable();

}

public sealed class RabbitModel() : LegionBeast(8, 0.62f)
{
    public override PowerModel CreateCommandPower() => ModelDb.Power<RabbitCommandPower>().ToMutable();
    public override decimal ModifyHandDraw(Player player, decimal count) =>
        IsOwnedBy(player) && Creature.CombatState?.RoundNumber == 1 ? count + 1 : count;
}

public sealed class StitchedModel() : LegionBeast(15, 0.93f)
{
    public override PowerModel CreateCommandPower() => ModelDb.Power<StitchedCommandPower>().ToMutable();
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext ctx, Player player)
    {
        if (!IsOwnedBy(player) || BeastCommands.GetCommandPower(Creature) is not { } power) return;
        for (int i = 0; i < power.SlotCount; i++)
        {
            if (power.Peek(i)?.LiveCard is not TrainerCommandCard old ||
                LegionEffects.RandomCommand(player, old.Id) is not { } next) continue;
            var previous = power.Take(i);
            power.Set(i, new BeastCommandPower.Slot { LiveCard = next, CardId = next.Id });
            var moved = await CardPileCmd.Add(next, CommandPile.CommandPileType, CardPilePosition.Top, null, false);
            if (moved.success) await CardPileCmd.RemoveFromCombat(old, true);
            else power.Set(i, previous);
        }
        CommandSlotBar.Refresh(Creature);
    }
}

public sealed class FoxModel() : LegionBeast(12, 0.72f)
{
    public override PowerModel CreateCommandPower() => ModelDb.Power<FoxCommandPower>().ToMutable();

}

public sealed class LionModel() : LegionBeast(20, 1.12f)
{
    public override PowerModel CreateCommandPower() => ModelDb.Power<LionCommandPower>().ToMutable();

}

public sealed class ElephantModel() : LegionBeast(32, 1.25f)
{
    public override PowerModel CreateCommandPower() => ModelDb.Power<ElephantCommandPower>().ToMutable();
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext ctx, Player player)
    {
        if (IsOwnedBy(player) && Creature.CombatState?.RoundNumber == 1)
            await CreatureCmd.GainBlock(player.Creature, 12, ValueProp.Unpowered, null);
    }
}
