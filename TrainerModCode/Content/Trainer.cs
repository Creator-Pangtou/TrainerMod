using System.Collections.Generic;
using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.PotionPools;
using MegaCrit.Sts2.Core.Models.RelicPools;
using TrainerMod.Content.Cards;
using TrainerMod.Content.Relics;

namespace TrainerMod.Content;

/// <summary>
/// 驯兽师（Trainer）。
///
/// ## 为什么继承 <see cref="PlaceholderCharacterModel"/> 而不是原版 <c>CharacterModel</c>
///  · 构造时 `CustomContentDictionary.AddCharacter(this)` 自动进角色列表 —— 不再需要旧代码那个
///    往 `ModelDb.AllCharacters` 里塞人的 `RosterPatch`（全局补丁，合并进主模组时要删）。
///  · 独立版使用专属战斗、选人、商店和休息处美术，多人手型也使用专属贴图，音效沿用原版角色，
///    只要改 <see cref="PlaceholderID"/> 一处，不用再写"把路径里的 trainer 替换成 necrobinder"
///    那种全局字符串补丁（旧 `AssetRedirect` 会波及其它模组）。
///
/// ## ID 与本地化
/// 命名空间首段是 `TrainerMod` → 模型 ID 前缀 `TRAINERMOD-`，
/// 角色 ID = `TRAINERMOD-TRAINER`，本地化键 = `TRAINERMOD-TRAINER.title` 等
/// （见 <see cref="Localization.TrainerStrings"/>）。
/// 合编保留 TrainerMod 命名空间，避免改变模型、关键词和牌堆 ID。
/// </summary>
public sealed class Trainer : PlaceholderCharacterModel
{
    /// <summary>借哪一位原版角色的美术/音效。目前借亡灵契约师（宠物机制最接近）。</summary>
    public override string PlaceholderID => "necrobinder";

    public static readonly Color ThemeBrown = new("96603C");
    public override Color NameColor => ThemeBrown;

#if TRAINER_INTEGRATED
#if TRAINER_115
    internal const string ResourceRoot = "res://TrainerMod";
    private const string SelectDir = ResourceRoot + "/images/char_select/trainer/";
    public override string CustomCharacterSelectIconPath => SelectDir + "char_select.png";
    public override string CustomIconTexturePath => SelectDir + "character_icon.png";
    public override string CustomIconOutlineTexturePath => SelectDir + "character_icon_outline.png";
    public override string CustomIconPath => ResourceRoot + "/scenes/char_icon_trainer.tscn";
    private const string HandDir = ResourceRoot + "/images/hands/";
    public override string CustomArmPointingTexturePath => HandDir + "point.png";
    public override string CustomArmRockTexturePath => HandDir + "rock.png";
    public override string CustomArmScissorsTexturePath => HandDir + "scissors.png";
    public override string CustomArmPaperTexturePath => HandDir + "paper.png";
    public override string CustomMerchantAnimPath => ResourceRoot + "/scenes/trainer_merchant.tscn";
    public override string CustomRestSiteAnimPath => ResourceRoot + "/scenes/trainer_rest_site.tscn";
    public override string CustomCharacterSelectBg => ResourceRoot + "/scenes/char_select_bg_trainer.tscn";
    public override string CustomCharacterSelectTransitionPath => ResourceRoot + "/transitions/trainer.tres";
    internal const string SelectEvent = "event:/sfx/characters/trainermod-trainer/trainermod-trainer_select";
    public override string CharacterSelectSfx => SelectEvent;
    internal const string TransitionEvent = "event:/sfx/characters/trainermod-trainer/trainermod-trainer_transition";
    public override string CharacterTransitionSfx => TransitionEvent;
#else
    internal const string ResourceRoot = StS2Mod.StS2ModCode.MainFile.ResPath;
#endif
    internal const string EnergyDir = ResourceRoot + "/images/charui/trainer/";
#if TRAINER_115
    internal const string InlineEnergyPath = EnergyDir + "text_energy.res";
#else
    internal const string InlineEnergyPath = EnergyDir + "text_energy.png";
#endif
    public override string CustomEnergyCounterPath =>
        ResourceRoot + "/scenes/energy_counter_trainer.tscn";
#endif

    public override CharacterGender Gender => CharacterGender.Feminine;

    protected override CharacterModel? UnlocksAfterRunAs => null;

    public override int StartingHp => 60;

    public override int StartingGold => 99;

    public override int MaxEnergy => 3;

    public override CardPoolModel CardPool => ModelDb.CardPool<TrainerCardPool>();

    public override RelicPoolModel RelicPool => ModelDb.RelicPool<TrainerRelicPool>();

    public override PotionPoolModel PotionPool => ModelDb.PotionPool<TrainerPotionPool>();

    /// <summary>初始牌组：4 打击 4 防御 1 连爪 1 诱捕陷阱。</summary>
    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<StrikeTrainer>(),
        ModelDb.Card<StrikeTrainer>(),
        ModelDb.Card<StrikeTrainer>(),
        ModelDb.Card<StrikeTrainer>(),
        ModelDb.Card<DefendTrainer>(),
        ModelDb.Card<DefendTrainer>(),
        ModelDb.Card<DefendTrainer>(),
        ModelDb.Card<DefendTrainer>(),
        ModelDb.Card<AmbushTrainer>(),
        ModelDb.Card<SnareTrap>(),
    ];

    /// <summary>初始遗物：骨哨。⚠️ 不能为空 —— 选人界面无保护地取 [0]。</summary>
    public override IReadOnlyList<RelicModel> StartingRelics => [ModelDb.Relic<BoneWhistle>()];

    public override float AttackAnimDelay => 0.15f;

#if TRAINER_115
    public override float CastAnimDelay => .65f;
    public override float DeathAnimTime => 2.04f;
    // Outside combat NGameOverScreen addresses this Spine clip directly.
    internal const string DeathClip = "die";
    public override MegaCrit.Sts2.Core.Nodes.Combat.NCreatureVisuals? CreateCustomVisuals()
        // Idle helm pivot is 930 source units above ground. Match the standing heroes'
        // head level (~225), with the feet lifted independently of the health bar.
        => TrainerMod.UI.CombatVisuals.Create("trainer", .235f, 218, 278, offsetY: -5);
    public override MegaCrit.Sts2.Core.Animation.CreatureAnimator? SetupCustomAnimationStates(
        MegaCrit.Sts2.Core.Bindings.MegaSpine.MegaSprite controller)
    {
        if (!controller.HasAnimation(DeathClip)) return null;
        var animator = SetupAnimationState(controller, "idle_loop", DeathClip, false, "hurt", false, "attack", false, "cast", false);
        animator.AddAnyState("PowerUp", new MegaCrit.Sts2.Core.Animation.AnimState("cast")
            { NextState = new MegaCrit.Sts2.Core.Animation.AnimState("idle_loop", true) });
        return animator;
    }
#else
    public override float CastAnimDelay => 0.4f;
#endif

    public override Color EnergyLabelOutlineColor => new("492918FF");

    public override Color DialogueColor => new("69432C");

    public override Color MapDrawingColor => ThemeBrown;

    public override Color RemoteTargetingLineColor => new("D89E69FF");

    public override Color RemoteTargetingLineOutline => new("492918FF");
}
