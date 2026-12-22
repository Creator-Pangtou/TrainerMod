using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.ValueProps;

namespace TrainerMod.Content.Powers;

/// <summary>
/// 沿用奥斯提 DieForYouPower 的承伤判定。敌人的目标仍是主人，先扣主人格挡，
/// 再把剩余攻击伤害交给活着的熊。引擎会把溢出伤害结算给主人。
/// 熊死亡时沿用野兽的离场与指令回手规则。
/// </summary>
public sealed class BearCommandPower : BeastCommandPower
{
    public override Creature ModifyUnblockedDamageTarget(Creature target, decimal amount, ValueProp props, Creature? dealer)
    {
        //只接管"打在我家主人的**攻击**伤害"，其余（DoT、自伤、非攻击）原样走。
        if (target != Owner?.PetOwner?.Creature) return target;
        if (Owner.IsDead || System.Linq.Enumerable.Any(target.Powers, p => p is FallBackTrainerPower { Guard.IsAlive: true })) return target;
        if (!props.IsPoweredAttack()) return target;

        return Owner;
    }
}
