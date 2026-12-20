using BaseLib.Abstracts;

namespace TrainerMod.Content;

/// <summary>
/// 驯兽师的药水池（角色池，非共享）。本轮为空池。
///
/// 空池不会变成"没有药水奖励" —— 原版生成药水奖励时会并上共享药水池。
/// 专属药水将来通过 <c>[Pool(typeof(TrainerPotionPool))]</c> 自动加入。
/// </summary>
public class TrainerPotionPool : CustomPotionPoolModel
{
#if TRAINER_INTEGRATED
    public override string EnergyColorName => BaseLib.Patches.UI.CustomEnergyIconPatches.GetEnergyColorName(Id);
    public override string BigEnergyIconPath => Trainer.EnergyDir + "big_energy.png";
    public override string TextEnergyIconPath => Trainer.EnergyDir + "text_energy.png";
#else
    // 独立版没有 PCK，沿用本体图标。
    public override string EnergyColorName => "necrobinder";
#endif
}
