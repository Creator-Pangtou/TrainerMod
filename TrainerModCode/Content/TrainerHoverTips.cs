using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using TrainerMod.Localization;

namespace TrainerMod.Content;

/// <summary>
/// 卡面上**不是关键词**但需要 hover 说明的机制。
///
/// 「指令」是 <c>CardKeyword</c>：带它的牌由 `CardModel.HoverTips` 自动挂提示，
/// **只是在文字里提到它**的牌（观察局势、雷厉风行）必须自己加
/// `HoverTipFactory.FromKeyword(TrainerKeywords.Command)`。
///
/// 「唤醒」不是关键词（它是召唤规则，不需要印在卡面词条行），所以用这里的手写提示。
/// 卡面文字里它仍然要写成 <c>[gold]唤醒[/gold]</c>。
/// </summary>
public static class TrainerHoverTips
{
    public static IHoverTip Instinct => new HoverTip(
        new LocString("cards", TrainerStrings.Prefix + "INSTINCT.title"),
        new LocString("cards", TrainerStrings.Prefix + "INSTINCT.description"), null);
    public static IHoverTip Command => HoverTipFactory.FromKeyword(TrainerMod.Keywords.TrainerKeywords.Command);
    public static IHoverTip Beasts => new HoverTip(
        new LocString("cards", TrainerStrings.Prefix + "BEASTS.title"),
        new LocString("cards", TrainerStrings.Prefix + "BEASTS.description"), null);

    private static IHoverTip? _awaken;
    public static IHoverTip Act => new HoverTip(
        new LocString("cards", TrainerStrings.Prefix + "ACT.title"),
        new LocString("cards", TrainerStrings.Prefix + "ACT.description"), null);

    private static IHoverTip? _wolf;
    private static IHoverTip? _hawk;
    private static IHoverTip? _bear;

    /// <summary>「唤醒」的 hover 说明（懒建，全模组共用一个实例）。</summary>
    public static IHoverTip Awaken => _awaken ??= new HoverTip(
        new LocString("cards", TrainerStrings.Prefix + "WAKE.title"),
        new LocString("cards", TrainerStrings.Prefix + "WAKE.description"),
        null);

    /// <summary>狼的 hover：与身上那个状态 power 用同一段设计稿描述。</summary>
    public static IHoverTip Wolf => _wolf ??= Beast(TrainerStrings.Prefix + "WOLF_COMMAND_POWER");

    /// <summary>鹰的 hover。</summary>
    public static IHoverTip Hawk => _hawk ??= Beast(TrainerStrings.Prefix + "HAWK_COMMAND_POWER");

    /// <summary>熊的 hover。</summary>
    public static IHoverTip Bear => _bear ??= Beast(TrainerStrings.Prefix + "BEAR_COMMAND_POWER");

    /// <summary>野兽 hover = 它身上那个 power 的标题与描述（powers 表）。</summary>
    private static IHoverTip Beast(string key) => new HoverTip(
        new LocString("powers", key + ".title"),
        new LocString("powers", key + ".description"),
        null);
}
