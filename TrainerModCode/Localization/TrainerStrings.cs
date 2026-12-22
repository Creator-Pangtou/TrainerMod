using System;
using System.Collections.Generic;

namespace TrainerMod.Localization;

/// <summary>
/// 驯兽师的全部本地化文案。
///
/// ## 为什么还是代码内字典（而不是 localization/*.json）
/// 本模组是**纯 DLL、没有 pck**（`mod.json` 里 `has_pck:false`），没有资源根目录可以挂 json。
/// 引擎只有在 `res://&lt;modid&gt;/localization/...` 里才找得到表，所以：
///  · 现在：用 <see cref="Patches.TrainerLocInjector"/> 在 `LocManager.Initialize` / `SetLanguage`
///    之后把字典并进对应的表（能正确处理游戏内切语言）；
///  · 合编预检从这里生成临时 JSON 供分析器校验，运行时仍由注入器加载。
///
/// ## 键名规则
/// 模型 ID 前缀取自命名空间首段（`TrainerMod` → `TRAINERMOD-`），
/// 所以键 = `TRAINERMOD-&lt;类名转大写蛇形&gt;.&lt;字段&gt;`。
/// 合编保留 TrainerMod 命名空间与原有键。
/// </summary>
public static class TrainerStrings
{
    /// <summary>独立版与合编版共用的模型 ID 前缀。</summary>
    public const string Prefix = "TRAINERMOD-";

