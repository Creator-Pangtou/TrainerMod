using System;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;

namespace TrainerMod;

/// <summary>
/// 模组入口。游戏通过 <c>[ModInitializer]</c> 找到并调用 <see cref="Init"/>。
///
/// 初始化补丁并注册野兽招募奖励。合编时主入口也需调用 BeastRecruitReward.Register()。
///  · 模型（角色/卡/能力/遗物/怪物）由 BaseLib 在 `ModelDb.Init` 时自动实例化并注册，
///    卡牌归属池靠基类上的 `[Pool]`，**不需要**手工 `AddModelToPool`；
///  · 角色进选人列表靠 `CustomCharacterModel` 构造时的 `AddCharacter`，不需要旧代码的 `RosterPatch`。
///
/// 并入主模组时：删掉本文件 + <see cref="PatchBootstrap"/>，由主树 `MainFile.Initialize()` 的
/// 逐类 Harmony 扫描接住 `Patches/` 下的全部补丁。
/// </summary>
[ModInitializer(nameof(Init))]
public static class ModEntry
{
    public static void Init()
    {
        try
        {
            PatchBootstrap.Apply();
            Content.Relics.BeastRecruitReward.Register();
            Log.Info("[TrainerMod] initializer finished.", 2);
        }
        catch (Exception ex)
        {
            Log.Error("[TrainerMod] initializer failed: " + ex, 2);
        }
    }
}
