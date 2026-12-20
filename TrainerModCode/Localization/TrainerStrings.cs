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
        [Prefix + "WAKE.title"] = "唤醒",
        [Prefix + "WAKE.description"] = "没有同种野兽时，召唤一只野兽。",
        [Prefix + "ACT.title"] = "行动",
        [Prefix + "ACT.description"] = "野兽依次执行其所有指令栏中的指令。",

        [Prefix + "SLOT_EMPTY.title"] = "指令栏位",
        [Prefix + "SLOT_EMPTY.description"] = "花费能量将指令牌拖入以指令野兽。\n可以替换指令，被替换的指令会回到手牌。",

        //多栏位野兽（熊）全满时的选牌提示
        [Prefix + "DELIVER_REPLACE.prompt"] = "选择一个指令替换",

        [Prefix + "STRIKE_TRAINER.title"] = "打击",
        [Prefix + "STRIKE_TRAINER.description"] = "造成{Damage:diff()}点伤害。",

        [Prefix + "DEFEND_TRAINER.title"] = "防御",
        [Prefix + "DEFEND_TRAINER.description"] = "获得{Block:diff()}点[gold]格挡[/gold]。",

        [Prefix + "SNARE_TRAP.title"] = "诱捕陷阱",
        [Prefix + "SNARE_TRAP.description"] = "给予所有敌人1层[gold]易伤[/gold]。",

        [Prefix + "BLOOD_RITE.title"] = "血祭",
        [Prefix + "BLOOD_RITE.description"] = "使任意目标失去一半当前生命值，并使其获得3点[gold]力量[/gold]和[gold]敏捷[/gold]。",

        [Prefix + "AMBUSH_TRAINER.title"] = "连爪",
        [Prefix + "AMBUSH_TRAINER.description"] = "[gold]指令[/gold]。\n造成{Damage:diff()}点伤害{Hits:diff()}次。",

        [Prefix + "GUARD_MASTER.title"] = "护主",
        [Prefix + "GUARD_MASTER.description"] = "[gold]指令[/gold]。\n驯兽师获得{Block:diff()}点[gold]格挡[/gold]。",

        [Prefix + "HAWK_CIRCLE.title"] = "飞鹰盘旋",
        [Prefix + "HAWK_CIRCLE.description"] = "[gold]唤醒[/gold]1只[gold]鹰[/gold]。\n将一张随机{IfUpgraded:show:[green]已升级的[/green]}[gold]指令[/gold]牌加入你的手牌。",


        [Prefix + "BEAR_STOMP.title"] = "巨熊重踏",
        [Prefix + "BEAR_STOMP.description"] = "[gold]唤醒[/gold]一只[gold]熊[/gold]。",

        [Prefix + "FERVOR.title"] = "亢奋",
        [Prefix + "FERVOR.description"] = "选择一只野兽，它每次执行[gold]指令[/gold]时，多执行一次。",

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
        [Prefix + "SNARE_TRAP.description"] = "Apply 1 [gold]Vulnerable[/gold] to ALL enemies.",

        [Prefix + "BLOOD_RITE.title"] = "Blood Rite",
        [Prefix + "BLOOD_RITE.description"] = "Any target loses half its current HP and gains 3 [gold]Strength[/gold] and 3 [gold]Dexterity[/gold].",

        [Prefix + "AMBUSH_TRAINER.title"] = "Claw Flurry",
        [Prefix + "AMBUSH_TRAINER.description"] = "[gold]Command[/gold].\nDeal {Damage:diff()} damage {Hits:diff()} times.",

        [Prefix + "GUARD_MASTER.title"] = "Guard Master",
        [Prefix + "GUARD_MASTER.description"] = "[gold]Command[/gold].\nThe Trainer gains {Block:diff()} [gold]Block[/gold].",

        [Prefix + "HAWK_CIRCLE.title"] = "Hawk Circle",
        [Prefix + "HAWK_CIRCLE.description"] = "[gold]Awaken[/gold] a [gold]Hawk[/gold].\nAdd a random {IfUpgraded:show:[green]upgraded[/green] }[gold]Command[/gold] card to your hand.",


        [Prefix + "BEAR_STOMP.title"] = "Bear Stomp",
        [Prefix + "BEAR_STOMP.description"] = "[gold]Awaken[/gold] a [gold]Bear[/gold].",

        [Prefix + "FERVOR.title"] = "Fervor",
        [Prefix + "FERVOR.description"] = "Choose a beast. It executes its [gold]Command[/gold] one additional time.",

        [Prefix + "BEAST_WITHIN.title"] = "Beast Within",
        [Prefix + "BEAST_WITHIN.description"] = "[gold]Command[/gold].\nGain {StrengthPower:diff()} [gold]Strength[/gold].\nGain {DexterityPower:diff()} [gold]Dexterity[/gold].",

        [Prefix + "ADVANCE.title"] = "Advance",
        [Prefix + "ADVANCE.description"] = "[gold]Command[/gold].\nAll beasts [gold]Act[/gold] once.\nAdvance is not executed.",

        [Prefix + "EMERGENCY_EVASION.title"] = "Emergency Evasion",
        [Prefix + "EMERGENCY_EVASION.description"] = "Gain {BufferPower:diff()} [gold]Buffer[/gold].\n[gold]Trigger[/gold]: An incoming attack would deal at least {Threshold:diff()} damage in a single hit before Block.",

        [Prefix + "ALL_OUT_ATTACK.title"] = "All-Out Attack",
        [Prefix + "ALL_OUT_ATTACK.description"] = "[gold]Command[/gold].\nThe Trainer gains {Energy:energyIcons()}.\nAll allies gain {StrengthPower:diff()} [gold]Strength[/gold] this turn.",
    };

    public static readonly IReadOnlyDictionary<string, string> RelicsZhs = new Dictionary<string, string>
    {
        [Prefix + "BONE_WHISTLE.title"] = "骨哨",
        [Prefix + "BONE_WHISTLE.description"] = "战斗开始时，[gold]唤醒[/gold]一只[gold]狼[/gold]。",
        [Prefix + "BONE_WHISTLE.flavor"] = "用兽骨削成的哨子。吹响它，同行的野兽就会应声而来。",
    };

    public static readonly IReadOnlyDictionary<string, string> RelicsEng = new Dictionary<string, string>
    {
        [Prefix + "BONE_WHISTLE.title"] = "Bone Whistle",
        [Prefix + "BONE_WHISTLE.description"] = "At the start of combat, [gold]Awaken[/gold] a [gold]Wolf[/gold].",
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
        [Prefix + "TRAINER.description"] = "与野兽同行的猎人。她能把指令牌交给野兽，让野兽替她出手。",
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
        [Prefix + "WOLF_MODEL.name"] = "狼",
        [Prefix + "HAWK_MODEL.name"] = "鹰",
        [Prefix + "BEAR_MODEL.name"] = "熊",
    };

    public static readonly IReadOnlyDictionary<string, string> MonstersEng = new Dictionary<string, string>
    {
        [Prefix + "WOLF_MODEL.name"] = "Wolf",
        [Prefix + "HAWK_MODEL.name"] = "Hawk",
        [Prefix + "BEAR_MODEL.name"] = "Bear",
    };

    public static readonly IReadOnlyDictionary<string, string> PowersZhs = new Dictionary<string, string>
    {
        //野兽身上的状态图标（设计稿「野兽」条目原文）
        [Prefix + "WOLF_COMMAND_POWER.title"] = "狼",
        [Prefix + "WOLF_COMMAND_POWER.description"] = "拥有一个指令栏位。\n每回合开始时，[gold]行动[/gold]一次。",
        [Prefix + "WOLF_COMMAND_POWER.smartDescription"] = "拥有一个指令栏位。\n每回合开始时，[gold]行动[/gold]一次。",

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
        [Prefix + "WOLF_COMMAND_POWER.title"] = "Wolf",
        [Prefix + "WOLF_COMMAND_POWER.description"] = "Has one Command slot.\n[gold]Acts[/gold] once at the start of each turn.",
        [Prefix + "WOLF_COMMAND_POWER.smartDescription"] = "Has one Command slot.\n[gold]Acts[/gold] once at the start of each turn.",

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
        [Prefix + "ALL_OUT_ATTACK_STRENGTH_POWER.description"] = "Gain {StrengthPower:diff()} Strength this turn.",
        [Prefix + "ALL_OUT_ATTACK_STRENGTH_POWER.smartDescription"] = "Gain {StrengthPower:diff()} Strength this turn.",
    };

    public static readonly IReadOnlyDictionary<string, string> KeywordsZhs = new Dictionary<string, string>
    {
        [Prefix + "TRIGGER.title"] = "触发",
        [Prefix + "TRIGGER.description"] = "当满足条件时，从消耗堆以外的任意牌堆打出该牌。",
        [Prefix + "COMMAND.title"] = "指令",
        [Prefix + "COMMAND.description"] = "指令牌可以直接打出，也可以被施加在野兽身上由野兽执行，施加指令也会消耗能量。",
    };

    public static readonly IReadOnlyDictionary<string, string> KeywordsEng = new Dictionary<string, string>
    {
        [Prefix + "TRIGGER.title"] = "Trigger",
        [Prefix + "TRIGGER.description"] = "When the condition is met, play this card from any pile except the Exhaust Pile.",
        [Prefix + "COMMAND.title"] = "Command",
        [Prefix + "COMMAND.description"] = "Play a Command directly or assign it to a beast to execute. Assigning a Command also costs Energy.",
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