    public static readonly IReadOnlyDictionary<string, string> CardsZhs = new Dictionary<string, string>
    {
        [Prefix + "SELF_ORDER.prompt"] = "选中并确认可施加给自己，取消则直接打出。",
        [Prefix + "ASSAULT_TRAINER.title"] = "突击",
        [Prefix + "ASSAULT_TRAINER.description"] = "造成{Damage:diff()}点伤害2次。\n抽{IfUpgraded:show:2|1}张牌。",
        [Prefix + "MERCILESS_LASH.title"] = "无情鞭打",
        [Prefix + "MERCILESS_LASH.description"] = "造成{Damage:diff()}点伤害。\n随机一只野兽获得{IfUpgraded:show:2|1}点[gold]本能[/gold]。",
        [Prefix + "TRIPWIRE_HOOK.title"] = "绊线钩",
        [Prefix + "TRIPWIRE_HOOK.description"] = "造成{Damage:diff()}点伤害。\n随机[gold]触发[/gold]一张抽牌堆中的[gold]触发[/gold]牌。",
        [Prefix + "HASTE_TRAINER.title"] = "急速",
        [Prefix + "HASTE_TRAINER.description"] = "抽1张牌。\n[gold]触发[/gold]：一回合内每打出3张攻击牌。",
        [Prefix + "RUSH_TRAINER.title"] = "奔袭",
        [Prefix + "RUSH_TRAINER.description"] = "[gold]指令[/gold]。\n随机一只野兽获得1点[gold]本能[/gold]。\n抽{IfUpgraded:show:3|2}张牌。",
        [Prefix + "EXCITEMENT_TRAINER.title"] = "兴奋",
        [Prefix + "EXCITEMENT_TRAINER.description"] = "所有野兽获得1点[gold]力量[/gold]。\n[gold]触发[/gold]：野兽每[gold]行动[/gold]{IfUpgraded:show:2|3}次。",
        [Prefix + "SURVIVAL_TRAINER.title"] = "适者生存",
        [Prefix + "SURVIVAL_TRAINER.description"] = "牺牲一只野兽。\n其他野兽获得{IfUpgraded:show:3|2}点[gold]力量[/gold]和{IfUpgraded:show:3|2}点[gold]本能[/gold]。",
        [Prefix + "READY_TRAINER.title"] = "蓄势待发",
        [Prefix + "READY_TRAINER.description"] = "获得{Block:diff()}点[gold]格挡[/gold]。\n[gold]触发[/gold]：一回合内打出3张牌。",
        [Prefix + "FEED_BEASTS.title"] = "投喂",
        [Prefix + "FEED_BEASTS.description"] = "将{StrengthPower:diff()}点[gold]力量[/gold]随机分配到所有[gold]野兽[/gold]身上。",
        [Prefix + "TAKE_COVER_TRAINER.title"] = "藏身",
        [Prefix + "TAKE_COVER_TRAINER.description"] = "场上每有一个[gold]力量[/gold]不低于3点的单位，就获得{Block:diff()}点[gold]格挡[/gold]。",
        [Prefix + "SHARPEN_TRAINER.title"] = "磨利",
        [Prefix + "SHARPEN_TRAINER.description"] = "将2张[gold]连爪{IfUpgraded:show:+}[/gold]加入你的手牌。\n它们在本回合可以免费打出一次。",
        [Prefix + "STONE_TOSS.title"] = "投石",
        [Prefix + "STONE_TOSS.description"] = "每当你施加[gold]指令[/gold]时，对所有敌人造成{IfUpgraded:show:6|4}点伤害。",
        [Prefix + "FALL_BACK_TRAINER.title"] = "回防",
        [Prefix + "FALL_BACK_TRAINER.description"] = "获得{Block:diff()}点[gold]格挡[/gold]。\n选择一只野兽，它在本回合为你承受未被[gold]格挡[/gold]的伤害。",
        [Prefix + "SPECIAL_TRAINING.title"] = "特训",
        [Prefix + "SPECIAL_TRAINING.description"] = "选择一只野兽，在本场战斗中其[gold]行动[/gold]仅需2点[gold]本能[/gold]。",
        [Prefix + "REFLEX_TRAINER.title"] = "条件反射",
        [Prefix + "REFLEX_TRAINER.description"] = "每当你[gold]触发[/gold]一张牌时，随机一只野兽获得{IfUpgraded:show:3|2}点[gold]本能[/gold]。",
        [Prefix + "PRIMAL_FORM.title"] = "原始形态",
        [Prefix + "PRIMAL_FORM.description"] = "你变为野兽，获得一个带有随机[gold]指令[/gold]的[gold]指令[/gold]栏。\n你的回合结束时，获得{IfUpgraded:show:4|3}点[gold]本能[/gold]。",
        [Prefix + "INSTINCT.title"] = "本能",
        [Prefix + "INSTINCT.description"] = "每只野兽独立积累[gold]本能[/gold]，跨回合保留。\n有[gold]指令[/gold]时，每消耗3点[gold]本能[/gold][gold]行动[/gold]一次。\n无[gold]指令[/gold]时保留所有[gold]本能[/gold]。",
        [Prefix + "RECRUIT.prompt"] = "选择一只野兽",
        [Prefix + "TEAM.active"] = "上阵",
        [Prefix + "TEAM.prompt"] = "点击野兽切换上阵状态，选择1至3只后确认。",
        [Prefix + "DEATH_TRAP.title"] = "死亡陷阱",
        [Prefix + "DEATH_TRAP.description"] = "给予所有敌人{IfUpgraded:show:2|1}层[gold]易伤[/gold]和[gold]虚弱[/gold]。\n所有敌人失去10%当前生命值。\n[gold]触发[/gold]：敌人将要执行非攻击意图。",
        [Prefix + "BLAST_TRAP.title"] = "爆炸陷阱",
        [Prefix + "BLAST_TRAP.description"] = "对所有敌人造成{Damage:diff()}点伤害。\n[gold]触发[/gold]：敌人每造成2次攻击伤害。",
        [Prefix + "WOUNDED_BEAST.title"] = "负伤之兽",
        [Prefix + "WOUNDED_BEAST.description"] = "[gold]指令[/gold]。\n失去3点生命值，获得{StrengthPower:diff()}点[gold]力量[/gold]。",
        [Prefix + "SELF_BIND.title"] = "自缚",
        [Prefix + "SELF_BIND.description"] = "获得{Block:diff()}点[gold]格挡[/gold]。\n获得2层[gold]缠结[/gold]。",
        [Prefix + "SHARP_CLAW.title"] = "利爪",
        [Prefix + "SHARP_CLAW.description"] = "造成{Damage:diff()}点伤害2次。\n将一张[gold]连爪{IfUpgraded:show:+}[/gold]加入你的手牌。",
        [Prefix + "PURSUIT.title"] = "追猎",
        [Prefix + "PURSUIT.description"] = "{IfUpgraded:show:3|2}回合内，你的[gold]野兽[/gold]会优先以该敌人为目标，并使其受到的来自野兽的伤害提高50%。",
        [Prefix + "FORELIMB_TRAINING.title"] = "前肢强化",
        [Prefix + "FORELIMB_TRAINING.description"] = "本场战斗中，[gold]连爪[/gold]额外造成{IfUpgraded:show:2|1}次伤害。",
        [Prefix + "SURVEY_FIELD.title"] = "观察局势",
        [Prefix + "SURVEY_FIELD.description"] = "随机将一张{IfUpgraded:show:已升级的}[gold]指令[/gold]牌加入你的手牌。\n[gold]触发[/gold]：回合开始时，存在空的[gold]指令[/gold]栏。",
        [Prefix + "SWIFT_ORDERS.title"] = "雷厉风行",
        [Prefix + "SWIFT_ORDERS.description"] = "你每回合第一次施加[gold]指令[/gold]时，该野兽获得{IfUpgraded:show:4|3}点[gold]本能[/gold]。",
        [Prefix + "ICE_TRAP.title"] = "冰冻陷阱",
        [Prefix + "ICE_TRAP.description"] = "所有敌人在本回合失去{IfUpgraded:show:4|3}点[gold]力量[/gold]。\n[gold]触发[/gold]：敌人将要执行多段攻击意图。",
        [Prefix + "SPUR_BEAST.title"] = "鞭策",
        [Prefix + "SPUR_BEAST.description"] = "使一个友方[gold]野兽[/gold]失去3点生命值并使其获得{DexterityPower:diff()}点[gold]敏捷[/gold]。",
        [Prefix + "BLOODTHIRST_TRAINER.title"] = "渴血",
        [Prefix + "BLOODTHIRST_TRAINER.description"] = "1回合内，每当有单位失去生命值时，随机友方单位获得1点[gold]力量[/gold]。",
        [Prefix + "RESERVE_FOOD.title"] = "备用食物",
        [Prefix + "RESERVE_FOOD.description"] = "获得{Energy:energyIcons()}。\n[gold]触发[/gold]：耗尽能量。",
        [Prefix + "WATCH_FIRE.title"] = "隔岸观火",
        [Prefix + "WATCH_FIRE.description"] = "每当有单位失去生命值时，你获得1点[gold]格挡[/gold]。",
        [Prefix + "CHAIN_TRAP.title"] = "连环陷阱",
        [Prefix + "CHAIN_TRAP.description"] = "造成{Damage:diff()}点伤害。\n获得{Block:diff()}点[gold]格挡[/gold]。\n洗牌时，这张牌会留在弃牌堆中。\n[gold]触发[/gold]：每[gold]触发[/gold]2次非连环陷阱的牌。",
        [Prefix + "COUNTERMEASURE.title"] = "反制",
        [Prefix + "COUNTERMEASURE.description"] = "所有敌人失去等同于其攻击意图伤害的生命值。",
        [Prefix + "PRIMAL_WILDNESS.title"] = "原始野性",
        [Prefix + "PRIMAL_WILDNESS.description"] = "本场战斗中，[gold]耗能[/gold]为1的攻击牌耗能变为0。",
        [Prefix + "WOLF_CHOICE.title"] = "狼",
        [Prefix + "WOLF_CHOICE.description"] = "初始野兽。\n20血。\n你的回合结束时，获得3点[gold]本能[/gold]。",
        [Prefix + "RAT_CHOICE.title"] = "鼠",
        [Prefix + "RAT_CHOICE.description"] = "普通野兽。\n10血。\n你的回合结束时，获得等同于当前回合数的[gold]本能[/gold]。\n你的回合开始时，失去1点生命值。",
        [Prefix + "TURTLE_CHOICE.title"] = "龟",
        [Prefix + "TURTLE_CHOICE.description"] = "普通野兽。\n16血。\n在你的偶数回合结束时，获得3点[gold]本能[/gold]。\n[gold]行动[/gold]时，所有友方单位获得1点[gold]敏捷[/gold]。",
        [Prefix + "RABBIT_CHOICE.title"] = "兔",
        [Prefix + "RABBIT_CHOICE.description"] = "普通野兽。\n8血。\n每抽2张牌，获得1点[gold]本能[/gold]。",
        [Prefix + "HAWK_CHOICE.title"] = "鹰",
        [Prefix + "HAWK_CHOICE.description"] = "罕见野兽。\n15血。\n每当你[gold]触发[/gold]一张牌时，获得3点[gold]本能[/gold]。\n[gold]指令[/gold]额外拥有[gold]重放[/gold]1和[gold]消耗[/gold]。",
        [Prefix + "STITCHED_CHOICE.title"] = "缝合兽",
        [Prefix + "STITCHED_CHOICE.description"] = "罕见野兽。\n15血。\n每当你生成一张牌时，获得2点[gold]本能[/gold]。\n[gold]行动[/gold]后，将仍在栏中的[gold]指令[/gold][gold]变化[/gold]为另一张随机[gold]指令[/gold]。",
        [Prefix + "FOX_CHOICE.title"] = "狐",
        [Prefix + "FOX_CHOICE.description"] = "罕见野兽。\n12血。\n每当你施加[gold]指令[/gold]时，获得2点[gold]本能[/gold]。",
        [Prefix + "BEAR_CHOICE.title"] = "熊",
        [Prefix + "BEAR_CHOICE.description"] = "稀有野兽。\n25血。\n[gold]为你而死[/gold]。\n每当受到攻击伤害时，获得3点[gold]本能[/gold]。",
        [Prefix + "LION_CHOICE.title"] = "狮子",
        [Prefix + "LION_CHOICE.description"] = "稀有野兽。\n20血。\n每当你的其他野兽[gold]行动[/gold]后，获得2点[gold]本能[/gold]。",
        [Prefix + "ELEPHANT_CHOICE.title"] = "象",
        [Prefix + "ELEPHANT_CHOICE.description"] = "稀有野兽。\n30血。\n你每消耗1点能量，获得1点[gold]本能[/gold]。",
        [Prefix + "BEASTS.title"] = "野兽",
        [Prefix + "BEASTS.description"] = "骨哨在战斗开始时唤醒上阵野兽。\n每只野兽拥有一个[gold]指令[/gold]栏，靠[gold]本能[/gold][gold]行动[/gold]。",
        [Prefix + "WAKE.title"] = "唤醒",
        [Prefix + "WAKE.description"] = "没有同种野兽时，召唤一只野兽。",
        [Prefix + "ACT.title"] = "行动",
        [Prefix + "ACT.description"] = "野兽消耗[gold]本能[/gold]执行当前[gold]指令[/gold]。\n[gold]重放[/gold]不额外消耗[gold]本能[/gold]。\n执行和[gold]重放[/gold]均不算出牌。",

        [Prefix + "SLOT_EMPTY.title"] = "指令栏位",
        [Prefix + "SLOT_EMPTY.description"] = "花费能量将指令牌拖入以指令野兽。\n替换时，旧指令回到手牌，该野兽获得1点[gold]本能[/gold]。",

        //多栏位野兽（熊）全满时的选牌提示
        [Prefix + "DELIVER_REPLACE.prompt"] = "选择一个指令替换",

        [Prefix + "STRIKE_TRAINER.title"] = "打击",
        [Prefix + "STRIKE_TRAINER.description"] = "造成{Damage:diff()}点伤害。",

        [Prefix + "DEFEND_TRAINER.title"] = "防御",
        [Prefix + "DEFEND_TRAINER.description"] = "获得{Block:diff()}点[gold]格挡[/gold]。",

        [Prefix + "SNARE_TRAP.title"] = "诱捕陷阱",
        [Prefix + "SNARE_TRAP.description"] = "给予{IfUpgraded:show:所有}敌人1层[gold]易伤[/gold]。\n[gold]触发[/gold]：敌人将要执行非攻击意图。",

        [Prefix + "BLOOD_RITE.title"] = "血祭",
        [Prefix + "BLOOD_RITE.description"] = "使任意目标失去一半当前生命值，并使其获得3点[gold]力量[/gold]和[gold]敏捷[/gold]。",

        [Prefix + "REND_TRAINER.title"] = "撕扯",
        [Prefix + "REND_TRAINER.description"] = "[gold]指令[/gold]。\n造成{Damage:diff()}点伤害。\n给予1层[gold]易伤[/gold]。",
        [Prefix + "RECKLESS_CHARGE_TRAINER.title"] = "舍身冲撞",
        [Prefix + "RECKLESS_CHARGE_TRAINER.description"] = "[gold]指令[/gold]。\n失去2点生命值，造成{Damage:diff()}点伤害。",
        [Prefix + "TOUGH_HIDE_TRAINER.title"] = "坚韧皮肤",
        [Prefix + "TOUGH_HIDE_TRAINER.description"] = "[gold]指令[/gold]。\n获得{Block:diff()}点[gold]格挡[/gold]。\n被野兽执行时，额外获得{Bonus:diff()}点[gold]格挡[/gold]。",
        [Prefix + "HANDS_ON_TRAINER.title"] = "亲自出马",
        [Prefix + "HANDS_ON_TRAINER.description"] = "每当你主动打出[gold]指令[/gold]牌或[gold]触发[/gold]牌时，获得{Amount:diff()}点[gold]格挡[/gold]。",
        [Prefix + "AMBUSH_TRAINER.title"] = "连爪",
        [Prefix + "AMBUSH_TRAINER.description"] = "[gold]指令[/gold]。\n造成{Damage:diff()}点伤害{Hits:diff()}次。",

        [Prefix + "GUARD_MASTER.title"] = "护主",
        [Prefix + "GUARD_MASTER.description"] = "[gold]指令[/gold]。\n获得{Block:diff()}点[gold]格挡[/gold]。",

        [Prefix + "BEAST_WITHIN.title"] = "兽性",
        [Prefix + "BEAST_WITHIN.description"] = "[gold]指令[/gold]。\n获得{StrengthPower:diff()}点[gold]力量[/gold]。\n获得{DexterityPower:diff()}点[gold]敏捷[/gold]。",

        [Prefix + "ADVANCE.title"] = "推进",
        [Prefix + "ADVANCE.description"] = "你的所有野兽获得3点[gold]本能[/gold]。",

        [Prefix + "EMERGENCY_EVASION.title"] = "紧急避险",
        [Prefix + "EMERGENCY_EVASION.description"] = "获得{BufferPower:diff()}层[gold]缓冲[/gold]。\n[gold]触发[/gold]：你将要受到单次不低于{Threshold:diff()}点的攻击伤害。",

        [Prefix + "ALL_OUT_ATTACK.title"] = "全体进攻",
        [Prefix + "ALL_OUT_ATTACK.description"] = "[gold]指令[/gold]。\n驯兽师获得{Energy:energyIcons()}。\n所有友方单位在本回合获得{StrengthPower:diff()}点[gold]力量[/gold]。",
    };

