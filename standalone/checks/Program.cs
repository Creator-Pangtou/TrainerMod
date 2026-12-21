using System.Numerics;
using System.Reflection;
using HarmonyLib;
using TrainerMod.Content.Cards;
using TrainerMod.Content.Relics;
using TrainerMod.Content.Monsters;
using TrainerMod.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Multiplayer.Serialization;
using MegaCrit.Sts2.Core.Saves.Runs;
var assembly = typeof(TrainerCard).Assembly;
var types=assembly.GetTypes();
void Check(bool ok,string message){if(!ok)throw new Exception(message);}
var cards=types.Where(t=>typeof(TrainerCard).IsAssignableFrom(t)&&!t.IsAbstract).ToArray();
var choices=new HashSet<int>();
int ordinary=0;
foreach(var t in cards){
    ModelDb.Inject(t);
    var c=ModelDb.GetById<CardModel>(ModelDb.GetId(t));
    var card=c.ToMutable();
    string key=TrainerStrings.Prefix+c.Id.Entry;
    foreach(var loc in new[]{TrainerStrings.CardsZhs,TrainerStrings.CardsEng})
        foreach(var suffix in new[]{".title",".description"})Check(loc.ContainsKey(key+suffix),key);
    if(card is BeastChoice beast){
        Check(!card.CanBeGeneratedInCombat && card.Rarity==CardRarity.Token && choices.Add(beast.Bit),key);
        continue;
    }
    ordinary++;
    Check(card.MaxUpgradeLevel==1,key);
    if(card is SnareTrap)Check(card.TargetType==TargetType.AnyEnemy,key);
    card.UpgradeInternal(true);card.FinalizeUpgradeInternal();
    if(card is SnareTrap)Check(card.TargetType==TargetType.AllEnemies,key);
    if(card is ReserveFood)Check(card.DynamicVars["Energy"].IntValue==3,key);
    if(card is GuardMaster)Check(card.DynamicVars.Block.IntValue==6,key);
    if(card is AmbushTrainer)Check(card.DynamicVars["Hits"].IntValue==3,key);
    if(card is SurveyField or SwiftOrders)Check(card.EnergyCost.GetWithModifiers((CostModifiers)0)==0,key);
}
Check(choices.Count==10 && ordinary==27,"pool counts");
Console.WriteLine("PASS: 27 upgrades, 10 non-generatable roster options, bilingual card keys");
foreach(var t in types.Where(t=>typeof(BeastModel).IsAssignableFrom(t)&&!t.IsAbstract)){
    ModelDb.Inject(t);
    var beast=(BeastModel)ModelDb.GetById<MonsterModel>(ModelDb.GetId(t));
    Check(beast.MaxInitialHp>0 && TrainerStrings.MonstersZhs.ContainsKey(TrainerStrings.Prefix+beast.Id.Entry+".name"), t.Name);
}
ModelDb.Inject(typeof(BoneWhistle));
// In a console process the game logger cannot call native Godot. Only cache the relic under test.
ModelIdSerializationCache.CacheSavedPropertiesForTypeDebug(typeof(BoneWhistle));
AccessTools.Field(typeof(ModelIdSerializationCache),"_initialized").SetValue(null,true);
var start=AccessTools.Method(typeof(BoneWhistle),"RewardStart");
var recruit=AccessTools.Method(typeof(BoneWhistle),"Recruit");
RoomType[] rooms=[RoomType.Monster,RoomType.Elite,RoomType.Boss];
int tests=0;
foreach(var i in rooms)foreach(var j in rooms)foreach(var k in rooms){
    if(i==j || i==k || j==k)continue;
    for(int n=0;n<27;n++){
        var w=(BoneWhistle)ModelDb.Relic<BoneWhistle>().MutableClone();
        int picks=n, expected=1, active=1;
        foreach(var room in new[]{i,j,k}){
            int first=(int)start.Invoke(w,[room])!;
            Check(first==1+Array.IndexOf(rooms,room)*3,"tier");
            int bit=1<<(first+picks%3);picks/=3;
            recruit.Invoke(w,[first,bit]);expected|=bit;
            if(BitOperations.PopCount((uint)active)<3)active|=bit;
            recruit.Invoke(w,[first,1<<first]);
            Check((int)start.Invoke(w,[room])! == 0 && (w.RecruitedBeasts|1)==expected && w.ActiveBeasts==active,"repeated tier or overflow");
            var save=SavedProperties.From(w)!;
            w=(BoneWhistle)ModelDb.Relic<BoneWhistle>().MutableClone();
            save.Fill(w);
            Check((w.RecruitedBeasts|1)==expected && w.ActiveBeasts==active,"restore");
        }
        tests++;
    }
}
Console.WriteLine($"PASS: {tests} recruitment paths including save/restore");
var harmony=new Harmony("TrainerMod.legionchecks");
foreach(var t in types.Where(t=>t.GetCustomAttribute<HarmonyPatch>()!=null)){
    harmony.CreateClassProcessor(t).Patch();
    Console.WriteLine("Patched "+t.Name);
}



