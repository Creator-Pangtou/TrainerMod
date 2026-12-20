namespace TrainerMod.Content.Powers;

/// <summary>
/// 狼身上的状态图标。描述取自设计稿的「野兽」条目：
/// **拥有一个指令栏位。每回合开始时，执行一次指令。**
///
/// 槽位状态本身住在基类 <see cref="BeastCommandPower"/> 里；这个子类只负责
/// "哪只野兽挂哪个 power"（不同野兽的描述/图标/栏位数各不同）。
/// </summary>
public sealed class WolfCommandPower : BeastCommandPower
{
}