    public static readonly IReadOnlyDictionary<string, string> CardsEng = new Dictionary<string, string>
    {
        [Prefix + "SELF_ORDER.prompt"] = "Select and confirm to assign to yourself. Cancel to play directly.",
        [Prefix + "ASSAULT_TRAINER.title"] = "Assault",
        [Prefix + "ASSAULT_TRAINER.description"] = "Deal {Damage:diff()} damage twice.\nDraw {IfUpgraded:show:2 cards|1 card}.",
        [Prefix + "MERCILESS_LASH.title"] = "Merciless Lash",
        [Prefix + "MERCILESS_LASH.description"] = "Deal {Damage:diff()} damage.\nA random beast gains {IfUpgraded:show:2|1} [gold]Instinct[/gold].",
        [Prefix + "TRIPWIRE_HOOK.title"] = "Tripwire Hook",
        [Prefix + "TRIPWIRE_HOOK.description"] = "Deal {Damage:diff()} damage.\n[gold]Trigger[/gold] a random [gold]Trigger[/gold] card in your Draw Pile.",
        [Prefix + "HASTE_TRAINER.title"] = "Haste",
        [Prefix + "HASTE_TRAINER.description"] = "Draw 1 card.\n[gold]Trigger[/gold]: Every 3 Attacks played in a turn.",
        [Prefix + "RUSH_TRAINER.title"] = "Rush",
        [Prefix + "RUSH_TRAINER.description"] = "[gold]Command[/gold].\nA random beast gains 1 [gold]Instinct[/gold].\nDraw {IfUpgraded:show:3|2} cards.",
        [Prefix + "EXCITEMENT_TRAINER.title"] = "Excitement",
        [Prefix + "EXCITEMENT_TRAINER.description"] = "All your beasts gain 1 [gold]Strength[/gold].\n[gold]Trigger[/gold]: Every {IfUpgraded:show:2|3} beast actions.",
        [Prefix + "SURVIVAL_TRAINER.title"] = "Survival of the Fittest",
        [Prefix + "SURVIVAL_TRAINER.description"] = "Sacrifice a beast.\nYour other beasts gain {IfUpgraded:show:3|2} [gold]Strength[/gold] and {IfUpgraded:show:3|2} [gold]Instinct[/gold].",
        [Prefix + "READY_TRAINER.title"] = "Poised",
        [Prefix + "READY_TRAINER.description"] = "Gain {Block:diff()} [gold]Block[/gold].\n[gold]Trigger[/gold]: Play 3 cards in a turn.",
        [Prefix + "FEED_BEASTS.title"] = "Feed the Pack",
        [Prefix + "FEED_BEASTS.description"] = "Distribute {StrengthPower:diff()} [gold]Strength[/gold] randomly among your [gold]Beasts[/gold].",
        [Prefix + "TAKE_COVER_TRAINER.title"] = "Take Cover",
        [Prefix + "TAKE_COVER_TRAINER.description"] = "For each creature with at least 3 [gold]Strength[/gold], gain {Block:diff()} [gold]Block[/gold].",
        [Prefix + "SHARPEN_TRAINER.title"] = "Sharpen",
        [Prefix + "SHARPEN_TRAINER.description"] = "Add 2 [gold]Claw Flurry{IfUpgraded:show:+}[/gold] cards to your Hand.\nEach is free once this turn.",
        [Prefix + "STONE_TOSS.title"] = "Stone Toss",
        [Prefix + "STONE_TOSS.description"] = "Whenever you assign a [gold]Command[/gold], deal {IfUpgraded:show:6|4} damage to ALL enemies.",
        [Prefix + "FALL_BACK_TRAINER.title"] = "Fall Back",
        [Prefix + "FALL_BACK_TRAINER.description"] = "Gain {Block:diff()} [gold]Block[/gold].\nChoose a beast to take your unblocked damage this turn.",
        [Prefix + "SPECIAL_TRAINING.title"] = "Special Training",
        [Prefix + "SPECIAL_TRAINING.description"] = "Choose a beast.\nIt needs only 2 [gold]Instinct[/gold] to act this combat.",
        [Prefix + "REFLEX_TRAINER.title"] = "Conditioned Reflex",
        [Prefix + "REFLEX_TRAINER.description"] = "Whenever you [gold]trigger[/gold] a card, a random beast gains {IfUpgraded:show:3|2} [gold]Instinct[/gold].",
        [Prefix + "PRIMAL_FORM.title"] = "Primal Form",
        [Prefix + "PRIMAL_FORM.description"] = "Become a beast with a random [gold]Command[/gold].\nGain {IfUpgraded:show:4|3} [gold]Instinct[/gold] at the end of your turn.",
        [Prefix + "INSTINCT.title"] = "Instinct",
        [Prefix + "INSTINCT.description"] = "Each beast keeps its own [gold]Instinct[/gold] across turns.\nWith a [gold]Command[/gold], spend 3 [gold]Instinct[/gold] per action.\nWithout one, keep all [gold]Instinct[/gold].",
        [Prefix + "RECRUIT.prompt"] = "Choose a Beast",
        [Prefix + "TEAM.active"] = "Active",
        [Prefix + "TEAM.prompt"] = "Click beasts to toggle them. Confirm a team of 1 to 3.",
        [Prefix + "DEATH_TRAP.title"] = "Death Trap",
        [Prefix + "DEATH_TRAP.description"] = "Apply {IfUpgraded:show:2|1} [gold]Vulnerable[/gold] and [gold]Weak[/gold] to ALL enemies.\nThey lose 10% of their current HP.\n[gold]Trigger[/gold]: An enemy is about to use a non-attack intent.",
        [Prefix + "BLAST_TRAP.title"] = "Blast Trap",
        [Prefix + "BLAST_TRAP.description"] = "Deal {Damage:diff()} damage to ALL enemies.\n[gold]Trigger[/gold]: Every 2 times enemies deal attack damage.",
        [Prefix + "WOUNDED_BEAST.title"] = "Wounded Beast",
        [Prefix + "WOUNDED_BEAST.description"] = "[gold]Command[/gold].\nLose 3 HP.\nGain {StrengthPower:diff()} [gold]Strength[/gold].",
        [Prefix + "SELF_BIND.title"] = "Self-Bind",
        [Prefix + "SELF_BIND.description"] = "Gain {Block:diff()} [gold]Block[/gold] and 2 [gold]Tangled[/gold].",
        [Prefix + "SHARP_CLAW.title"] = "Sharp Claw",
        [Prefix + "SHARP_CLAW.description"] = "Deal {Damage:diff()} damage twice.\nAdd a [gold]Claw Flurry{IfUpgraded:show:+}[/gold] to your Hand.",
        [Prefix + "PURSUIT.title"] = "Pursuit",
        [Prefix + "PURSUIT.description"] = "For {IfUpgraded:show:3|2} turns, your [gold]beasts[/gold] prioritize this enemy and deal 50% more attack damage to it.",
        [Prefix + "FORELIMB_TRAINING.title"] = "Forelimb Training",
        [Prefix + "FORELIMB_TRAINING.description"] = "[gold]Claw Flurry[/gold] hits {IfUpgraded:show:2|1} additional time(s) this combat.",
        [Prefix + "REND_TRAINER.title"] = "Rend",
        [Prefix + "REND_TRAINER.description"] = "[gold]Command[/gold].\nDeal {Damage:diff()} damage.\nApply 1 [gold]Vulnerable[/gold].",
        [Prefix + "RECKLESS_CHARGE_TRAINER.title"] = "Reckless Charge",
        [Prefix + "RECKLESS_CHARGE_TRAINER.description"] = "[gold]Command[/gold].\nLose 2 HP.\nDeal {Damage:diff()} damage.",
        [Prefix + "TOUGH_HIDE_TRAINER.title"] = "Tough Hide",
        [Prefix + "TOUGH_HIDE_TRAINER.description"] = "[gold]Command[/gold].\nGain {Block:diff()} [gold]Block[/gold].\nIf executed by a beast, gain {Bonus:diff()} additional [gold]Block[/gold].",
        [Prefix + "HANDS_ON_TRAINER.title"] = "Hands On",
        [Prefix + "HANDS_ON_TRAINER.description"] = "Whenever you manually play a [gold]Command[/gold] or [gold]Trigger[/gold] card, gain {Amount:diff()} [gold]Block[/gold].",
        [Prefix + "SURVEY_FIELD.title"] = "Survey the Field",
        [Prefix + "SURVEY_FIELD.description"] = "Add a random {IfUpgraded:show:upgraded }[gold]Command[/gold] to your Hand.\n[gold]Trigger[/gold]: At the start of your turn, if a [gold]Command[/gold] slot is empty.",
        [Prefix + "SWIFT_ORDERS.title"] = "Swift Orders",
        [Prefix + "SWIFT_ORDERS.description"] = "The first time you assign a [gold]Command[/gold] each turn, that beast gains {IfUpgraded:show:4|3} [gold]Instinct[/gold].",
        [Prefix + "ICE_TRAP.title"] = "Ice Trap",
        [Prefix + "ICE_TRAP.description"] = "ALL enemies lose {IfUpgraded:show:4|3} [gold]Strength[/gold] this turn.\n[gold]Trigger[/gold]: An enemy is about to perform a multi-hit attack.",
        [Prefix + "SPUR_BEAST.title"] = "Spur",
        [Prefix + "SPUR_BEAST.description"] = "A friendly [gold]beast[/gold] loses 3 HP and gains {DexterityPower:diff()} [gold]Dexterity[/gold].",
        [Prefix + "BLOODTHIRST_TRAINER.title"] = "Bloodthirst",
        [Prefix + "BLOODTHIRST_TRAINER.description"] = "For 1 round, whenever a creature loses HP, a random ally gains 1 [gold]Strength[/gold].",
        [Prefix + "RESERVE_FOOD.title"] = "Emergency Rations",
        [Prefix + "RESERVE_FOOD.description"] = "Gain {Energy:energyIcons()}.\n[gold]Trigger[/gold]: Spend your last Energy.",
        [Prefix + "WATCH_FIRE.title"] = "Safe Distance",
        [Prefix + "WATCH_FIRE.description"] = "Whenever a creature loses HP, gain 1 [gold]Block[/gold].",
        [Prefix + "CHAIN_TRAP.title"] = "Chain Trap",
        [Prefix + "CHAIN_TRAP.description"] = "Deal {Damage:diff()} damage.\nGain {Block:diff()} [gold]Block[/gold].\nStay in the Discard Pile when shuffled.\n[gold]Trigger[/gold]: Every 2 triggers of cards other than Chain Trap.",
        [Prefix + "COUNTERMEASURE.title"] = "Countermeasure",
        [Prefix + "COUNTERMEASURE.description"] = "ALL enemies lose HP equal to their intended attack damage.",
        [Prefix + "PRIMAL_WILDNESS.title"] = "Primal Wildness",
        [Prefix + "PRIMAL_WILDNESS.description"] = "Attacks with a base [gold]cost[/gold] of 1 have a base cost of 0 this combat.",
        [Prefix + "WOLF_CHOICE.title"] = "Wolf",
        [Prefix + "WOLF_CHOICE.description"] = "Starter beast.\n20 HP.\nGain 3 [gold]Instinct[/gold] at the end of your turn.",
        [Prefix + "RAT_CHOICE.title"] = "Rat",
        [Prefix + "RAT_CHOICE.description"] = "Common beast.\n10 HP.\nAt turn end, gain [gold]Instinct[/gold] equal to the round number.\nLose 1 HP at turn start.",
        [Prefix + "TURTLE_CHOICE.title"] = "Turtle",
        [Prefix + "TURTLE_CHOICE.description"] = "Common beast.\n16 HP.\nGain 3 [gold]Instinct[/gold] at the end of even turns.\nWhen acting, grant all allies 1 [gold]Dexterity[/gold].",
        [Prefix + "RABBIT_CHOICE.title"] = "Rabbit",
        [Prefix + "RABBIT_CHOICE.description"] = "Common beast.\n8 HP.\nGain 1 [gold]Instinct[/gold] for every 2 cards you draw.",
        [Prefix + "HAWK_CHOICE.title"] = "Hawk",
        [Prefix + "HAWK_CHOICE.description"] = "Uncommon beast.\n15 HP.\nGain 3 [gold]Instinct[/gold] whenever you [gold]trigger[/gold] a card.\nCommands gain [gold]Replay[/gold] 1 and [gold]Exhaust[/gold].",
        [Prefix + "STITCHED_CHOICE.title"] = "Patchwork Beast",
        [Prefix + "STITCHED_CHOICE.description"] = "Uncommon beast.\n15 HP.\nGain 2 [gold]Instinct[/gold] whenever you generate a card.\nAfter acting, transform the remaining [gold]Command[/gold] into a different random [gold]Command[/gold].",
        [Prefix + "FOX_CHOICE.title"] = "Fox",
        [Prefix + "FOX_CHOICE.description"] = "Uncommon beast.\n12 HP.\nGain 2 [gold]Instinct[/gold] whenever you assign a [gold]Command[/gold].",
        [Prefix + "BEAR_CHOICE.title"] = "Bear",
        [Prefix + "BEAR_CHOICE.description"] = "Rare beast.\n25 HP.\n[gold]Die for You[/gold].\nGain 3 [gold]Instinct[/gold] whenever you lose HP to an attack.",
        [Prefix + "LION_CHOICE.title"] = "Lion",
        [Prefix + "LION_CHOICE.description"] = "Rare beast.\n20 HP.\nGain 2 [gold]Instinct[/gold] whenever another of your beasts acts.",
        [Prefix + "ELEPHANT_CHOICE.title"] = "Elephant",
        [Prefix + "ELEPHANT_CHOICE.description"] = "Rare beast.\n30 HP.\nGain 1 [gold]Instinct[/gold] for each Energy you spend.",
        [Prefix + "BEASTS.title"] = "Beasts",
        [Prefix + "BEASTS.description"] = "Each active beast awakens with one [gold]Command[/gold] slot and acts by spending [gold]Instinct[/gold].",
        [Prefix + "WAKE.title"] = "Awaken",
        [Prefix + "WAKE.description"] = "Summon a beast if you have none of that kind.",
        [Prefix + "ACT.title"] = "Act",
        [Prefix + "ACT.description"] = "Spend [gold]Instinct[/gold] to execute the current [gold]Command[/gold].\nReplays cost no extra [gold]Instinct[/gold].\nNeither counts as playing a card.",

        [Prefix + "SLOT_EMPTY.title"] = "Command Slot",
        [Prefix + "SLOT_EMPTY.description"] = "Spend Energy to drag a Command card here and command the beast.\nReplacing a Command returns it to your Hand and gives this beast 1 [gold]Instinct[/gold].",

        [Prefix + "DELIVER_REPLACE.prompt"] = "Choose a Command to replace",

        [Prefix + "STRIKE_TRAINER.title"] = "Strike",
        [Prefix + "STRIKE_TRAINER.description"] = "Deal {Damage:diff()} damage.",

        [Prefix + "DEFEND_TRAINER.title"] = "Defend",
        [Prefix + "DEFEND_TRAINER.description"] = "Gain {Block:diff()} [gold]Block[/gold].",

        [Prefix + "SNARE_TRAP.title"] = "Snare Trap",
        [Prefix + "SNARE_TRAP.description"] = "Apply 1 [gold]Vulnerable[/gold] to {IfUpgraded:show:ALL enemies|an enemy}.\n[gold]Trigger[/gold]: An enemy is about to use a non-attack intent.",

        [Prefix + "BLOOD_RITE.title"] = "Blood Rite",
        [Prefix + "BLOOD_RITE.description"] = "Any target loses half its current HP and gains 3 [gold]Strength[/gold] and 3 [gold]Dexterity[/gold].",

        [Prefix + "AMBUSH_TRAINER.title"] = "Claw Flurry",
        [Prefix + "AMBUSH_TRAINER.description"] = "[gold]Command[/gold].\nDeal {Damage:diff()} damage {Hits:diff()} times.",

        [Prefix + "GUARD_MASTER.title"] = "Guard Master",
        [Prefix + "GUARD_MASTER.description"] = "[gold]Command[/gold].\nThe Trainer gains {Block:diff()} [gold]Block[/gold].",

        [Prefix + "BEAST_WITHIN.title"] = "Beast Within",
        [Prefix + "BEAST_WITHIN.description"] = "[gold]Command[/gold].\nGain {StrengthPower:diff()} [gold]Strength[/gold].\nGain {DexterityPower:diff()} [gold]Dexterity[/gold].",

        [Prefix + "ADVANCE.title"] = "Advance",
        [Prefix + "ADVANCE.description"] = "All your beasts gain 3 [gold]Instinct[/gold].",

        [Prefix + "EMERGENCY_EVASION.title"] = "Emergency Evasion",
        [Prefix + "EMERGENCY_EVASION.description"] = "Gain {BufferPower:diff()} [gold]Buffer[/gold].\n[gold]Trigger[/gold]: An incoming attack would deal at least {Threshold:diff()} damage in a single hit before [gold]Block[/gold].",

        [Prefix + "ALL_OUT_ATTACK.title"] = "All-Out Attack",
        [Prefix + "ALL_OUT_ATTACK.description"] = "[gold]Command[/gold].\nThe Trainer gains {Energy:energyIcons()}.\nAll allies gain {StrengthPower:diff()} [gold]Strength[/gold] this turn.",
    };

