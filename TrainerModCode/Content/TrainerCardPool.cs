using BaseLib.Abstracts;
using Godot;

namespace TrainerMod.Content;

/// <summary>
/// 驯兽师的专属卡池（角色池，非共享）。
///
/// 归属规则：卡牌基类 <see cref="Cards.TrainerCard"/> 上打了 <c>[Pool(typeof(TrainerCardPool))]</c>，
/// 所有驯兽师卡自动入池 —— **不再手写 <c>GenerateAllCards</c> 列表**（旧代码手写了 4 张，
/// 每加一张卡都要改两处，而且它的 <c>FilterThroughEpochs</c> 把整个无色池拼进了角色池，
/// 会让奖励里冒出全部无色牌，已删除）。
///
/// </summary>
public class TrainerCardPool : CustomCardPoolModel
{
    /// <summary>内部标识（非显示名）。</summary>
    public override string Title => "trainer";

    /// <summary>卡框使用较浅的暖棕色，独立于角色名和地图的主题色。</summary>
    public override Color ShaderColor => new("C78D5D");

    /// <summary>牌库/卡组界面的小卡图标颜色。</summary>
    public override Color DeckEntryCardColor => Trainer.ThemeBrown;

    /// <summary>角色池不是无色池。</summary>
    public override bool IsColorless => false;

#if TRAINER_INTEGRATED
    public override string EnergyColorName => BaseLib.Patches.UI.CustomEnergyIconPatches.GetEnergyColorName(Id);
    public override string BigEnergyIconPath => Trainer.EnergyDir + "big_energy.png";
    public override string TextEnergyIconPath => Trainer.EnergyDir + "text_energy.png";
#else
    // 独立版没有 PCK，沿用本体图标。
    public override string EnergyColorName => "necrobinder";
#endif
}
