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
        [Prefix + "TEAM.prompt"] = "选择1至3只上阵野兽。金色高亮表示当前上阵。",
        [Prefix + "DEATH_TRAP.title"] = "死亡陷阱",
        [Prefix + "DEATH_TRAP.description"] = "给予所有敌人{IfUpgraded:show:2|1}层[gold]易伤[/gold]和[gold]虚弱[/gold]。所有敌人失去10%当前生命值。\n[gold]触发[/gold]：敌人将要执行非攻击意图。",
        [Prefix + "BLAST_TRAP.title"] = "爆炸陷阱",
        [Prefix + "BLAST_TRAP.description"] = "对所有敌人造成{Damage:diff()}点伤害。\n[gold]触发[/gold]：敌人每造成2次攻击伤害。",
        [Prefix + "WOUNDED_BEAST.title"] = "负伤之兽",
        [Prefix + "WOUNDED_BEAST.description"] = "[gold]指令[/gold]。\n失去3点生命值，获得{StrengthPower:diff()}点[gold]力量[/gold]。",
        [Prefix + "SELF_BIND.title"] = "自缚",
        [Prefix + "SELF_BIND.description"] = "获得{Block:diff()}点[gold]格挡[/gold]。获得2层[gold]缠结[/gold]。",
        [Prefix + "SHARP_CLAW.title"] = "利爪",
        [Prefix + "SHARP_CLAW.description"] = "造成{Damage:diff()}点伤害2次。将一张[gold]连爪{IfUpgraded:show:+}[/gold]加入你的手牌。",
        [Prefix + "PURSUIT.title"] = "追猎",
        [Prefix + "PURSUIT.description"] = "{IfUpgraded:show:3|2}回合内，你的[gold]野兽[/gold]会优先以该敌人为目标，并使其受到的来自野兽的伤害提高50%。",
        [Prefix + "FORELIMB_TRAINING.title"] = "前肢强化",
        [Prefix + "FORELIMB_TRAINING.description"] = "本场战斗中，[gold]连爪[/gold]额外造成{IfUpgraded:show:2|1}次伤害。",
        [Prefix + "SURVEY_FIELD.title"] = "观察局势",
        [Prefix + "SURVEY_FIELD.description"] = "将一张随机[gold]指令[/gold]牌加入你的手牌，那张牌在本回合可以免费打出。",
        [Prefix + "SWIFT_ORDERS.title"] = "雷厉风行",
        [Prefix + "SWIFT_ORDERS.description"] = "你每回合第一次施加[gold]指令[/gold]时，[gold]野兽[/gold]立即执行一次该[gold]指令[/gold]。",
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
        [Prefix + "CHAIN_TRAP.description"] = "造成{Damage:diff()}点伤害。获得{Block:diff()}点[gold]格挡[/gold]。\n[gold]触发[/gold]：每[gold]触发[/gold]2次非连环陷阱的牌。",
        [Prefix + "COUNTERMEASURE.title"] = "反制",
        [Prefix + "COUNTERMEASURE.description"] = "所有敌人失去等同于其攻击意图伤害的生命值。",
        [Prefix + "PRIMAL_WILDNESS.title"] = "原始野性",
        [Prefix + "PRIMAL_WILDNESS.description"] = "本场战斗中，[gold]耗能[/gold]为1的攻击牌耗能变为0。",
        [Prefix + "WOLF_CHOICE.title"] = "狼",
        [Prefix + "WOLF_CHOICE.description"] = "初始野兽。20血，1个[gold]指令[/gold]栏位。回合结束时[gold]行动[/gold]一次。",
        [Prefix + "RAT_CHOICE.title"] = "鼠",
        [Prefix + "RAT_CHOICE.description"] = "普通野兽。6血，1个[gold]指令[/gold]栏位。回合开始时[gold]行动[/gold]一次。",
        [Prefix + "TURTLE_CHOICE.title"] = "龟",
        [Prefix + "TURTLE_CHOICE.description"] = "普通野兽。16血，1个[gold]指令[/gold]栏位。回合结束时[gold]行动[/gold]一次。若没有[gold]指令[/gold]，你获得3点[gold]格挡[/gold]。",
        [Prefix + "RABBIT_CHOICE.title"] = "兔",
        [Prefix + "RABBIT_CHOICE.description"] = "普通野兽。8血，1个[gold]指令[/gold]栏位。战斗开始时，你额外抽1张牌。回合结束时[gold]行动[/gold]一次。",
        [Prefix + "HAWK_CHOICE.title"] = "鹰",
        [Prefix + "HAWK_CHOICE.description"] = "罕见野兽。15血，1个[gold]指令[/gold]栏位。[gold]指令[/gold]额外拥有[gold]重放[/gold]1和[gold]消耗[/gold]。回合结束时[gold]行动[/gold]一次。",
        [Prefix + "STITCHED_CHOICE.title"] = "缝合兽",
        [Prefix + "STITCHED_CHOICE.description"] = "罕见野兽。15血，1个[gold]指令[/gold]栏位。回合开始时，将栏中的[gold]指令[/gold][gold]变化[/gold]为另一张随机[gold]指令[/gold]。回合结束时[gold]行动[/gold]一次。",
        [Prefix + "FOX_CHOICE.title"] = "狐",
        [Prefix + "FOX_CHOICE.description"] = "罕见野兽。12血，1个[gold]指令[/gold]栏位。回合结束时[gold]行动[/gold]一次。每场战斗首次执行[gold]指令[/gold]时，额外执行一次。",
        [Prefix + "BEAR_CHOICE.title"] = "熊",
        [Prefix + "BEAR_CHOICE.description"] = "稀有野兽。30血，2个[gold]指令[/gold]栏位。回合结束时[gold]行动[/gold]一次。[gold]为你而死[/gold]。",
        [Prefix + "LION_CHOICE.title"] = "狮子",
        [Prefix + "LION_CHOICE.description"] = "稀有野兽。20血，1个[gold]指令[/gold]栏位。每当你的其他野兽[gold]行动[/gold]时，[gold]行动[/gold]一次。",
        [Prefix + "ELEPHANT_CHOICE.title"] = "象",
        [Prefix + "ELEPHANT_CHOICE.description"] = "稀有野兽。32血，1个[gold]指令[/gold]栏位。战斗开始时，你获得12点[gold]格挡[/gold]。回合结束时[gold]行动[/gold]一次。",
        [Prefix + "BEASTS.title"] = "野兽",
        [Prefix + "BEASTS.description"] = "战斗开始时，骨哨唤醒上阵的野兽。野兽按各自的行动时机执行指令栏中的指令。",
        [Prefix + "WAKE.title"] = "唤醒",
        [Prefix + "WAKE.description"] = "没有同种野兽时，召唤一只野兽。",
        [Prefix + "ACT.title"] = "行动",
        [Prefix + "ACT.description"] = "野兽依次执行其所有指令栏中的指令。执行和重放指令均不算出牌。",

        [Prefix + "SLOT_EMPTY.title"] = "指令栏位",
        [Prefix + "SLOT_EMPTY.description"] = "花费能量将指令牌拖入以指令野兽。\n可以替换指令，被替换的指令会回到手牌。",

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

        [Prefix + "AMBUSH_TRAINER.title"] = "连爪",
        [Prefix + "AMBUSH_TRAINER.description"] = "[gold]指令[/gold]。\n造成{Damage:diff()}点伤害{Hits:diff()}次。",

        [Prefix + "GUARD_MASTER.title"] = "护主",
        [Prefix + "GUARD_MASTER.description"] = "[gold]指令[/gold]。\n获得{Block:diff()}点[gold]格挡[/gold]。",

        [Prefix + "BEAST_WITHIN.title"] = "兽性",
        [Prefix + "BEAST_WITHIN.description"] = "[gold]指令[/gold]。\n获得{StrengthPower:diff()}点[gold]力量[/gold]。\n获得{DexterityPower:diff()}点[gold]敏捷[/gold]。",

        [Prefix + "ADVANCE.title"] = "推进",
        [Prefix + "ADVANCE.description"] = "[gold]指令[/gold]。\n所有野兽[gold]行动[/gold]一次。\n不会执行推进。",

        [Prefix + "EMERGENCY_EVASION.title"] = "紧急避险",
        [Prefix + "EMERGENCY_EVASION.description"] = "获得{BufferPower:diff()}层[gold]缓冲[/gold]。\n[gold]触发[/gold]：你将要受到单次不低于{Threshold:diff()}点的攻击伤害。",

        [Prefix + "ALL_OUT_ATTACK.title"] = "全体进攻",
        [Prefix + "ALL_OUT_ATTACK.description"] = "[gold]指令[/gold]。\n驯兽师获得{Energy:energyIcons()}。\n所有友方单位在本回合获得{StrengthPower:diff()}点[gold]力量[/gold]。",
    };

    public static readonly IReadOnlyDictionary<string, string> CardsEng = new Dictionary<string, string>
    {
        [Prefix + "TEAM.prompt"] = "Choose 1 to 3 beasts. Active beasts glow gold.",
        [Prefix + "DEATH_TRAP.title"] = "Death Trap",
        [Prefix + "DEATH_TRAP.description"] = "Apply {IfUpgraded:show:2|1} [gold]Vulnerable[/gold] and [gold]Weak[/gold] to ALL enemies. They lose 10% of their current HP.\n[gold]Trigger[/gold]: An enemy is about to use a non-attack intent.",
        [Prefix + "BLAST_TRAP.title"] = "Blast Trap",
        [Prefix + "BLAST_TRAP.description"] = "Deal {Damage:diff()} damage to ALL enemies.\n[gold]Trigger[/gold]: Every 2 times enemies deal attack damage.",
        [Prefix + "WOUNDED_BEAST.title"] = "Wounded Beast",
        [Prefix + "WOUNDED_BEAST.description"] = "[gold]Command[/gold].\nLose 3 HP. Gain {StrengthPower:diff()} [gold]Strength[/gold].",
        [Prefix + "SELF_BIND.title"] = "Self-Bind",
        [Prefix + "SELF_BIND.description"] = "Gain {Block:diff()} [gold]Block[/gold] and 2 [gold]Tangled[/gold].",
        [Prefix + "SHARP_CLAW.title"] = "Sharp Claw",
        [Prefix + "SHARP_CLAW.description"] = "Deal {Damage:diff()} damage twice. Add a [gold]Claw Flurry{IfUpgraded:show:+}[/gold] to your Hand.",
        [Prefix + "PURSUIT.title"] = "Pursuit",
        [Prefix + "PURSUIT.description"] = "For {IfUpgraded:show:3|2} turns, your [gold]beasts[/gold] prioritize this enemy and deal 50% more attack damage to it.",
        [Prefix + "FORELIMB_TRAINING.title"] = "Forelimb Training",
        [Prefix + "FORELIMB_TRAINING.description"] = "[gold]Claw Flurry[/gold] hits {IfUpgraded:show:2|1} additional time(s) this combat.",
        [Prefix + "SURVEY_FIELD.title"] = "Survey the Field",
        [Prefix + "SURVEY_FIELD.description"] = "Add a random [gold]Command[/gold] to your Hand. It is free this turn.",
        [Prefix + "SWIFT_ORDERS.title"] = "Swift Orders",
        [Prefix + "SWIFT_ORDERS.description"] = "The first time you assign a [gold]Command[/gold] each turn, the [gold]beast[/gold] immediately executes it once.",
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
        [Prefix + "CHAIN_TRAP.description"] = "Deal {Damage:diff()} damage. Gain {Block:diff()} [gold]Block[/gold].\n[gold]Trigger[/gold]: Every 2 triggers of cards other than Chain Trap.",
        [Prefix + "COUNTERMEASURE.title"] = "Countermeasure",
        [Prefix + "COUNTERMEASURE.description"] = "ALL enemies lose HP equal to their intended attack damage.",
        [Prefix + "PRIMAL_WILDNESS.title"] = "Primal Wildness",
        [Prefix + "PRIMAL_WILDNESS.description"] = "Attacks with a base [gold]cost[/gold] of 1 have a base cost of 0 this combat.",
        [Prefix + "WOLF_CHOICE.title"] = "Wolf",
        [Prefix + "WOLF_CHOICE.description"] = "Starter beast. 20 HP, 1 [gold]Command[/gold] slot(s). Act once at turn end.",
        [Prefix + "RAT_CHOICE.title"] = "Rat",
        [Prefix + "RAT_CHOICE.description"] = "Common beast. 6 HP, 1 [gold]Command[/gold] slot(s). Act once at turn start.",
        [Prefix + "TURTLE_CHOICE.title"] = "Turtle",
        [Prefix + "TURTLE_CHOICE.description"] = "Common beast. 16 HP, 1 [gold]Command[/gold] slot(s). Act at turn end. If idle, give you 3 [gold]Block[/gold].",
        [Prefix + "RABBIT_CHOICE.title"] = "Rabbit",
        [Prefix + "RABBIT_CHOICE.description"] = "Common beast. 8 HP, 1 [gold]Command[/gold] slot(s). Draw 1 extra card at combat start. Act at turn end.",
        [Prefix + "HAWK_CHOICE.title"] = "Hawk",
        [Prefix + "HAWK_CHOICE.description"] = "Uncommon beast. 15 HP, 1 [gold]Command[/gold] slot(s). [gold]Command[/gold]s gain Replay 1 and Exhaust. Act at turn end.",
        [Prefix + "STITCHED_CHOICE.title"] = "Patchwork Beast",
        [Prefix + "STITCHED_CHOICE.description"] = "Uncommon beast. 15 HP, 1 [gold]Command[/gold] slot(s). At turn start, transform the slotted [gold]Command[/gold] into a different random [gold]Command[/gold]. Act at turn end.",
        [Prefix + "FOX_CHOICE.title"] = "Fox",
        [Prefix + "FOX_CHOICE.description"] = "Uncommon beast. 12 HP, 1 [gold]Command[/gold] slot(s). Act at turn end. Repeat the first [gold]Command[/gold] executed each combat once.",
        [Prefix + "BEAR_CHOICE.title"] = "Bear",
        [Prefix + "BEAR_CHOICE.description"] = "Rare beast. 30 HP, 2 [gold]Command[/gold] slot(s). Act at turn end. Die for You.",
        [Prefix + "LION_CHOICE.title"] = "Lion",
        [Prefix + "LION_CHOICE.description"] = "Rare beast. 20 HP, 1 [gold]Command[/gold] slot(s). Act whenever another of your beasts acts.",
        [Prefix + "ELEPHANT_CHOICE.title"] = "Elephant",
        [Prefix + "ELEPHANT_CHOICE.description"] = "Rare beast. 32 HP, 1 [gold]Command[/gold] slot(s). Gain 12 [gold]Block[/gold] at combat start. Act at turn end.",
        [Prefix + "BEASTS.title"] = "Beasts",
        [Prefix + "BEASTS.description"] = "The Bone Whistle awakens your active beasts at combat start. Each beast executes its slotted Commands when it acts.",
        [Prefix + "WAKE.title"] = "Awaken",
        [Prefix + "WAKE.description"] = "Summon a beast if you have none of that kind.",
        [Prefix + "ACT.title"] = "Act",
        [Prefix + "ACT.description"] = "The beast executes the Commands in all its slots in order.",

        [Prefix + "SLOT_EMPTY.title"] = "Command Slot",
        [Prefix + "SLOT_EMPTY.description"] = "Spend Energy to drag a Command card here and command the beast.\nYou can replace a Command; the replaced card returns to your hand.",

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
        [Prefix + "ADVANCE.description"] = "[gold]Command[/gold].\nAll beasts [gold]Act[/gold] once.\nAdvance is not executed.",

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
        [Prefix + "PURSUIT_POWER.title"] = "追猎",
        [Prefix + "PURSUIT_POWER.description"] = "受到标记者野兽的攻击伤害提高50%，持续{Amount}回合。",
        [Prefix + "PURSUIT_POWER.smartDescription"] = "受到标记者野兽的攻击伤害提高50%，持续{Amount}回合。",
        [Prefix + "FORELIMB_POWER.title"] = "前肢强化",
        [Prefix + "FORELIMB_POWER.description"] = "[gold]连爪[/gold]额外造成{Amount}次伤害。",
        [Prefix + "FORELIMB_POWER.smartDescription"] = "[gold]连爪[/gold]额外造成{Amount}次伤害。",
        [Prefix + "SWIFT_ORDERS_POWER.title"] = "雷厉风行",
        [Prefix + "SWIFT_ORDERS_POWER.description"] = "每回合第一次施加指令时，野兽立即执行该指令{Amount}次。",
        [Prefix + "SWIFT_ORDERS_POWER.smartDescription"] = "每回合第一次施加指令时，野兽立即执行该指令{Amount}次。",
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
        [Prefix + "RAT_COMMAND_POWER.description"] = "6血，1个指令栏位。回合开始时[gold]行动[/gold]一次。",
        [Prefix + "RAT_COMMAND_POWER.smartDescription"] = "6血，1个指令栏位。回合开始时[gold]行动[/gold]一次。",
        [Prefix + "TURTLE_COMMAND_POWER.title"] = "龟",
        [Prefix + "TURTLE_COMMAND_POWER.description"] = "16血，1个指令栏位。回合结束时[gold]行动[/gold]一次。若没有指令，你获得3点格挡。",
        [Prefix + "TURTLE_COMMAND_POWER.smartDescription"] = "16血，1个指令栏位。回合结束时[gold]行动[/gold]一次。若没有指令，你获得3点格挡。",
        [Prefix + "RABBIT_COMMAND_POWER.title"] = "兔",
        [Prefix + "RABBIT_COMMAND_POWER.description"] = "8血，1个指令栏位。战斗开始时，你额外抽1张牌。回合结束时[gold]行动[/gold]一次。",
        [Prefix + "RABBIT_COMMAND_POWER.smartDescription"] = "8血，1个指令栏位。战斗开始时，你额外抽1张牌。回合结束时[gold]行动[/gold]一次。",
        [Prefix + "STITCHED_COMMAND_POWER.title"] = "缝合兽",
        [Prefix + "STITCHED_COMMAND_POWER.description"] = "15血，1个指令栏位。回合开始时，将栏中的指令变化为另一张随机指令。回合结束时[gold]行动[/gold]一次。",
        [Prefix + "STITCHED_COMMAND_POWER.smartDescription"] = "15血，1个指令栏位。回合开始时，将栏中的指令变化为另一张随机指令。回合结束时[gold]行动[/gold]一次。",
        [Prefix + "FOX_COMMAND_POWER.title"] = "狐",
        [Prefix + "FOX_COMMAND_POWER.description"] = "12血，1个指令栏位。回合结束时[gold]行动[/gold]一次。每场战斗首次执行指令时，额外执行一次。",
        [Prefix + "FOX_COMMAND_POWER.smartDescription"] = "12血，1个指令栏位。回合结束时[gold]行动[/gold]一次。每场战斗首次执行指令时，额外执行一次。",
        [Prefix + "LION_COMMAND_POWER.title"] = "狮子",
        [Prefix + "LION_COMMAND_POWER.description"] = "20血，1个指令栏位。每当你的其他野兽[gold]行动[/gold]时，[gold]行动[/gold]一次。",
        [Prefix + "LION_COMMAND_POWER.smartDescription"] = "20血，1个指令栏位。每当你的其他野兽[gold]行动[/gold]时，[gold]行动[/gold]一次。",
        [Prefix + "ELEPHANT_COMMAND_POWER.title"] = "象",
        [Prefix + "ELEPHANT_COMMAND_POWER.description"] = "32血，1个指令栏位。战斗开始时，你获得12点格挡。回合结束时[gold]行动[/gold]一次。",
        [Prefix + "ELEPHANT_COMMAND_POWER.smartDescription"] = "32血，1个指令栏位。战斗开始时，你获得12点格挡。回合结束时[gold]行动[/gold]一次。",
        //野兽身上的状态图标（设计稿「野兽」条目原文）
        [Prefix + "WOLF_COMMAND_POWER.title"] = "狼",
        [Prefix + "WOLF_COMMAND_POWER.description"] = "拥有一个指令栏位。\n每回合结束时，[gold]行动[/gold]一次。",
        [Prefix + "WOLF_COMMAND_POWER.smartDescription"] = "拥有一个指令栏位。\n每回合结束时，[gold]行动[/gold]一次。",

        [Prefix + "HAWK_COMMAND_POWER.title"] = "鹰",
        [Prefix + "HAWK_COMMAND_POWER.description"] = "拥有一个指令栏位。\n鹰的指令栏中的指令额外拥有[gold]重放[/gold]1和[gold]消耗[/gold]。\n回合结束时，[gold]行动[/gold]一次。",
        [Prefix + "HAWK_COMMAND_POWER.smartDescription"] = "拥有一个指令栏位。\n鹰的指令栏中的指令额外拥有[gold]重放[/gold]1和[gold]消耗[/gold]。\n回合结束时，[gold]行动[/gold]一次。",

        [Prefix + "EXTRA_COMMAND_SLOT_POWER.title"] = "扩充指令栏",
        [Prefix + "EXTRA_COMMAND_SLOT_POWER.description"] = "这只野兽的指令栏位增加{Amount}个。",
        [Prefix + "EXTRA_COMMAND_SLOT_POWER.smartDescription"] = "这只野兽的指令栏位增加{Amount}个。",

        [Prefix + "BEAR_COMMAND_POWER.title"] = "熊",
        [Prefix + "BEAR_COMMAND_POWER.description"] = "拥有两个指令栏位。\n回合结束时，[gold]行动[/gold]一次。\n如同奥斯提一样[gold]为你而死[/gold]。",
        [Prefix + "BEAR_COMMAND_POWER.smartDescription"] = "拥有两个指令栏位。\n回合结束时，[gold]行动[/gold]一次。\n如同奥斯提一样[gold]为你而死[/gold]。",

        [Prefix + "FERVOR_POWER.title"] = "亢奋",
        [Prefix + "FERVOR_POWER.description"] = "这只野兽每次执行指令时，多执行一次。",
        [Prefix + "FERVOR_POWER.smartDescription"] = "这只野兽每次执行指令时，多执行一次。",

        [Prefix + "ALL_OUT_ATTACK_STRENGTH_POWER.title"] = "全体进攻",
        [Prefix + "ALL_OUT_ATTACK_STRENGTH_POWER.description"] = "本回合获得{StrengthPower:diff()}点力量。",
        [Prefix + "ALL_OUT_ATTACK_STRENGTH_POWER.smartDescription"] = "本回合获得{StrengthPower:diff()}点力量。",
    };

    public static readonly IReadOnlyDictionary<string, string> PowersEng = new Dictionary<string, string>
    {
        [Prefix + "PURSUIT_POWER.title"] = "Pursuit",
        [Prefix + "PURSUIT_POWER.description"] = "The marking player’s beasts prioritize this enemy and deal 50% more attack damage for {Amount} turns.",
        [Prefix + "PURSUIT_POWER.smartDescription"] = "The marking player’s beasts prioritize this enemy and deal 50% more attack damage for {Amount} turns.",
        [Prefix + "FORELIMB_POWER.title"] = "Forelimb Training",
        [Prefix + "FORELIMB_POWER.description"] = "[gold]Claw Flurry[/gold] hits {Amount} extra time(s).",
        [Prefix + "FORELIMB_POWER.smartDescription"] = "[gold]Claw Flurry[/gold] hits {Amount} extra time(s).",
        [Prefix + "SWIFT_ORDERS_POWER.title"] = "Swift Orders",
        [Prefix + "SWIFT_ORDERS_POWER.description"] = "The first Command assigned each turn executes immediately {Amount} time(s).",
        [Prefix + "SWIFT_ORDERS_POWER.smartDescription"] = "The first Command assigned each turn executes immediately {Amount} time(s).",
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
        [Prefix + "RAT_COMMAND_POWER.description"] = "6 HP, 1 Command slot(s). Act once at turn start.",
        [Prefix + "RAT_COMMAND_POWER.smartDescription"] = "6 HP, 1 Command slot(s). Act once at turn start.",
        [Prefix + "TURTLE_COMMAND_POWER.title"] = "Turtle",
        [Prefix + "TURTLE_COMMAND_POWER.description"] = "16 HP, 1 Command slot(s). Act at turn end. If idle, give you 3 [gold]Block[/gold].",
        [Prefix + "TURTLE_COMMAND_POWER.smartDescription"] = "16 HP, 1 Command slot(s). Act at turn end. If idle, give you 3 [gold]Block[/gold].",
        [Prefix + "RABBIT_COMMAND_POWER.title"] = "Rabbit",
        [Prefix + "RABBIT_COMMAND_POWER.description"] = "8 HP, 1 Command slot(s). Draw 1 extra card at combat start. Act at turn end.",
        [Prefix + "RABBIT_COMMAND_POWER.smartDescription"] = "8 HP, 1 Command slot(s). Draw 1 extra card at combat start. Act at turn end.",
        [Prefix + "STITCHED_COMMAND_POWER.title"] = "Patchwork Beast",
        [Prefix + "STITCHED_COMMAND_POWER.description"] = "15 HP, 1 Command slot(s). At turn start, transform the slotted Command into a different random Command. Act at turn end.",
        [Prefix + "STITCHED_COMMAND_POWER.smartDescription"] = "15 HP, 1 Command slot(s). At turn start, transform the slotted Command into a different random Command. Act at turn end.",
        [Prefix + "FOX_COMMAND_POWER.title"] = "Fox",
        [Prefix + "FOX_COMMAND_POWER.description"] = "12 HP, 1 Command slot(s). Act at turn end. Repeat the first Command executed each combat once.",
        [Prefix + "FOX_COMMAND_POWER.smartDescription"] = "12 HP, 1 Command slot(s). Act at turn end. Repeat the first Command executed each combat once.",
        [Prefix + "LION_COMMAND_POWER.title"] = "Lion",
        [Prefix + "LION_COMMAND_POWER.description"] = "20 HP, 1 Command slot(s). Act whenever another of your beasts acts.",
        [Prefix + "LION_COMMAND_POWER.smartDescription"] = "20 HP, 1 Command slot(s). Act whenever another of your beasts acts.",
        [Prefix + "ELEPHANT_COMMAND_POWER.title"] = "Elephant",
        [Prefix + "ELEPHANT_COMMAND_POWER.description"] = "32 HP, 1 Command slot(s). Gain 12 [gold]Block[/gold] at combat start. Act at turn end.",
        [Prefix + "ELEPHANT_COMMAND_POWER.smartDescription"] = "32 HP, 1 Command slot(s). Gain 12 [gold]Block[/gold] at combat start. Act at turn end.",
        [Prefix + "WOLF_COMMAND_POWER.title"] = "Wolf",
        [Prefix + "WOLF_COMMAND_POWER.description"] = "Has one Command slot.\n[gold]Acts[/gold] once at the end of each turn.",
        [Prefix + "WOLF_COMMAND_POWER.smartDescription"] = "Has one Command slot.\n[gold]Acts[/gold] once at the end of each turn.",

        [Prefix + "HAWK_COMMAND_POWER.title"] = "Hawk",
        [Prefix + "HAWK_COMMAND_POWER.description"] = "Has one Command slot.\nCommands in its slots gain [gold]Replay[/gold] 1 and [gold]Exhaust[/gold].\n[gold]Acts[/gold] once at the end of each turn.",
        [Prefix + "HAWK_COMMAND_POWER.smartDescription"] = "Has one Command slot.\nCommands in its slots gain [gold]Replay[/gold] 1 and [gold]Exhaust[/gold].\n[gold]Acts[/gold] once at the end of each turn.",

        [Prefix + "EXTRA_COMMAND_SLOT_POWER.title"] = "Extra Command Slot",
        [Prefix + "EXTRA_COMMAND_SLOT_POWER.description"] = "This beast has {Amount} additional Command slot(s).",
        [Prefix + "EXTRA_COMMAND_SLOT_POWER.smartDescription"] = "This beast has {Amount} additional Command slot(s).",

        [Prefix + "BEAR_COMMAND_POWER.title"] = "Bear",
        [Prefix + "BEAR_COMMAND_POWER.description"] = "Has two Command slots.\n[gold]Acts[/gold] once at the end of each turn.\nLike Osty, it will [gold]Die for You[/gold].",
        [Prefix + "BEAR_COMMAND_POWER.smartDescription"] = "Has two Command slots.\n[gold]Acts[/gold] once at the end of each turn.\nLike Osty, it will [gold]Die for You[/gold].",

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
        [Prefix + "COMMAND.description"] = "指令牌可以直接打出，也可以被施加在野兽身上由野兽执行。施加指令照常消耗能量。施加指令和野兽执行指令都不算出牌。",
    };

    public static readonly IReadOnlyDictionary<string, string> KeywordsEng = new Dictionary<string, string>
    {
        [Prefix + "TRIGGER.title"] = "Trigger",
        [Prefix + "TRIGGER.description"] = "When the condition is met, play this card from any pile except the Exhaust Pile.",
        [Prefix + "COMMAND.title"] = "Command",
        [Prefix + "COMMAND.description"] = "Play a Command directly or assign it to a beast to execute. Assigning a Command costs Energy. Neither assigning a Command nor having a beast execute it counts as playing a card.",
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