    public static readonly IReadOnlyDictionary<string, string> RelicsZhs = new Dictionary<string, string>
    {
        [Prefix + "BONE_WHISTLE.title"] = "骨哨",
        [Prefix + "BONE_WHISTLE.description"] = "战斗开始时，[gold]唤醒[/gold]你的野兽军团。你可以在休息处管理你的军团。",
        [Prefix + "BONE_WHISTLE.flavor"] = "用兽骨削成的哨子。吹响它，同行的野兽就会应声而来。",
    };

    public static readonly IReadOnlyDictionary<string, string> RelicsEng = new Dictionary<string, string>
    {
        [Prefix + "BONE_WHISTLE.title"] = "Bone Whistle",
        [Prefix + "BONE_WHISTLE.description"] = "At combat start, awaken your active beasts. Manage your team at Rest Sites.",
        [Prefix + "BONE_WHISTLE.flavor"] = "A whistle carved from bone. Blow it and your beast answers.",
    };

    public static readonly IReadOnlyDictionary<string, string> CharactersZhs = new Dictionary<string, string>
    {
        [Prefix + "TRAINER.title"] = "驯兽师",
        [Prefix + "TRAINER.goldMonologue"] = "这些钱够给大伙儿买顿肉了。",
        [Prefix + "TRAINER.aromaPrinciple"] = "她的斗篷上沾着松脂和湿兽毛的气味。",
        [Prefix + "TRAINER.banter.alive.endTurnPing"] = "快点，狼都等急了！",
        [Prefix + "TRAINER.banter.dead.endTurnPing"] = "只有狼在低声呜咽。",
        [Prefix + "TRAINER.titleObject"] = "驯兽师",
        [Prefix + "TRAINER.description"] = "与野兽同行的猎人。\n永无休止地追寻，捕猎，驯服他的目标。",
        [Prefix + "TRAINER.pronounObject"] = "她",
        [Prefix + "TRAINER.possessiveAdjective"] = "她的",
        [Prefix + "TRAINER.pronounPossessive"] = "她的",
        [Prefix + "TRAINER.pronounSubject"] = "她",
        [Prefix + "TRAINER.cardsModifierTitle"] = "驯兽技艺",
        [Prefix + "TRAINER.cardsModifierDescription"] = "可以指挥野兽的卡牌。",
        [Prefix + "TRAINER.eventDeathPrevention"] = "不……我还没把哨子交给它。",
        [Prefix + "TRAINER.unlockText"] = "默认解锁。",
    };

