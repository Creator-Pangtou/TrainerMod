using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Helpers;

namespace TrainerMod.Content.Powers;

internal static class TrainerPowerIcons
{
    public static string Small => ImageHelper.GetImagePath("atlases/power_atlas.sprites/missing_power.tres");
    public static string Large => ImageHelper.GetImagePath("powers/missing_power.png");
}

public abstract class TrainerPower : CustomPowerModel
{
    public sealed override string CustomPackedIconPath => TrainerPowerIcons.Small;
    public sealed override string CustomBigIconPath => TrainerPowerIcons.Large;
    public sealed override string CustomBigBetaIconPath => TrainerPowerIcons.Large;
}
