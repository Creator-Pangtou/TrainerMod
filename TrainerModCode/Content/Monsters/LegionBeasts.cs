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

public abstract class LegionBeast(int hp, float size, BeastAnchor anchor = BeastAnchor.Ground) : BeastModel(hp, anchor)
{
    public override string? CustomVisualPath => SceneHelper.GetScenePath("creature_visuals/osty");
    public override float VisualScale => size;
#if TRAINER_115
    public override MegaCrit.Sts2.Core.Nodes.Combat.NCreatureVisuals? CreateCustomVisuals() => this switch
    {
        StitchedModel => CombatVisuals.Create("stitched", .119f, 180, 164),
        RabbitModel => CombatVisuals.Create("rabbit", .192f, 153, 105),
        FoxModel => CombatVisuals.Create("fox", .174f, 298, 144),
        LionModel => CombatVisuals.Create("lion", .154f, 196, 153),
        ElephantModel => CombatVisuals.Create("elephant", .129f, 284, 188),
        RatModel => CombatVisuals.Create("rat", .172f, 236, 123),
        TurtleModel => CombatVisuals.Create("turtle", .175f, 246, 157),
        _ => null
    };
#endif
    public override CreatureAnimator? SetupCustomAnimationStates(MegaSprite controller)
    {
        string dead = "die";
#if TRAINER_115
        if (controller.HasAnimation("idle_loop") && controller.HasAnimation("death")) dead = "death";
#endif
        return SetupAnimationState(controller, "idle_loop", dead, false, "hurt", false, "attack", false, "cast", false);
    }

}

public sealed class RatModel() : LegionBeast(10, 0.52f)
{
    public override PowerModel CreateCommandPower() => ModelDb.Power<RatCommandPower>().ToMutable();
}

public sealed class TurtleModel() : LegionBeast(16, 0.8f)
{
    public override PowerModel CreateCommandPower() => ModelDb.Power<TurtleCommandPower>().ToMutable();

}

public sealed class RabbitModel() : LegionBeast(8, 0.62f)
{
    public override PowerModel CreateCommandPower() => ModelDb.Power<RabbitCommandPower>().ToMutable();
}

public sealed class StitchedModel() : LegionBeast(15, 0.93f, BeastAnchor.Overhead)
{
    public override PowerModel CreateCommandPower() => ModelDb.Power<StitchedCommandPower>().ToMutable();
    internal async Task ChangeCommand(Player player)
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

public sealed class ElephantModel() : LegionBeast(30, 1.25f)
{
    public override PowerModel CreateCommandPower() => ModelDb.Power<ElephantCommandPower>().ToMutable();

}