    public static readonly IReadOnlyDictionary<string, string> CharactersEng = new Dictionary<string, string>
    {
        [Prefix + "TRAINER.title"] = "Trainer",
        [Prefix + "TRAINER.goldMonologue"] = "Enough to buy meat for the whole pack.",
        [Prefix + "TRAINER.aromaPrinciple"] = "Her cloak smells of pine sap and wet fur.",
        [Prefix + "TRAINER.banter.alive.endTurnPing"] = "Hurry up! Even the wolf is getting restless.",
        [Prefix + "TRAINER.banter.dead.endTurnPing"] = "Only the wolf whimpers.",
        [Prefix + "TRAINER.titleObject"] = "Trainer",
        [Prefix + "TRAINER.description"] = "A hunter who fights alongside beasts. She hands Command cards to her beasts and lets them act in her stead.",
        [Prefix + "TRAINER.pronounObject"] = "her",
        [Prefix + "TRAINER.possessiveAdjective"] = "her",
        [Prefix + "TRAINER.pronounPossessive"] = "hers",
        [Prefix + "TRAINER.pronounSubject"] = "she",
        [Prefix + "TRAINER.cardsModifierTitle"] = "Beast Handling",
        [Prefix + "TRAINER.cardsModifierDescription"] = "Cards that can command a beast.",
        [Prefix + "TRAINER.eventDeathPrevention"] = "Not yet... I still have to hand her the whistle.",
        [Prefix + "TRAINER.unlockText"] = "Unlocked by default.",
    };

    public static readonly IReadOnlyDictionary<string, string> MonstersZhs = new Dictionary<string, string>
    {
        [Prefix + "RAT_MODEL.name"] = "鼠",
        [Prefix + "TURTLE_MODEL.name"] = "龟",
        [Prefix + "RABBIT_MODEL.name"] = "兔",
        [Prefix + "STITCHED_MODEL.name"] = "缝合兽",
        [Prefix + "FOX_MODEL.name"] = "狐",
        [Prefix + "LION_MODEL.name"] = "狮子",
        [Prefix + "ELEPHANT_MODEL.name"] = "象",
        [Prefix + "WOLF_MODEL.name"] = "狼",
        [Prefix + "HAWK_MODEL.name"] = "鹰",
        [Prefix + "BEAR_MODEL.name"] = "熊",
    };

