using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;

namespace TrainerMod.Content.Cards;

// 设计稿尚未指定触发条件和升级效果。
public sealed class SnareTrap : TrainerCard
{
    public SnareTrap() : base(1, CardType.Skill, CardRarity.Basic, TargetType.AllEnemies) { }
    public override int MaxUpgradeLevel => 0;
    protected override string FallbackPortraitPath =>
        ImageHelper.GetImagePath("atlases/card_atlas.sprites/necrobinder/pull_aggro.tres");
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VulnerablePower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (Owner.Creature.CombatState is not { } combat) return;
        foreach (var enemy in combat.HittableEnemies.ToList())
            if (enemy.IsAlive)
                await PowerCmd.Apply<VulnerablePower>(choiceContext, enemy, 1m, Owner.Creature, this);
    }
}
