using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace TrainerMod.Content.Cards;

// Trigger cards can play directly from either pile. Keep deck/library previews vanilla.
internal sealed class TriggerDamageVar(decimal amount) : DamageVar(amount, ValueProp.Move)
{
    public override void UpdateCardPreview(CardModel card, CardPreviewMode mode, Creature? target, bool runGlobalHooks) =>
        base.UpdateCardPreview(card, mode, target, runGlobalHooks || TriggerCard.CanPreviewFromPile(card));
}

internal sealed class TriggerBlockVar(decimal amount) : BlockVar(amount, ValueProp.Move)
{
    public override void UpdateCardPreview(CardModel card, CardPreviewMode mode, Creature? target, bool runGlobalHooks) =>
        base.UpdateCardPreview(card, mode, target, runGlobalHooks || TriggerCard.CanPreviewFromPile(card));
}

internal sealed class CommandBlockVar(decimal amount) : BlockVar(amount, ValueProp.Move)
{
    public override void UpdateCardPreview(CardModel card, CardPreviewMode mode, Creature? target, bool runGlobalHooks)
    {
        if (card is not TrainerCommandCard { PreviewActor: { IsAlive: true, CombatState: { } combat } beast })
        {
            base.UpdateCardPreview(card, mode, target, runGlobalHooks);
            return;
        }
        // ExecuteAsBeast passes no player CardPlay to GainBlock.
        PreviewValue = Hook.ModifyBlock(combat, beast, BaseValue, Props, null, null, out _);
    }
}

// Tough Hide grants one combined block. Apply multipliers once to the total,
// then display the difference as the bonus instead of adding Dexterity twice.
internal sealed class BeastBlockBonusVar(decimal amount) : DynamicVar("Bonus", amount)
{
    public override void UpdateCardPreview(CardModel card, CardPreviewMode mode, Creature? target, bool runGlobalHooks)
    {
        PreviewValue = BaseValue;
        if (card is not ToughHideTrainer { PreviewActor: { IsAlive: true, CombatState: { } combat } beast } hide)
            return;
        decimal Preview(decimal value) => Hook.ModifyBlock(combat, beast, value, ValueProp.Move, null, null, out _);
        PreviewValue = Preview(hide.BeastBlock) - Preview(hide.DynamicVars.Block.BaseValue);
    }
}