    public static readonly IReadOnlyDictionary<string, string> MonstersEng = new Dictionary<string, string>
    {
        [Prefix + "RAT_MODEL.name"] = "Rat",
        [Prefix + "TURTLE_MODEL.name"] = "Turtle",
        [Prefix + "RABBIT_MODEL.name"] = "Rabbit",
        [Prefix + "STITCHED_MODEL.name"] = "Patchwork Beast",
        [Prefix + "FOX_MODEL.name"] = "Fox",
        [Prefix + "LION_MODEL.name"] = "Lion",
        [Prefix + "ELEPHANT_MODEL.name"] = "Elephant",
        [Prefix + "WOLF_MODEL.name"] = "Wolf",
        [Prefix + "HAWK_MODEL.name"] = "Hawk",
        [Prefix + "BEAR_MODEL.name"] = "Bear",
    };

    public static readonly IReadOnlyDictionary<string, string> PowersZhs = new Dictionary<string, string>
    {
        [Prefix + "HANDS_ON_TRAINER_POWER.title"] = "亲自出马",
        [Prefix + "HANDS_ON_TRAINER_POWER.description"] = "每当你主动打出[gold]指令[/gold]牌或[gold]触发[/gold]牌时，获得{Amount}点[gold]格挡[/gold]。",
        [Prefix + "HANDS_ON_TRAINER_POWER.smartDescription"] = "每当你主动打出[gold]指令[/gold]牌或[gold]触发[/gold]牌时，获得{Amount}点[gold]格挡[/gold]。",
        [Prefix + "STONE_TOSS_POWER.title"] = "投石",
        [Prefix + "STONE_TOSS_POWER.description"] = "每当你施加[gold]指令[/gold]时，对所有敌人造成{Amount}点伤害。",
        [Prefix + "STONE_TOSS_POWER.smartDescription"] = "每当你施加[gold]指令[/gold]时，对所有敌人造成{Amount}点伤害。",
        [Prefix + "FALL_BACK_TRAINER_POWER.title"] = "回防",
        [Prefix + "FALL_BACK_TRAINER_POWER.description"] = "本回合由选定的野兽为你承受未被[gold]格挡[/gold]的伤害。",
        [Prefix + "FALL_BACK_TRAINER_POWER.smartDescription"] = "本回合由选定的野兽为你承受未被[gold]格挡[/gold]的伤害。",
        [Prefix + "REFLEX_TRAINER_POWER.title"] = "条件反射",
        [Prefix + "REFLEX_TRAINER_POWER.description"] = "每当你[gold]触发[/gold]一张牌时，随机一只野兽获得{Amount}点[gold]本能[/gold]。",
        [Prefix + "REFLEX_TRAINER_POWER.smartDescription"] = "每当你[gold]触发[/gold]一张牌时，随机一只野兽获得{Amount}点[gold]本能[/gold]。",
        [Prefix + "PRIMAL_FORM_POWER.title"] = "原始形态",
        [Prefix + "PRIMAL_FORM_POWER.description"] = "你是野兽。你的回合结束时，获得{Amount}点[gold]本能[/gold]。",
        [Prefix + "PRIMAL_FORM_POWER.smartDescription"] = "你是野兽。你的回合结束时，获得{Amount}点[gold]本能[/gold]。",
        [Prefix + "PURSUIT_POWER.title"] = "追猎",
        [Prefix + "PURSUIT_POWER.description"] = "受到标记者野兽的攻击伤害提高50%，持续{Amount}回合。",
        [Prefix + "PURSUIT_POWER.smartDescription"] = "受到标记者野兽的攻击伤害提高50%，持续{Amount}回合。",
        [Prefix + "FORELIMB_POWER.title"] = "前肢强化",
        [Prefix + "FORELIMB_POWER.description"] = "[gold]连爪[/gold]额外造成{Amount}次伤害。",
        [Prefix + "FORELIMB_POWER.smartDescription"] = "[gold]连爪[/gold]额外造成{Amount}次伤害。",
        [Prefix + "SWIFT_ORDERS_POWER.title"] = "雷厉风行",
        [Prefix + "SWIFT_ORDERS_POWER.description"] = "每回合第一次施加[gold]指令[/gold]时，该野兽获得{Amount}点[gold]本能[/gold]。",
        [Prefix + "SWIFT_ORDERS_POWER.smartDescription"] = "每回合第一次施加[gold]指令[/gold]时，该野兽获得{Amount}点[gold]本能[/gold]。",
        [Prefix + "BLOODTHIRST_TRAINER_POWER.title"] = "渴血",
        [Prefix + "BLOODTHIRST_TRAINER_POWER.description"] = "直到你的下回合开始，每当有单位失去生命值，随机友方单位获得1点力量，重复{Amount}次。",
        [Prefix + "BLOODTHIRST_TRAINER_POWER.smartDescription"] = "直到你的下回合开始，每当有单位失去生命值，随机友方单位获得1点力量，重复{Amount}次。",
        [Prefix + "WATCH_FIRE_POWER.title"] = "隔岸观火",
        [Prefix + "WATCH_FIRE_POWER.description"] = "每当有单位失去生命值，获得{Amount}点格挡。",
        [Prefix + "WATCH_FIRE_POWER.smartDescription"] = "每当有单位失去生命值，获得{Amount}点格挡。",
        [Prefix + "PRIMAL_WILDNESS_POWER.title"] = "原始野性",
        [Prefix + "PRIMAL_WILDNESS_POWER.description"] = "基础耗能为1的攻击牌基础耗能变为0。",
        [Prefix + "PRIMAL_WILDNESS_POWER.smartDescription"] = "基础耗能为1的攻击牌基础耗能变为0。",
        [Prefix + "RAT_COMMAND_POWER.title"] = "鼠",
        [Prefix + "RAT_COMMAND_POWER.description"] = "你的回合结束时，获得等同于当前回合数的[gold]本能[/gold]。你的回合开始时，失去1点生命值。",
        [Prefix + "RAT_COMMAND_POWER.smartDescription"] = "你的回合结束时，获得等同于当前回合数的[gold]本能[/gold]。你的回合开始时，失去1点生命值。",
        [Prefix + "TURTLE_COMMAND_POWER.title"] = "龟",
        [Prefix + "TURTLE_COMMAND_POWER.description"] = "在你的偶数回合结束时，获得3点[gold]本能[/gold]。[gold]行动[/gold]时，所有友方单位获得1点[gold]敏捷[/gold]。",
        [Prefix + "TURTLE_COMMAND_POWER.smartDescription"] = "在你的偶数回合结束时，获得3点[gold]本能[/gold]。[gold]行动[/gold]时，所有友方单位获得1点[gold]敏捷[/gold]。",
        [Prefix + "RABBIT_COMMAND_POWER.title"] = "兔",
        [Prefix + "RABBIT_COMMAND_POWER.description"] = "每抽2张牌，获得1点[gold]本能[/gold]。",
        [Prefix + "RABBIT_COMMAND_POWER.smartDescription"] = "每抽2张牌，获得1点[gold]本能[/gold]。",
        [Prefix + "STITCHED_COMMAND_POWER.title"] = "缝合兽",
        [Prefix + "STITCHED_COMMAND_POWER.description"] = "每当你生成一张牌时，获得2点[gold]本能[/gold]。[gold]行动[/gold]后，将仍在栏中的[gold]指令[/gold][gold]变化[/gold]为另一张随机[gold]指令[/gold]。",
        [Prefix + "STITCHED_COMMAND_POWER.smartDescription"] = "每当你生成一张牌时，获得2点[gold]本能[/gold]。[gold]行动[/gold]后，将仍在栏中的[gold]指令[/gold][gold]变化[/gold]为另一张随机[gold]指令[/gold]。",
        [Prefix + "FOX_COMMAND_POWER.title"] = "狐",
        [Prefix + "FOX_COMMAND_POWER.description"] = "每当你施加[gold]指令[/gold]时，获得2点[gold]本能[/gold]。",
        [Prefix + "FOX_COMMAND_POWER.smartDescription"] = "每当你施加[gold]指令[/gold]时，获得2点[gold]本能[/gold]。",
        [Prefix + "LION_COMMAND_POWER.title"] = "狮子",
        [Prefix + "LION_COMMAND_POWER.description"] = "每当你的其他野兽[gold]行动[/gold]后，获得2点[gold]本能[/gold]。",
        [Prefix + "LION_COMMAND_POWER.smartDescription"] = "每当你的其他野兽[gold]行动[/gold]后，获得2点[gold]本能[/gold]。",
        [Prefix + "ELEPHANT_COMMAND_POWER.title"] = "象",
        [Prefix + "ELEPHANT_COMMAND_POWER.description"] = "你每消耗1点能量，获得1点[gold]本能[/gold]。",
        [Prefix + "ELEPHANT_COMMAND_POWER.smartDescription"] = "你每消耗1点能量，获得1点[gold]本能[/gold]。",
        //野兽身上的状态图标（设计稿「野兽」条目原文）
        [Prefix + "WOLF_COMMAND_POWER.title"] = "狼",
        [Prefix + "WOLF_COMMAND_POWER.description"] = "你的回合结束时，获得3点[gold]本能[/gold]。",
        [Prefix + "WOLF_COMMAND_POWER.smartDescription"] = "你的回合结束时，获得3点[gold]本能[/gold]。",

        [Prefix + "HAWK_COMMAND_POWER.title"] = "鹰",
        [Prefix + "HAWK_COMMAND_POWER.description"] = "每当你[gold]触发[/gold]一张牌时，获得3点[gold]本能[/gold]。[gold]指令[/gold]额外拥有[gold]重放[/gold]1和[gold]消耗[/gold]。",
        [Prefix + "HAWK_COMMAND_POWER.smartDescription"] = "每当你[gold]触发[/gold]一张牌时，获得3点[gold]本能[/gold]。[gold]指令[/gold]额外拥有[gold]重放[/gold]1和[gold]消耗[/gold]。",

        [Prefix + "EXTRA_COMMAND_SLOT_POWER.title"] = "扩充指令栏",
        [Prefix + "EXTRA_COMMAND_SLOT_POWER.description"] = "这只野兽的指令栏位增加{Amount}个。",
        [Prefix + "EXTRA_COMMAND_SLOT_POWER.smartDescription"] = "这只野兽的指令栏位增加{Amount}个。",

        [Prefix + "BEAR_COMMAND_POWER.title"] = "熊",
        [Prefix + "BEAR_COMMAND_POWER.description"] = "[gold]为你而死[/gold]。每当受到攻击伤害时，获得3点[gold]本能[/gold]。",
        [Prefix + "BEAR_COMMAND_POWER.smartDescription"] = "[gold]为你而死[/gold]。每当受到攻击伤害时，获得3点[gold]本能[/gold]。",

        [Prefix + "FERVOR_POWER.title"] = "亢奋",
        [Prefix + "FERVOR_POWER.description"] = "这只野兽每次执行指令时，多执行一次。",
        [Prefix + "FERVOR_POWER.smartDescription"] = "这只野兽每次执行指令时，多执行一次。",

        [Prefix + "ALL_OUT_ATTACK_STRENGTH_POWER.title"] = "全体进攻",
        [Prefix + "ALL_OUT_ATTACK_STRENGTH_POWER.description"] = "本回合获得{StrengthPower:diff()}点力量。",
        [Prefix + "ALL_OUT_ATTACK_STRENGTH_POWER.smartDescription"] = "本回合获得{StrengthPower:diff()}点力量。",
    };

