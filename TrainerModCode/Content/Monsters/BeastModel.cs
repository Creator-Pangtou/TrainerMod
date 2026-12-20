using System;
using System.Threading.Tasks;
using System.Linq;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using TrainerMod.Content.Powers;

namespace TrainerMod.Content.Monsters;

/// <summary>野兽的固定站位。作者指定：狼在角色身后、熊在身前、鹰在左上方。</summary>
public enum BeastAnchor
{
    /// <summary>角色身后（左）。</summary>
    Behind,

    /// <summary>角色身前（右，靠敌人一侧）。</summary>
    Front,

    /// <summary>角色左上方（抬高，避开身子）。</summary>
    UpperLeft,

    /// <summary>正上方 —— **预留给"角色自己也有指令槽"**，本轮没有使用者。</summary>
    Overhead,
}

/// <summary>
/// 所有野兽的基类。
///
/// ## 共同点
///  · 是**宠物**（<see cref="CustomPetModel"/>）：`PlayerCmd.AddPet` 召唤，`Creature.PetOwner` 指向主人；
///  · 没有自己的意图/行动（`NOTHING_MOVE`），行动完全由指令驱动；
///  · 有一个 <see cref="BeastCommandPower"/> 承载指令栏；
///  · **可以被击中**（不覆写 `ShouldAllowHitting`）—— 这样荆棘反伤能打到它们；
///    而原版敌人只会把 `PlayerCreatures`（真人玩家）当攻击目标，所以不会被敌人普攻。
///
/// ## 站位
/// 见 <see cref="BeastAnchor"/> 与 <c>BeastLayout</c>：固定锚点，不参与原版的宠物自动摆位。
/// </summary>
public abstract class BeastModel(int hp, int baseSlotCount, BeastAnchor anchor) : CustomPetModel(true)
{
    private readonly int _hp = hp;
    private readonly int _baseSlotCount = baseSlotCount;

    public override int MinInitialHp => _hp;

    public override int MaxInitialHp => _hp;

    public override bool ShouldShowInCompendium => false;

    public override bool HasDeathSfx => false;

    /// <summary>本类自带的栏位数（不含扩充）。</summary>
    public int BaseSlotCount => _baseSlotCount;

    /// <summary>
    /// 当前栏位数 = 基础值 + 身上「扩充指令栏」类 power 的层数。
    /// **动态值**：以后加"增加指令栏"的卡时，只要挂一个 `ExtraCommandSlotPower` 即可，
    /// 头顶 UI 与 store 都会自动跟上（UI 每帧比对栏位数）。
    /// </summary>
    public virtual int CommandSlotCount
    {
        get
        {
            int extra = Creature?.Powers.OfType<ExtraCommandSlotPower>().Sum(p => p.Amount) ?? 0;
            return Math.Max(0, _baseSlotCount + extra);
        }
    }

    /// <summary>固定站位锚点。</summary>
    public BeastAnchor Anchor => anchor;

    /// <summary>视觉缩放（借来的原版模型大小不一，用它调到合适体量）。</summary>
    public virtual float VisualScale => 1f;

    /// <summary>
    /// 借来的模型是不是**朝左**的（敌人模型都朝左）。玩家侧的野兽要朝右，为 true 时水平镜像。
    /// </summary>
    public virtual bool FlipHorizontally => false;

    /// <summary>
    /// 这只野兽身上挂哪个状态 power（狼/鹰/熊各一个，描述取自设计稿的野兽条目）。
    /// ⚠️ 必须返回**可变副本**（模型会被 Apply 到具体生物上）。
    /// </summary>
    public abstract PowerModel CreateCommandPower();

    /// <summary>这只野兽是不是某个玩家的（活着的）宠物。</summary>
    public bool IsOwnedBy(Player? owner)
    {
        return owner != null && Creature != null && Creature.IsAlive && Creature.PetOwner == owner;
    }

    /// <summary>
    /// 野兽死亡时把指令还回手牌。
    ///
    /// 真正的实现挂在 <see cref="BeastCommandPower"/> 上；这里只是**兜底**：
    /// 万一某个版本先移除 power 再调怪物钩子，槽里的牌也不至于人间蒸发（先清空者生效，重复调用是空操作）。
    /// </summary>
    public override Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature,
#if TRAINER_115
        MegaCrit.Sts2.Core.Models.CardModel? source,
#endif
        bool wasRemovalPrevented, float deathAnimLength)
    {
        // AfterDeath 向所有监听者广播，其他生物死亡时保留本兽的指令。
        if (creature != Creature || wasRemovalPrevented) return Task.CompletedTask;
        var power = Systems.BeastCommands.GetCommandPower(Creature);
        return power == null
            ? Task.CompletedTask
            : Systems.BeastCommands.ReturnAllCommands(choiceContext, power);
    }
}
