using System;
using System.Linq;
using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using TrainerMod.Content.Cards;
using TrainerMod.Content.Piles;

namespace TrainerMod.Systems;

internal static class BeastAttack
{
    // FromCard 默认使用主人，FromOsty 仅允许奥斯提。保留卡牌来源，只替换攻击者。
    private static readonly Action<AttackCommand, Creature> SetAttacker =
        AccessTools.PropertySetter(typeof(AttackCommand), nameof(AttackCommand.Attacker))
            .CreateDelegate<Action<AttackCommand, Creature>>();

    internal static AttackCommand Build(TrainerCommandCard card, Creature beast, int hits)
    {
        var attack = DamageCmd.Attack(card.DynamicVars.Damage.BaseValue)
            .FromCard(card, null).WithNoAttackerAnim().WithHitCount(hits);
        SetAttacker(attack, beast);
        return attack;
    }

    internal static async Task Execute(PlayerChoiceContext ctx, TrainerCommandCard card,
        Creature beast, Creature? target, int hits)
    {
        if (beast.CombatState is not { } combat || !beast.IsAlive) return;
        var attack = Build(card, beast, hits);
        if (target != null) attack.Targeting(target);
        else attack.TargetingAllOpponents(combat);
        await attack.Execute(ctx);

        // 蜷身在最后一击之后按来源卡结算。仅通知命中目标的蜷身，不能广播玩家出牌事件。
        var curls = attack.Results.SelectMany(group => group).Select(r => r.Receiver)
            .Where(c => c.IsAlive).Distinct().SelectMany(c => c.Powers.OfType<CurlUpPower>()).ToList();
        if (curls.Count == 0) return;
        var play = new CardPlay
        {
            Card = card, Player = card.Owner, Target = target, ResultPile = CommandPile.CommandPileType,
            Resources = default, IsAutoPlay = true, PlayIndex = 0, PlayCount = 1
        };
        foreach (var curl in curls)
        {
            ctx.PushModel(curl);
            try { await curl.AfterCardPlayed(ctx, play); }
            finally { ctx.PopModel(curl); }
        }
    }
}