    public static readonly IReadOnlyDictionary<string, string> PowersEng = new Dictionary<string, string>
    {
        [Prefix + "HANDS_ON_TRAINER_POWER.title"] = "Hands On",
        [Prefix + "HANDS_ON_TRAINER_POWER.description"] = "Whenever you manually play a [gold]Command[/gold] or [gold]Trigger[/gold] card, gain {Amount} [gold]Block[/gold].",
        [Prefix + "HANDS_ON_TRAINER_POWER.smartDescription"] = "Whenever you manually play a [gold]Command[/gold] or [gold]Trigger[/gold] card, gain {Amount} [gold]Block[/gold].",
        [Prefix + "STONE_TOSS_POWER.title"] = "Stone Toss",
        [Prefix + "STONE_TOSS_POWER.description"] = "Whenever you assign a [gold]Command[/gold], deal {Amount} damage to ALL enemies.",
        [Prefix + "STONE_TOSS_POWER.smartDescription"] = "Whenever you assign a [gold]Command[/gold], deal {Amount} damage to ALL enemies.",
        [Prefix + "FALL_BACK_TRAINER_POWER.title"] = "Fall Back",
        [Prefix + "FALL_BACK_TRAINER_POWER.description"] = "Your chosen beast takes your unblocked damage this turn.",
        [Prefix + "FALL_BACK_TRAINER_POWER.smartDescription"] = "Your chosen beast takes your unblocked damage this turn.",
        [Prefix + "REFLEX_TRAINER_POWER.title"] = "Conditioned Reflex",
        [Prefix + "REFLEX_TRAINER_POWER.description"] = "Whenever you [gold]trigger[/gold] a card, a random beast gains {Amount} [gold]Instinct[/gold].",
        [Prefix + "REFLEX_TRAINER_POWER.smartDescription"] = "Whenever you [gold]trigger[/gold] a card, a random beast gains {Amount} [gold]Instinct[/gold].",
        [Prefix + "PRIMAL_FORM_POWER.title"] = "Primal Form",
        [Prefix + "PRIMAL_FORM_POWER.description"] = "You are a beast. Gain {Amount} [gold]Instinct[/gold] at turn end.",
        [Prefix + "PRIMAL_FORM_POWER.smartDescription"] = "You are a beast. Gain {Amount} [gold]Instinct[/gold] at turn end.",
        [Prefix + "PURSUIT_POWER.title"] = "Pursuit",
        [Prefix + "PURSUIT_POWER.description"] = "The marking player’s beasts prioritize this enemy and deal 50% more attack damage for {Amount} turns.",
        [Prefix + "PURSUIT_POWER.smartDescription"] = "The marking player’s beasts prioritize this enemy and deal 50% more attack damage for {Amount} turns.",
        [Prefix + "FORELIMB_POWER.title"] = "Forelimb Training",
        [Prefix + "FORELIMB_POWER.description"] = "[gold]Claw Flurry[/gold] hits {Amount} extra time(s).",
        [Prefix + "FORELIMB_POWER.smartDescription"] = "[gold]Claw Flurry[/gold] hits {Amount} extra time(s).",
        [Prefix + "SWIFT_ORDERS_POWER.title"] = "Swift Orders",
        [Prefix + "SWIFT_ORDERS_POWER.description"] = "The first beast assigned a [gold]Command[/gold] each turn gains {Amount} [gold]Instinct[/gold].",
        [Prefix + "SWIFT_ORDERS_POWER.smartDescription"] = "The first beast assigned a [gold]Command[/gold] each turn gains {Amount} [gold]Instinct[/gold].",
        [Prefix + "BLOODTHIRST_TRAINER_POWER.title"] = "Bloodthirst",
        [Prefix + "BLOODTHIRST_TRAINER_POWER.description"] = "Until your next turn, each HP loss grants 1 [gold]Strength[/gold] to a random ally {Amount} time(s).",
        [Prefix + "BLOODTHIRST_TRAINER_POWER.smartDescription"] = "Until your next turn, each HP loss grants 1 [gold]Strength[/gold] to a random ally {Amount} time(s).",
        [Prefix + "WATCH_FIRE_POWER.title"] = "Safe Distance",
        [Prefix + "WATCH_FIRE_POWER.description"] = "Gain {Amount} [gold]Block[/gold] whenever a creature loses HP.",
        [Prefix + "WATCH_FIRE_POWER.smartDescription"] = "Gain {Amount} [gold]Block[/gold] whenever a creature loses HP.",
        [Prefix + "PRIMAL_WILDNESS_POWER.title"] = "Primal Wildness",
        [Prefix + "PRIMAL_WILDNESS_POWER.description"] = "Attacks with a base [gold]cost[/gold] of 1 have a base cost of 0.",
        [Prefix + "PRIMAL_WILDNESS_POWER.smartDescription"] = "Attacks with a base [gold]cost[/gold] of 1 have a base cost of 0.",
        [Prefix + "RAT_COMMAND_POWER.title"] = "Rat",
        [Prefix + "RAT_COMMAND_POWER.description"] = "At turn end, gain [gold]Instinct[/gold] equal to the round number. Lose 1 HP at turn start.",
        [Prefix + "RAT_COMMAND_POWER.smartDescription"] = "At turn end, gain [gold]Instinct[/gold] equal to the round number. Lose 1 HP at turn start.",
        [Prefix + "TURTLE_COMMAND_POWER.title"] = "Turtle",
        [Prefix + "TURTLE_COMMAND_POWER.description"] = "Gain 3 [gold]Instinct[/gold] at the end of even turns. When acting, grant all allies 1 [gold]Dexterity[/gold].",
        [Prefix + "TURTLE_COMMAND_POWER.smartDescription"] = "Gain 3 [gold]Instinct[/gold] at the end of even turns. When acting, grant all allies 1 [gold]Dexterity[/gold].",
        [Prefix + "RABBIT_COMMAND_POWER.title"] = "Rabbit",
        [Prefix + "RABBIT_COMMAND_POWER.description"] = "Gain 1 [gold]Instinct[/gold] for every 2 cards you draw.",
        [Prefix + "RABBIT_COMMAND_POWER.smartDescription"] = "Gain 1 [gold]Instinct[/gold] for every 2 cards you draw.",
        [Prefix + "STITCHED_COMMAND_POWER.title"] = "Patchwork Beast",
        [Prefix + "STITCHED_COMMAND_POWER.description"] = "Gain 2 [gold]Instinct[/gold] whenever you generate a card. After acting, transform the remaining [gold]Command[/gold] into a different random [gold]Command[/gold].",
        [Prefix + "STITCHED_COMMAND_POWER.smartDescription"] = "Gain 2 [gold]Instinct[/gold] whenever you generate a card. After acting, transform the remaining [gold]Command[/gold] into a different random [gold]Command[/gold].",
        [Prefix + "FOX_COMMAND_POWER.title"] = "Fox",
        [Prefix + "FOX_COMMAND_POWER.description"] = "Gain 2 [gold]Instinct[/gold] whenever you assign a [gold]Command[/gold].",
        [Prefix + "FOX_COMMAND_POWER.smartDescription"] = "Gain 2 [gold]Instinct[/gold] whenever you assign a [gold]Command[/gold].",
        [Prefix + "LION_COMMAND_POWER.title"] = "Lion",
        [Prefix + "LION_COMMAND_POWER.description"] = "Gain 2 [gold]Instinct[/gold] whenever another of your beasts acts.",
        [Prefix + "LION_COMMAND_POWER.smartDescription"] = "Gain 2 [gold]Instinct[/gold] whenever another of your beasts acts.",
        [Prefix + "ELEPHANT_COMMAND_POWER.title"] = "Elephant",
        [Prefix + "ELEPHANT_COMMAND_POWER.description"] = "Gain 1 [gold]Instinct[/gold] for each Energy you spend.",
        [Prefix + "ELEPHANT_COMMAND_POWER.smartDescription"] = "Gain 1 [gold]Instinct[/gold] for each Energy you spend.",
        [Prefix + "WOLF_COMMAND_POWER.title"] = "Wolf",
        [Prefix + "WOLF_COMMAND_POWER.description"] = "Gain 3 [gold]Instinct[/gold] at the end of your turn.",
        [Prefix + "WOLF_COMMAND_POWER.smartDescription"] = "Gain 3 [gold]Instinct[/gold] at the end of your turn.",

        [Prefix + "HAWK_COMMAND_POWER.title"] = "Hawk",
        [Prefix + "HAWK_COMMAND_POWER.description"] = "Gain 3 [gold]Instinct[/gold] whenever you [gold]trigger[/gold] a card. Commands gain [gold]Replay[/gold] 1 and [gold]Exhaust[/gold].",
        [Prefix + "HAWK_COMMAND_POWER.smartDescription"] = "Gain 3 [gold]Instinct[/gold] whenever you [gold]trigger[/gold] a card. Commands gain [gold]Replay[/gold] 1 and [gold]Exhaust[/gold].",

        [Prefix + "EXTRA_COMMAND_SLOT_POWER.title"] = "Extra Command Slot",
        [Prefix + "EXTRA_COMMAND_SLOT_POWER.description"] = "This beast has {Amount} additional Command slot(s).",
        [Prefix + "EXTRA_COMMAND_SLOT_POWER.smartDescription"] = "This beast has {Amount} additional Command slot(s).",

        [Prefix + "BEAR_COMMAND_POWER.title"] = "Bear",
        [Prefix + "BEAR_COMMAND_POWER.description"] = "[gold]Die for You[/gold]. Gain 3 [gold]Instinct[/gold] whenever you lose HP to an attack.",
        [Prefix + "BEAR_COMMAND_POWER.smartDescription"] = "[gold]Die for You[/gold]. Gain 3 [gold]Instinct[/gold] whenever you lose HP to an attack.",

        [Prefix + "FERVOR_POWER.title"] = "Fervor",
        [Prefix + "FERVOR_POWER.description"] = "This beast executes its Command one additional time.",
        [Prefix + "FERVOR_POWER.smartDescription"] = "This beast executes its Command one additional time.",

        [Prefix + "ALL_OUT_ATTACK_STRENGTH_POWER.title"] = "All-Out Attack",
        [Prefix + "ALL_OUT_ATTACK_STRENGTH_POWER.description"] = "Gain {StrengthPower:diff()} [gold]Strength[/gold] this turn.",
        [Prefix + "ALL_OUT_ATTACK_STRENGTH_POWER.smartDescription"] = "Gain {StrengthPower:diff()} [gold]Strength[/gold] this turn.",
    };

