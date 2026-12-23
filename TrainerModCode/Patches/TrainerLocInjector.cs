using System;
using System.Collections.Generic;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Logging;
using TrainerMod.Localization;

namespace TrainerMod.Patches;

/// <summary>
/// 把 <see cref="TrainerStrings"/> 的文案并进游戏的本地化表。
///
/// 覆盖 7 张表：`cards` / `relics` / `characters` / `monsters` / `powers` / `card_keywords` / `ancients`。
/// **按语言缓存**（`LocManager.Language` 变了才重新注入），
/// 因为 `LocManager.SetLanguage` 会整表替换（`_tables = tables`），
/// 只在 `Initialize` 注入一次的话，游戏内切语言后所有自定义文案会变回原始 key。
///
/// 合编版也依赖此注入器。只有将文案写入实际打包的 JSON 后，才能移除
/// 本文件和三个 `Loc*Patch`。
/// </summary>
internal static class TrainerLocInjector
{
    private static readonly string[] TableNames =
    [
        "cards", "relics", "characters", "monsters", "powers", "card_keywords", "ancients", "rest_site_ui",
    ];

    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<LocTable, string> InjectedLanguage = new();

    public static void Inject()
    {
        try
        {
            var manager = LocManager.Instance;
            if (manager == null) return;

            foreach (string table in TableNames)
            {
                try
                {
                    Ensure(manager, table, manager.GetTable(table));
                }
                catch (Exception e)
                {
                    Log.Warn($"[TrainerMod] loc table '{table}' not ready: {e.Message}", 2);
                }
            }
        }
        catch (Exception e)
        {
            Log.Warn("[TrainerMod] localization injection failed: " + e.Message, 2);
        }
    }

    public static void Ensure(LocManager manager, string tableName, LocTable table)
    {
        try
        {
            if (table == null || manager == null) return;

            string language = manager.Language ?? string.Empty;
            if (InjectedLanguage.TryGetValue(table, out string? injected) && injected == language) return;

            var entries = EntriesFor(tableName, TrainerStrings.IsChinese(language));
            if (entries == null) return;

            table.MergeWith(new Dictionary<string, string>(entries));
            InjectedLanguage.AddOrUpdate(table, language);
        }
        catch (Exception e)
        {
            Log.Warn($"[TrainerMod] failed to inject loc table '{tableName}': {e.Message}", 2);
        }
    }

    private static IReadOnlyDictionary<string, string>? EntriesFor(string tableName, bool chinese)
    {
        return tableName switch
        {
            "rest_site_ui" => new Dictionary<string, string>
            {
                ["OPTION_TRAINER_LEGION.name"] = chinese ? "整备" : "Prepare",
                ["OPTION_TRAINER_LEGION.description"] = chinese ? "选择1至3只野兽上阵，调整前排、中排和后排。免费，可反复调整，不消耗休息机会。" : "Choose 1 to 3 beasts and set their positions. Free and repeatable. Does not spend your rest action."
            },
            "cards" => chinese ? TrainerStrings.CardsZhs : TrainerStrings.CardsEng,
            "relics" => chinese ? TrainerStrings.RelicsZhs : TrainerStrings.RelicsEng,
            "characters" => chinese ? TrainerStrings.CharactersZhs : TrainerStrings.CharactersEng,
            "monsters" => chinese ? TrainerStrings.MonstersZhs : TrainerStrings.MonstersEng,
            "powers" => chinese ? TrainerStrings.PowersZhs : TrainerStrings.PowersEng,
            "card_keywords" => chinese ? TrainerStrings.KeywordsZhs : TrainerStrings.KeywordsEng,
            "ancients" => chinese ? TrainerStrings.AncientsZhs : TrainerStrings.AncientsEng,
            _ => null,
        };
    }
}
