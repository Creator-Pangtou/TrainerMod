using BaseLib.Abstracts;
using BaseLib.Patches.Content;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;
using TrainerMod.UI;

namespace TrainerMod.Content.Piles;

/// <summary>
/// 指令牌堆：被交付给野兽的指令牌实际存放的地方（**每位玩家一个**）。
/// 设计照搬原 TrainerMod：
///  · `NeedsCustomTransitionVisual = true` —— 交付时不走弃牌堆那套过场，直接按
///    <see cref="GetTargetPosition"/> 飞向野兽头顶的指令栏；
///  · `CardShouldBeVisible = false` —— 牌堆里不显示卡面（显示的是头顶格子里的迷你卡）；
///  · `GetNCard = null` —— 不建常驻卡节点。
///
/// 牌进这里之后，`OnPlayWrapper` 收尾时看到 `Pile.Type != Play`，就不会再把它塞回弃牌堆 ——
/// 这是"交付后牌留在栏位里"能成立的原因。
/// </summary>
public sealed class CommandPile : CustomPile
{
    [CustomEnum(null)]
    public static PileType CommandPileType;

    public override bool NeedsCustomTransitionVisual => true;

    public CommandPile() : base(CommandPileType) { }

    public override bool CardShouldBeVisible(CardModel card) => false;

    /// <summary>牌飞向目标：**这张牌所在的那一格**（鹰/熊/狼各自飞向自己的槽；找不到才退回第一只野兽）。</summary>
    public override Vector2 GetTargetPosition(CardModel model, Vector2 size)
    {
        return CommandSlotBar.GetSlotGlobalPosition(model, model.Owner)
            ?? CommandSlotBar.GetSlotGlobalPosition(model.Owner)
            ?? size;
    }

    public override NCard? GetNCard(CardModel card) => null;
}
