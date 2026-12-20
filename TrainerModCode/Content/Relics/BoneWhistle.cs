using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using TrainerMod.Content;
using TrainerMod.Content.Monsters;
using System.Collections.Generic;
using TrainerMod.Systems;

namespace TrainerMod.Content.Relics;

/// <summary>
/// 骨哨（初始遗物）：战斗开始时唤醒一只狼。
///
/// ⚠️ 稀有度必须是 <see cref="RelicRarity.Starter"/> —— Starter 不进任何奖励桶，
/// 只靠角色的 `StartingRelics` 显式挂载。
/// ⚠️ 归入**自己的**遗物池：旧代码把骨哨塞进亡灵契约师池，结果是玩亡灵契约师也会掉它。
/// </summary>
[Pool(typeof(TrainerRelicPool))]
public sealed class BoneWhistle : CustomRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    public override bool SpawnsPets => true;

    public override bool AddsPet => true;

    protected override string IconBaseName => "bone_flute";

    /// <summary>遗物描述提到「唤醒」与「狼」，两者都要 hover（狼的说明取自它身上的状态 power）。</summary>
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [TrainerHoverTips.Awaken, TrainerHoverTips.Wolf, TrainerHoverTips.Act];

    public override async Task BeforeCombatStart()
    {
        await BeastCommands.Awaken<WolfModel>(new ThrowingPlayerChoiceContext(), Owner);
    }
}