    public static readonly IReadOnlyDictionary<string, string> KeywordsZhs = new Dictionary<string, string>
    {
        [Prefix + "TRIGGER.title"] = "触发",
        [Prefix + "TRIGGER.description"] = "当满足条件时，从消耗堆以外的任意牌堆打出该牌。",
        [Prefix + "COMMAND.title"] = "指令",
        [Prefix + "COMMAND.description"] = "指令牌可以直接打出，也可以被施加在野兽身上由野兽执行。施加指令照常消耗能量。施加和执行指令都不算出牌。替换时，旧指令回到手牌，该野兽获得1点[gold]本能[/gold]。",
    };

    public static readonly IReadOnlyDictionary<string, string> KeywordsEng = new Dictionary<string, string>
    {
        [Prefix + "TRIGGER.title"] = "Trigger",
        [Prefix + "TRIGGER.description"] = "When the condition is met, play this card from any pile except the Exhaust Pile.",
        [Prefix + "COMMAND.title"] = "Command",
        [Prefix + "COMMAND.description"] = "Play a Command directly or assign it to a beast to execute. Assigning a Command costs Energy. Assigning and executing Commands do not count as playing cards. Replacing a Command returns it to your Hand and gives that beast 1 [gold]Instinct[/gold].",
    };

    public static readonly IReadOnlyDictionary<string, string> AncientsZhs = new Dictionary<string, string>
    {
        ["THE_ARCHITECT.talk." + Prefix + "TRAINER.0-0r.char"] = "狼在这儿闻到了你的气味。一路上都有。",
        ["THE_ARCHITECT.talk." + Prefix + "TRAINER.0-0r.next"] = "继续",
        ["THE_ARCHITECT.talk." + Prefix + "TRAINER.0-1r.ancient"] = "那它也该知道，什么时候该夹着尾巴逃跑。",
        ["THE_ARCHITECT.talk." + Prefix + "TRAINER.0-attack"] = "Both",
    };

    public static readonly IReadOnlyDictionary<string, string> AncientsEng = new Dictionary<string, string>
    {
        ["THE_ARCHITECT.talk." + Prefix + "TRAINER.0-0r.char"] = "My wolf knows your scent. We followed it all the way up.",
        ["THE_ARCHITECT.talk." + Prefix + "TRAINER.0-0r.next"] = "Continue",
        ["THE_ARCHITECT.talk." + Prefix + "TRAINER.0-1r.ancient"] = "Then it should know when to turn tail and run.",
        ["THE_ARCHITECT.talk." + Prefix + "TRAINER.0-attack"] = "Both",
    };

    public static bool IsChinese(string? language)
    {
        return !string.IsNullOrEmpty(language) && language.StartsWith("zh", StringComparison.OrdinalIgnoreCase);
    }
}
