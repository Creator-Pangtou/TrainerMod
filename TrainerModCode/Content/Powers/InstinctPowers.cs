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
using MegaCrit.Sts2.Core.HoverTips;

namespace TrainerMod.Content.Powers;

public sealed class PrimalFormPower : BeastCommandPower
{
    public override PowerStackType StackType => PowerStackType.Counter;
}
public sealed class HandsOnTrainerPower : LegionPower
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [TrainerHoverTips.Command, HoverTipFactory.FromKeyword(TrainerMod.Keywords.TrainerKeywords.Trigger)];

    internal static bool Qualifies(CardModel card, bool auto, bool first) =>
        !auto && first && card is TrainerMod.Content.Cards.TrainerCommandCard { CanTargetOwnBeast: true } or TrainerMod.Content.Cards.TriggerCard;

    public override async Task AfterCardPlayed(PlayerChoiceContext ctx, CardPlay play)
    {
        if (play.Player == Owner.Player && Qualifies(play.Card, play.IsAutoPlay, play.IsFirstInSeries))
            await CreatureCmd.GainBlock(Owner, Amount, ValueProp.Unpowered, null);
    }
}

public sealed class StoneTossPower : LegionPower
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [TrainerHoverTips.Command];
}
public sealed class ReflexTrainerPower : LegionPower
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [TrainerHoverTips.Beasts,TrainerHoverTips.Instinct,HoverTipFactory.FromKeyword(TrainerMod.Keywords.TrainerKeywords.Trigger)];
}
public sealed class FallBackTrainerPower : LegionPower
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [TrainerHoverTips.Beasts];
    public Creature? Guard {get;set;}
    public override PowerStackType StackType => PowerStackType.Single;
    public override Creature ModifyUnblockedDamageTarget(Creature target, decimal amount, ValueProp props, Creature? dealer) =>
        target == Owner && Guard is {IsAlive:true} guard && !props.HasFlag(ValueProp.Unblockable) ? guard : target;
    public override async Task AfterPlayerTurnStartEarly(PlayerChoiceContext ctx, Player player)
    {
        if (Owner.Player==player) await PowerCmd.Remove(this);
    }
}