var powers=types.Where(t=>typeof(PowerModel).IsAssignableFrom(t)&&!t.IsAbstract).ToArray();
foreach(var t in powers){
    ModelDb.Inject(t);
    var icon=(BaseLib.Abstracts.ICustomPower)ModelDb.GetById<PowerModel>(ModelDb.GetId(t));
    Check(icon.CustomPackedIconPath!.EndsWith("missing_power.tres") && icon.CustomBigIconPath!.EndsWith("missing_power.png") && icon.CustomBigBetaIconPath==icon.CustomBigIconPath, t.Name);
}
Console.WriteLine($"PASS: all {powers.Length} Power icons");
foreach(var name in "Bash Break Neutralize Suppress Unleash Protector FallingStar MeteorShower Dualcast Quadcast FoolishShot DivineShot".Split(' '))
    ModelDb.Inject(typeof(CardModel).Assembly.GetType("MegaCrit.Sts2.Core.Models.Cards."+name)!);
var upgrades=MegaCrit.Sts2.Core.Models.Relics.ArchaicTooth.TranscendenceCards;
Check(upgrades.Contains(ModelDb.Card<DeathTrap>())&&!upgrades.Contains(ModelDb.Card<PrimalWildness>()),"ancient");
Console.WriteLine("PASS: ancient upgrade separation");
var change=AccessTools.Method(typeof(BoneWhistle),"SetTeam");
var roster=(BoneWhistle)ModelDb.Relic<BoneWhistle>().MutableClone();
roster.RecruitedBeasts=(1<<2)|(1<<5)|(1<<9);
int valid=0;
for(int mask=0;mask<1024;mask++){
    var old=roster.ActiveBeasts;
    bool allowed=(mask&~(roster.RecruitedBeasts|1))==0 && BitOperations.PopCount((uint)mask) is >=1 and <=3;
    Check((bool)change.Invoke(roster,[mask])! == allowed,"selection");
    Check(roster.ActiveBeasts==(allowed?mask:old),"cancel or invalid");
    if(allowed)valid++;
}
Check(valid==14,"team masks");
Console.WriteLine("PASS: all 1024 team selections");
// A minimal owner without a running scene. Only pure card and power hooks run here.
var owner=(MegaCrit.Sts2.Core.Entities.Players.Player)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(MegaCrit.Sts2.Core.Entities.Players.Player));
var body=new MegaCrit.Sts2.Core.Entities.Creatures.Creature(owner,66,66);
AccessTools.Field(owner.GetType(),"<Creature>k__BackingField").SetValue(owner,body);
PowerModel Attach<T>(int amount) where T:PowerModel {
    var power=ModelDb.Power<T>().ToMutable();
    power.ApplyInternal(body,amount,true);
    return power;
}
var wild=Attach<TrainerMod.Content.Powers.PrimalWildnessPower>(1);
var fore=Attach<TrainerMod.Content.Powers.ForelimbPower>(2);
var claw=ModelDb.Card<AmbushTrainer>().ToMutable();
claw.Owner=owner;
claw.EnergyCost.AddThisTurn(2);
await wild.AfterCardEnteredCombat(claw);
Check(claw.EnergyCost.GetWithModifiers(CostModifiers.Local)==2,"preserve local modifiers");
await fore.AfterCardEnteredCombat(claw);
Check(claw.DynamicVars["Hits"].IntValue==4,"added hits");
claw.UpgradeInternal(true);
await fore.AfterCardEnteredCombat(claw);
Check(claw.DynamicVars["Hits"].IntValue==5,"upgraded and stacked hits");
var guard=ModelDb.Card<GuardMaster>().ToMutable();
guard.Owner=owner;
await wild.AfterCardEnteredCombat(guard);
Check(guard.EnergyCost.GetWithModifiers(CostModifiers.Local)==1,"non-attack cost");
Console.WriteLine("PASS: base cost, local modifiers, skill costs and Claw Flurry hits");


// Keep real card preview creation and upgrade logic, bypass the scene-only localization service.
harmony.Patch(AccessTools.Method(typeof(MegaCrit.Sts2.Core.Localization.LocString),"GetRawText"),
    prefix:new HarmonyMethod(typeof(OfflineHover),nameof(OfflineHover.Raw)));
harmony.Patch(AccessTools.Method(typeof(MegaCrit.Sts2.Core.HoverTips.HoverTipFactory),"FromKeyword"),
    prefix:new HarmonyMethod(typeof(OfflineHover),nameof(OfflineHover.Keyword)));
foreach (bool upgraded in new[]{false,true})
foreach (var origin in new CardModel[]{ModelDb.Card<ForelimbTraining>(),ModelDb.Card<SharpClaw>()}){
    var sample=origin.ToMutable();
    if(upgraded){ sample.UpgradeInternal(true); sample.FinalizeUpgradeInternal(); }
    var preview=sample.HoverTips.OfType<MegaCrit.Sts2.Core.HoverTips.CardHoverTip>().Single().Card;
    bool plus=upgraded && origin is SharpClaw;
    Check(preview is AmbushTrainer && preview.IsUpgraded==plus && preview.DynamicVars["Hits"].IntValue==(plus?3:2),"Claw Flurry preview");
    Check(TrainerStrings.CardsZhs[TrainerStrings.Prefix+origin.Id.Entry+".description"].Contains("[gold]连爪"),"highlight");
}
Console.WriteLine("PASS: four Claw Flurry card previews and gold markup");
static class OfflineHover {
    public static bool Raw(ref string __result){__result="";return false;}
    public static bool Keyword(ref MegaCrit.Sts2.Core.HoverTips.IHoverTip __result){
        __result=default(MegaCrit.Sts2.Core.HoverTips.HoverTip);return false;
    }
}
