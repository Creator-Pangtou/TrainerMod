using System.Numerics;
using TestCreature = MegaCrit.Sts2.Core.Entities.Creatures.Creature;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.Commands;
using Tangled = MegaCrit.Sts2.Core.Models.Powers.TangledPower;
using System.Reflection;
using HarmonyLib;
using TrainerMod.Content.Cards;
using TrainerMod.Content.Relics;
using TrainerMod.Content.Monsters;
using TrainerMod.Localization;
using TrainerMod.Systems;
using TrainerMod.Content.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Multiplayer.Serialization;
using MegaCrit.Sts2.Core.Saves.Runs;
var assembly = typeof(TrainerCard).Assembly;
var types=assembly.GetTypes();
void Check(bool ok,string message){if(!ok)throw new Exception(message);}
foreach (bool paired in new[]{false,true})
foreach (bool slot in new[]{false,true})
{
    var hawk = BeastLayout.FlyingOffset(true, paired, slot);
    var stitched = BeastLayout.FlyingOffset(false, paired, slot, true);
    Check(stitched.Y == -380f && stitched.Y+32 <= -295-36, "stitched flight height");
    // Reference battle at 1440p: previous slot top 11px, relic bottom 83px, HP bar bottom 404px.
    float shift = (hawk.Y + 380f) * (1440f / 1080f);
    Check(11f + shift >= 83f + 12f, "hawk slot below relics");
    Check(404f + shift <= 504f - 12f, "hawk HP bar above trainer helm");
    Check(hawk.X <= -150 && stitched.X >= 150, "clear central lane");
    if (paired) Check(stitched.X-hawk.X >= 320f, "wing clearance");
    if (slot) Check(stitched.X >= 190, "player command slot");
}
Console.WriteLine("PASS: flying anchors");
Check(BeastLayout.FlyingOffset(true,true,false,true).X > BeastLayout.FlyingOffset(false,true,false,false).X,"front flyer on right");
foreach (var (left,right) in new[]{(480f,480f),(640f,320f),(720f,240f),(870f,90f),(360f,600f),(380f,380f)})
for (int count=1;count<=3;count++)
for (int e=-1;e<count;e++)
{
    var x=Enumerable.Range(0,count).Select(i=>BeastLayout.RankedGround(i,count,left,right,e).X).ToArray();
    Check(x.SequenceEqual(x.OrderDescending()),"right-to-left order");
    for (int i=0;i<count;i++)
        Check(BeastLayout.IsNearRight(new BeastLayout.Place(i,count,e),x[i]) ==
            (x[i]>0 && x.Any(other=>other>x[i])),"only the nearer of two right beasts draws in front");
    var centers=x.Append(0f).Order().ToArray();
    Check(centers.Zip(centers.Skip(1)).All(pair=>pair.Second-pair.First>=104),"command and meter clearance");
    Check(x.All(v=>v-48>=-left && v+48<=right),"slots on friendly side");
    if(left==480 && count<3)Check(x[0]==184 && (count<2 || x[1]<0),"near right then left");
    if(left==480)Check(x.Select((v,i)=>v+(i==e?183:136)).All(edge=>edge<=right),"full team fits screenshot");
}
Console.WriteLine("PASS: right-to-left ground and flying lanes, near right and clearance");
var cards=types.Where(t=>typeof(TrainerCard).IsAssignableFrom(t)&&!t.IsAbstract).ToArray();
string[] recruitIds = ["wolf","rat","turtle","rabbit","hawk","stitched","fox","bear","lion","elephant"];
foreach (var loc in new[] { TrainerStrings.CardsZhs, TrainerStrings.CardsEng })
foreach (var (key, text) in loc.Where(pair => pair.Key.EndsWith(".description")))
{
    Check(!text.Contains("{[gold]"), $"Markup in variable name: {key}");
    Check(!System.Text.RegularExpressions.Regex.IsMatch(text, @"。(?!\n|\{InCombat:\n|$)|\. +|\n\n|\n\z"),
        $"Check sentence breaks: {key}");
}
Console.WriteLine("PASS: bilingual card description line breaks");
foreach(var loc in new[]{TrainerStrings.CardsZhs,TrainerStrings.CardsEng})
    foreach(var ui in new[]{"RECRUIT.prompt", "TEAM.prompt", "TEAM.view", "TEAM.tooltip", "TEAM.swap", "TEAM.close", "TEAM.inspect", "TEAM.reserve", "TEAM.active", "TEAM.rank1.title", "TEAM.rank2.title", "TEAM.rank3.title", "TEAM.rank1.bonus", "TEAM.rank2.bonus", "TEAM.rank3.bonus", "TEAM.rank1.description", "TEAM.rank2.description", "TEAM.rank3.description"})
        Check(!string.IsNullOrWhiteSpace(loc[TrainerStrings.Prefix+ui]),ui);
for(int count=1;count<=4;count++)
foreach(float width in new float[]{1120,1280,1600,1920}) {
    var x=Enumerable.Range(0,count).Select(i=>TrainerMod.UI.BeastFormation.RowX(width,count,i)).ToArray();
    Check(Math.Abs(x[0]+x[^1]-width)<.01f && x[0]>=149.9f, "centered formation");
    for(int i=1;i<count;i++)Check(x[i]-x[i-1]>270,"hover spacing");
}
var swapCenter=TrainerMod.UI.BeastFormation.SwapPosition(new Godot.Vector2(684,300),new Godot.Vector2(342,300))+new Godot.Vector2(30,25);
Check(swapCenter==new Godot.Vector2(513,300),"swap button centered between team members");
Console.WriteLine("PASS: formation layout at four widths and swap button center");
// Check the actual display variables as well as the values used for resolution.
void CheckCombatText(CardModel card, string key, bool upgraded)
{
    if(card.DynamicVars.TryGetValue("Block",out _) || card.DynamicVars.TryGetValue("CalculatedBlock",out _))
        Check(card.GainsBlock,key+" missing block metadata");
    foreach(var loc in new[]{TrainerStrings.CardsZhs,TrainerStrings.CardsEng}){
        var desc=loc[key+".description"].Replace("[gold]","").Replace("[/gold]","");
        Check(!System.Text.RegularExpressions.Regex.IsMatch(desc,@"\{IfUpgraded:show:\d"), key+" literal upgrade amount");
        Check(!System.Text.RegularExpressions.Regex.IsMatch(desc,
            @"(?:\d+|\{IfUpgraded:[^{}]+\})\s*(?:点(?:伤害|格挡)|damage\b|Block\b)|伤害\d+次|damage (?:twice|\d+ times)"),key+" literal combat value");
        foreach(string name in new[]{"Damage","Block","Hits","CalculatedDamage","CalculatedBlock"})
            if(card.DynamicVars.TryGetValue(name,out var _))
                Check(desc.Contains("{"+name+":diff()}"),key+" missing "+name);
    }
    void Stat(string name,int normal,int plus){
        var value=card.DynamicVars[name];
        int expected=upgraded?plus:normal;
        Check(value.BaseValue==expected && value.PreviewValue==expected,
            $"{key} {name} expected {expected}, got {value.BaseValue}/{value.PreviewValue}");
        foreach(var loc in new[]{TrainerStrings.CardsZhs,TrainerStrings.CardsEng})
            Check(loc[key+".description"].Contains("{"+name+":diff()}"),key+" unbound "+name);
    }
    switch(card){
        case StrangleTrainer: Stat("Damage",10,10);Stat("Multiplier",2,3);break;
        case FollowUpTrainer: Stat("Damage",11,15);break;
        case RoarTrainer: Stat("Damage",10,12);break;
        case StrikeTrainer: Stat("Damage",6,9);break;
        case BlastTrap: Stat("Damage",5,7);break;
        case AmbushTrainer: Stat("Damage",3,3);Stat("Hits",2,3);break;
        case SharpClaw: Stat("Damage",2,2);Stat("Hits",2,2);break;
        case AssaultTrainer: Stat("Damage",4,5);Stat("Hits",2,2);Stat("Cards",1,2);break;
        case MercilessLash: Stat("Damage",14,18);Stat("Instinct",1,2);break;
        case QuicksandTrainer: Stat("Weak",1,2);break;
        case RushTrainer: Stat("Cards",2,3);break;
        case SurvivalTrainer: Stat("Bonus",2,3);break;
        case StoneToss: Stat("Amount",4,6);break;
        case PrimalForm: Stat("Instinct",3,4);break;
        case DeathTrap: Stat("Amount",1,2);break;
        case Pursuit: Stat("Turns",2,3);break;
        case ForelimbTraining: Stat("ExtraHits",1,2);break;
        case SwiftOrders: Stat("Instinct",3,4);break;
        case IceTrap: Stat("StrengthLoss",3,4);break;
        case WatchFire: Stat("Amount",1,1);break;
        case TripwireHook: Stat("Damage",8,11);break;
        case RendTrainer: Stat("Damage",5,8);break;
        case RecklessChargeTrainer: Stat("Damage",11,15);break;
        case ChainTrap: Stat("Damage",4,5);Stat("Block",4,5);break;
        case VolleyTrainer:
            Check(card.DynamicVars.CalculationBase.IntValue==5,key);
            Stat("ExtraDamage",2,3);
            foreach(var loc in new[]{TrainerStrings.CardsZhs,TrainerStrings.CardsEng}){
                var text=loc[key+".description"];
                Check(text.Split('\n')[0].Contains("{CalculatedDamage:diff()}") && !text.Contains("{InCombat:"),key+" inline damage");
            }
            break;
        case LandMineTrainer: Stat("Damage",10,14);Check(card.EnergyCost.Canonical==3,key);break;
        case GatherStrengthTrainer: Stat("Block",2,2);Check(TrainerCommandCard.UsesSlotDrop(card) && card.Rarity==CardRarity.Common,key);break;
        case Advance: Check(card.EnergyCost.CostsX && card.Keywords.Contains(CardKeyword.Retain)==upgraded,key);break;
        case InspectTrainer: Check(card.Rarity==CardRarity.Rare && card.Keywords.Contains(TrainerMod.Keywords.TrainerKeywords.Trigger) && card.Keywords.Contains(CardKeyword.Retain)==upgraded,key);break;
        case SpurBeast: Stat("Cards",3,4);break;
        case FeedBeasts: Stat("StrengthPower",4,6);break;
        case WoundedBeast: Stat("HpLoss",3,2);Stat("StrengthPower",2,2);break;
        case ExcitementTrainer: Stat("Executions",4,3);break;
        case BoulderTrapTrainer: Stat("Damage",5,8);Stat("StrengthPower",1,1);break;
        case CullTrainer: Stat("Damage",16,20);break;
        case DefendTrainer or FallBackTrainer: Stat("Block",5,8);break;
        case SelfBind: Stat("Block",11,14);break;
        case GuardMaster: Stat("Block",4,6);break;
        case ReadyTrainer: Stat("Block",3,3);Stat("Plays",4,3);break;
        case HeavyWhipTrainer: Stat("Damage",14,18);break;
        case LeadPackTrainer: Stat("Block",7,10);break;
        case TimedDynamiteTrainer: Stat("Damage",40,50);break;
        case ToughHideTrainer: Stat("Block",10,10);Stat("Bonus",10,15);break;
        case TakeCoverTrainer: Stat("CalculationExtra",6,8);break;
        case HarvestTrainer: Stat("Block",10,13);break;
        case PatienceTrainer: Stat("Block",12,16);break;
        case TailwindTrainer: Stat("Block",6,9);break;
        case PreparedTrainer: Stat("Block",8,10);break;
        case MusterTrainer: Stat("Block",8,8);break;
        case FeastTrainer: Stat("Block",4,5);break;
        case RelentlessTrainer: Stat("Block",2,3);break;
    }
}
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
        {
            int index=BitOperations.Log2((uint)beast.Bit);
            Check(TrainerMod.UI.BeastLighting.Tier(beast)==(index<=3?0:index<=6?1:2),key+" lighting");
            var art=TrainerMod.UI.BeastRecruitment.Art(beast);
            Check(art.Id==recruitIds[BitOperations.Log2((uint)beast.Bit)] && art.Scale>0 && art.Flying==(beast is HawkChoice or StitchedChoice),key);
            Check(TrainerMod.UI.BeastRecruitment.Key(beast)==key && key==TrainerStrings.Prefix+art.Id.ToUpperInvariant()+"_CHOICE",key);
        }
        Check(!card.CanBeGeneratedInCombat && card.Rarity==CardRarity.Token && choices.Add(beast.Bit),key);
        continue;
    }
    ordinary++;
    if (card is InspireTrainer or RoarTrainer)
        Check(TrainerCommandCard.UsesSlotDrop(card) && card.IsValidTarget(null), key+" command and direct play");
    if (card is StrangleTrainer) Check(card.Keywords.Contains(CardKeyword.Exhaust),key+" exhaust");
    if (card is BattleFuryTrainer) Check(card.MultiplayerConstraint==CardMultiplayerConstraint.SingleplayerOnly,key+" singleplayer");
    if(card is AllOutAttack){
        Check(TrainerCommandCard.UsesSlotDrop(card) && card.TargetType==TargetType.AllAllies && card.IsValidTarget(null),"All Out Attack must play without a target");
        Check(TrainerCard.CanTargetBeasts(card) && card.DynamicVars.Strength.BaseValue==2,key);
    }
    if(card is RendTrainer)Check(card.DynamicVars.Damage.IntValue==5 && !card.CanonicalKeywords.Contains(CardKeyword.Exhaust),key);
    if(card is RecklessChargeTrainer)Check(card.DynamicVars.Damage.IntValue==11 && card.EnergyCost.GetWithModifiers((CostModifiers)0)==2,key);
    if(card is ToughHideTrainer hide)Check(hide.BeastBlock==20 && hide.DynamicVars.Block.IntValue==10 && hide.CanonicalKeywords.Contains(CardKeyword.Exhaust),key);
    if(card is ExcitementTrainer)Check(card.Rarity==CardRarity.Rare,key);
    if(card is ReflexTrainer)Check(card.DynamicVars["Amount"].IntValue==1,key);
    if(card is HandsOnTrainer)Check(card.DynamicVars["Amount"].IntValue==2,key);
    if(card is SurveyField)Check(card.CanonicalKeywords.Contains(TrainerMod.Keywords.TrainerKeywords.Trigger),key);
    if(card is FeedBeasts or TakeCoverTrainer)
        Check(card.Rarity==CardRarity.Uncommon && card.Type==CardType.Skill &&
              card.EnergyCost.GetWithModifiers((CostModifiers)0)==1,key);
    if(card is TakeCoverTrainer){
        Check(card.GainsBlock && card.DynamicVars.CalculationBase.IntValue==0 && card.DynamicVars.CalculationExtra.IntValue==6,key);
        foreach(var loc in new[]{TrainerStrings.CardsZhs,TrainerStrings.CardsEng})
            Check(loc[key+".description"].Contains("{InCombat:\n") && loc[key+".description"].Contains("{CalculatedBlock:diff()}"),"combat block preview");
    }
    if(card is ReserveFood)Check(card.DynamicVars["Energy"].IntValue==1,key);
    if(card is SelfBind)Check(card.DynamicVars.Block.IntValue==11,key);
    Check(card.MaxUpgradeLevel==1,key);
    if(card is SnareTrap)Check(card.TargetType==TargetType.AnyEnemy,key);
    if(card is CullTrainer)Check(!TrainerMod.Keywords.TrainerKeywords.IsCommand(card) && !TrainerCommandCard.UsesSlotDrop(card) && card.DynamicVars.Damage.IntValue==16,key);
    if(card is SetTrapsTrainer)Check(card.Keywords.Contains(CardKeyword.Ethereal),key);
    if(card is LandMineTrainer or LightFuseTrainer)
        Check(card.Keywords.Contains(CardKeyword.Exhaust) && !card.Keywords.Contains(CardKeyword.Retain),key);
    if(card is SpurBeast)Check(!card.Keywords.Contains(CardKeyword.Exhaust),key);
    if(card is SalvageTrainer)Check(card.Keywords.Contains(CardKeyword.Exhaust),key);
    if(card is ShedTailTrainer)Check(card.Keywords.Contains(CardKeyword.Exhaust) && card.EnergyCost.Canonical==1,key);
    if(card is FlankTrainer)Check(card.DynamicVars["Energy"].IntValue==1,key);
    CheckCombatText(card,key,false);
    card.UpgradeInternal(true);
    CheckCombatText(card,key,true);
    card.FinalizeUpgradeInternal();
    CheckCombatText(card,key,true);
    if(card is CullTrainer)Check(!TrainerMod.Keywords.TrainerKeywords.IsCommand(card) && !TrainerCommandCard.UsesSlotDrop(card) && !card.Keywords.Contains(TrainerMod.Keywords.TrainerKeywords.Command) && card.DynamicVars.Damage.IntValue==20,key);
    if(card is SalvageTrainer)Check(!card.Keywords.Contains(CardKeyword.Exhaust),key);
    if(card is ShedTailTrainer)Check(card.Keywords.Contains(CardKeyword.Exhaust) && card.EnergyCost.GetWithModifiers((CostModifiers)0)==0,key);
    if(card is FlankTrainer)Check(card.DynamicVars["Energy"].IntValue==2,key);
    if(card is SetTrapsTrainer)Check(!card.Keywords.Contains(CardKeyword.Ethereal),key);
    if(card is InspectTrainer or LightFuseTrainer)Check(card.Keywords.Contains(CardKeyword.Retain),key);
    if(card is NatureTrainer)Check(card.Keywords.Contains(CardKeyword.Innate),key);
    if(card is QuicksandTrainer)Check(card.Keywords.Contains(CardKeyword.Exhaust),key);
    if(card is MusterTrainer)Check(card.DynamicVars["Energy"].IntValue==3,key);
    if(card is SnareTrap)Check(card.TargetType==TargetType.AllEnemies,key);
    if(card is TakeCoverTrainer)Check(card.DynamicVars.CalculationExtra.IntValue==8,key);
    if(card is SelfBind)Check(card.DynamicVars.Block.IntValue==14,key);
    if(card is ReserveFood)Check(card.DynamicVars["Energy"].IntValue==2,key);
    if(card is GuardMaster)Check(card.DynamicVars.Block.IntValue==6,key);
    if(card is AmbushTrainer)Check(card.DynamicVars["Hits"].IntValue==3,key);
    if(card is SurveyField)Check(card.EnergyCost.GetWithModifiers((CostModifiers)0)==1 && !card.CanonicalKeywords.Contains(CardKeyword.Exhaust),key);
    if(card is AllOutAttack){
        Check(TrainerCommandCard.UsesSlotDrop(card) && card.TargetType==TargetType.AllAllies && card.IsValidTarget(null),"All Out Attack must play without a target");
        Check(TrainerCard.CanTargetBeasts(card) && card.DynamicVars.Strength.BaseValue==3,key);
    }
    if(card is RendTrainer)Check(card.DynamicVars.Damage.IntValue==8,key);
    if(card is ScavengeTrainer)Check(card.Keywords.Contains(CardKeyword.Innate),key+" innate");
    if(card is BattleFuryTrainer)Check(card.Keywords.Contains(CardKeyword.Retain),key+" retain");
    if(card is RecklessChargeTrainer)Check(card.DynamicVars.Damage.IntValue==15,key);
    if(card is ToughHideTrainer plusHide)Check(plusHide.BeastBlock==25 && plusHide.DynamicVars.Block.IntValue==10,key);
    if(card is ReflexTrainer)Check(card.DynamicVars["Amount"].IntValue==2,key);
    if(card is HandsOnTrainer)Check(card.DynamicVars["Amount"].IntValue==3,key);
    if(card is HasteTrainer)Check(card.EnergyCost.GetWithModifiers((CostModifiers)0)==0,key);
}
Check(choices.Count==10 && ordinary==76,"pool counts");
Console.WriteLine("PASS: 76 upgrades, 10 non-generatable roster options, bilingual card keys");
foreach(var t in types.Where(t=>typeof(BeastModel).IsAssignableFrom(t)&&!t.IsAbstract)){
    ModelDb.Inject(t);
    var beast=(BeastModel)ModelDb.GetById<MonsterModel>(ModelDb.GetId(t));
    var hp=beast switch { WolfModel=>12, HawkModel or FoxModel=>10, StitchedModel or TurtleModel or LionModel=>15,
        BearModel=>18, ElephantModel=>20, RabbitModel=>8, RatModel=>8, _=>0 };
    var key=TrainerStrings.Prefix+t.Name.Replace("Model","").ToUpperInvariant()+"_CHOICE.description";
    Check(TrainerStrings.CardsZhs[key].Contains($"拥有{hp}点生命值") && TrainerStrings.CardsEng[key].Contains($"\n{hp} HP."),t.Name+" HP descriptions");
    Check(beast.MinInitialHp==hp && beast.MaxInitialHp==hp,t.Name+" HP");
    Check(beast.MaxInitialHp>0 && TrainerStrings.MonstersZhs.ContainsKey(TrainerStrings.Prefix+beast.Id.Entry+".name"), t.Name);
}
ModelDb.Inject(typeof(BoneWhistle));
ModelDb.Inject(typeof(BoneHorn));
ModelDb.Inject(typeof(GiantCollar));
foreach (var loc in new[]{TrainerStrings.RelicsZhs, TrainerStrings.RelicsEng})
    Check(loc.ContainsKey(TrainerStrings.Prefix + ModelDb.Relic<GiantCollar>().Id.Entry + ".description"), "collar localization");
ModelIdSerializationCache.CacheSavedPropertiesForTypeDebug(typeof(BoneHorn));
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
        var expectedTeam=new List<int>{1};
        int picks=n, expected=1, active=1;
        foreach(var room in new[]{i,j,k}){
            int first=(int)start.Invoke(w,[room])!;
            Check(first==1+Array.IndexOf(rooms,room)*3,"tier");
            int bit=1<<(first+picks%3);picks/=3;
            recruit.Invoke(w,[first,bit]);expected|=bit;
            if(BitOperations.PopCount((uint)active)<3){active|=bit;expectedTeam.Add(bit);}
            recruit.Invoke(w,[first,1<<first]);
            Check((int)start.Invoke(w,[room])! == 0 && (w.RecruitedBeasts|1)==expected && w.ActiveBeasts==active,"repeated tier or overflow");
            var save=SavedProperties.From(w)!;
            w=(BoneWhistle)ModelDb.Relic<BoneWhistle>().MutableClone();
            save.Fill(w);
            Check(w.OrderedTeam().SequenceEqual(expectedTeam),"recruitment order persisted");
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
Check(ModelDb.Card<AllOutAttack>().IsValidTarget(null),"all allies after patches");
System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(TrainerMod.Patches.CommandDragArrow).TypeHandle);
Console.WriteLine("PASS: All Out Attack and upgrade support arrow slot drop and untargeted play, 2/3 strength");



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
harmony.CreateClassProcessor(typeof(BaseLib.Abstracts.CustomRelicModel).Assembly.GetType("BaseLib.Patches.Content.StarterUpgradePatches",true)!).Patch();
var orobas=new MegaCrit.Sts2.Core.Models.Relics.TouchOfOrobas();
Check(orobas.GetUpgradedStarterRelic(ModelDb.Relic<BoneWhistle>())==ModelDb.Relic<BoneHorn>(),"Orobas offers Bone Horn");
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
roster.ActiveBeasts=1|4|32;
roster.FormationOrder=0;
Check(roster.OrderedTeam().SequenceEqual(new[]{1,4,32}),"legacy order");
foreach(int a in new[]{1,4,32,512})
foreach(int b in new[]{1,4,32,512})
foreach(int c in new[]{1,4,32,512}){
    if(a==b || b==c || a==c)continue;
    Check(roster.SetFormation(a,b,c),"valid order");
    var upgradedTeam=(BoneHorn)ModelDb.Relic<BoneHorn>().MutableClone();
    BoneHorn.Transfer.Prefix(roster,upgradedTeam);
    var loadedHorn=(BoneHorn)ModelDb.Relic<BoneHorn>().MutableClone();
    SavedProperties.From(upgradedTeam)!.Fill(loadedHorn);
    Check(loadedHorn.Enhanced && loadedHorn.RecruitedBeasts==roster.RecruitedBeasts &&
        loadedHorn.OrderedTeam().SequenceEqual(new[]{a,b,c}) && loadedHorn.InspectTeam().Count()==4,"horn roster and save");
    var savedOrder=SavedProperties.From(roster)!;
    var restored=(BoneWhistle)ModelDb.Relic<BoneWhistle>().MutableClone();
    savedOrder.Fill(restored);
    var view=restored.InspectTeam().ToArray();
    Check(view.Select(p=>p.Rank).SequenceEqual(new[]{0,3,2,1}) &&
        view.Skip(1).Select(p=>p.Choice.Bit).SequenceEqual(new[]{c,b,a}),"team view right-to-left and reserve");
    Check(!restored.SetFormation(a,a) && !restored.SetFormation(2) &&
        restored.OrderedTeam().SequenceEqual(new[]{a,b,c}),"ordered save restore");
}
var draftTeam=new[]{ModelDb.Card<WolfChoice>().ToMutable(), ModelDb.Card<TurtleChoice>().ToMutable(), ModelDb.Card<StitchedChoice>().ToMutable()};
var selection=new HashSet<CardModel>(draftTeam);
TrainerMod.UI.BeastFormation.Reorder(selection);
TrainerMod.UI.BeastFormation.Reorder(selection,(BeastChoice)draftTeam[1],-1);
Check(selection.SequenceEqual(new[]{draftTeam[1],draftTeam[0],draftTeam[2]}),"swap to front");
selection.Remove(draftTeam[0]);
TrainerMod.UI.BeastFormation.Reorder(selection);
selection.Add(ModelDb.Card<ElephantChoice>().ToMutable());
TrainerMod.UI.BeastFormation.Reorder(selection);
Check(selection.Select(x=>((BeastChoice)x).Bit).SequenceEqual(new[]{4,32,512}),"replacement joins rear");
Console.WriteLine("PASS: legacy saves, 24 saved permutations and formation arrows");
// A minimal owner without a running scene. Only pure card and power hooks run here.
var owner=(MegaCrit.Sts2.Core.Entities.Players.Player)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(MegaCrit.Sts2.Core.Entities.Players.Player));
var body=new MegaCrit.Sts2.Core.Entities.Creatures.Creature(owner,60,60);
AccessTools.Field(owner.GetType(),"<Creature>k__BackingField").SetValue(owner,body);
PowerModel Attach<T>(int amount) where T:PowerModel {
    var power=ModelDb.Power<T>().ToMutable();
    power.ApplyInternal(body,amount,true);
    return power;
}
ModelDb.Inject(typeof(Tangled));
var boundBody=new MegaCrit.Sts2.Core.Entities.Creatures.Creature(owner,60,60);
var bind=(Tangled)ModelDb.Power<Tangled>().ToMutable();
bind.ApplyInternal(boundBody,3,true);
// Run the patched turn hook, substituting only the command that needs a live combat scene.
var decrement=AccessTools.Method(typeof(PowerCmd),nameof(PowerCmd.Decrement));
var offlineTick=AccessTools.Method(typeof(OfflineTangled),nameof(OfflineTangled.Tick));
harmony.Patch(decrement,prefix:new HarmonyMethod(offlineTick));
try {
    await bind.AfterSideTurnEnd(null!,body.Side,[body]);
    Check(bind.Amount==3,"other participant must not tick Tangled");
    foreach(int expected in new[]{2,1}){
        await bind.AfterSideTurnEnd(null!,boundBody.Side,[boundBody]);
        Check(bind.Amount==expected,"mixed Tangled stacks tick once");
    }
    var prefix=AccessTools.Method(typeof(TrainerMod.Patches.TangledDuration),"Prefix");
    Check((bool)prefix.Invoke(null,[bind,new[]{boundBody},null])!,"final Tangled stack uses vanilla cleanup");
} finally { harmony.Unpatch(decrement,offlineTick); }
Console.WriteLine("PASS: Tangled 3 -> 2 -> 1, vanilla last-stack cleanup path and participant isolation");
var primal = ModelDb.Card<PrimalWildness>().ToMutable();
Check(primal is TriggerCard && primal.CanonicalKeywords.Contains(TrainerMod.Keywords.TrainerKeywords.Trigger)
    && primal.DynamicVars["HpLoss"].IntValue == 4 && primal.EnergyCost.GetWithModifiers((CostModifiers)0)==1, "Primal Wildness trigger");
primal.UpgradeInternal(true);
Check(primal.DynamicVars["HpLoss"].IntValue == 5 && !primal.Keywords.Contains(CardKeyword.Innate), "Primal Wildness upgrade");
var wild=Attach<TrainerMod.Content.Powers.PrimalWildnessPower>(4);
var fore=Attach<TrainerMod.Content.Powers.ForelimbPower>(2);
var claw=(AmbushTrainer)ModelDb.Card<AmbushTrainer>().ToMutable();
claw.Owner=owner;
claw.EnergyCost.AddThisTurn(2);
await wild.AfterCardEnteredCombat(claw);
Check(claw.EnergyCost.GetWithModifiers(CostModifiers.Local)==3,"Primal Wildness preserves attack cost and modifiers");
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
harmony.Patch(AccessTools.Method(typeof(MegaCrit.Sts2.Core.HoverTips.HoverTipFactory),"Static"),
    prefix:new HarmonyMethod(typeof(OfflineHover),nameof(OfflineHover.Keyword)));
harmony.Patch(AccessTools.Method(typeof(MegaCrit.Sts2.Core.HoverTips.HoverTipFactory),"FromKeyword"),
    prefix:new HarmonyMethod(typeof(OfflineHover),nameof(OfflineHover.Keyword)));
foreach (bool upgraded in new[]{false,true})
foreach (var origin in new CardModel[]{ModelDb.Card<ForelimbTraining>(),ModelDb.Card<SharpClaw>(),ModelDb.Card<SharpenTrainer>(),ModelDb.Card<GatherStrengthTrainer>()}){
    var sample=origin.ToMutable();
    if(upgraded){ sample.UpgradeInternal(true); sample.FinalizeUpgradeInternal(); }
    var preview=sample.HoverTips.OfType<MegaCrit.Sts2.Core.HoverTips.CardHoverTip>().Single().Card;
    bool plus=upgraded && origin is SharpClaw or SharpenTrainer or GatherStrengthTrainer;
    Check(preview is AmbushTrainer && preview.IsUpgraded==plus && preview.DynamicVars["Hits"].IntValue==(plus?3:2),"Claw Flurry preview");
    Check(TrainerStrings.CardsZhs[TrainerStrings.Prefix+origin.Id.Entry+".description"].Contains("[gold]连爪"),"highlight");
}
Console.WriteLine("PASS: eight Claw Flurry card previews and gold markup");
var wolfSlot=(WolfCommandPower)ModelDb.Power<WolfCommandPower>().ToMutable();
var hawkSlot=(HawkCommandPower)ModelDb.Power<HawkCommandPower>().ToMutable();
var turtleSlot=ModelDb.Power<TurtleCommandPower>();
Check(wolfSlot.SlotCount==1 && InstinctEngine.EndGain(wolfSlot,1)==2 && InstinctEngine.EndGain(wolfSlot,2)==2,"wolf end-of-turn gain");
Check(InstinctEngine.EndGain(turtleSlot,1)==0 && InstinctEngine.EndGain(turtleSlot,2)==3,"turtle parity");
Check(InstinctEngine.EndGain(ModelDb.Power<RatCommandPower>(),5)==5,"rat growth");
Check(InstinctEngine.TriggerGain(wolfSlot,0)==0 && InstinctEngine.TriggerGain(wolfSlot,2)==2 &&
    InstinctEngine.TriggerGain(hawkSlot,0)==1 && InstinctEngine.TriggerGain(hawkSlot,3)==4,"hawk and reflex");
Check(InstinctEngine.DeliveryGain(true,false,0,null,1)==0,"empty slot");
Check(InstinctEngine.DeliveryGain(false,true,3,null,1)==0,"only the recipient gains replacement instinct");
Check(InstinctEngine.DeliveryGain(true,true,3,null,1)==4,"replacement stacks with Swift Orders");
wolfSlot.Instinct=2;
wolfSlot.Instinct+=InstinctEngine.DeliveryGain(true,true,0,null,0);
Check(wolfSlot.TrySpend() && wolfSlot.Instinct==0,"free replacement reaches action threshold");
Console.WriteLine("PASS: command replacement, empty slot, recipient and Swift Orders");
var queue=new ActionQueue<BeastCommandPower>();
var order=new List<BeastCommandPower>();
wolfSlot.Instinct=7;
hawkSlot.Instinct=3;
queue.Offer(wolfSlot);
queue.Offer(wolfSlot);
queue.Offer(hawkSlot);
await queue.Drain(p=>p.Instinct>=p.Threshold,p=>{
    order.Add(p);
    queue.Offer(p);
    return Task.FromResult(p.TrySpend());
});
Check(order.SequenceEqual(new BeastCommandPower[]{wolfSlot,hawkSlot,wolfSlot}) &&
    wolfSlot.Instinct==1 && hawkSlot.Instinct==0,"FIFO, replay and carry");
wolfSlot.Instinct++;
Check(!wolfSlot.TrySpend(),"default threshold");
wolfSlot.Threshold=2;
Check(wolfSlot.TrySpend() && wolfSlot.Instinct==0,"special training");
var checkPlay = TrainerMod.Patches.CommandCanPlayPatch.TargetMethod();
var simulateBlock = AccessTools.Method(typeof(OfflineRestriction), nameof(OfflineRestriction.Block));
harmony.Patch(checkPlay, prefix: new HarmonyMethod(simulateBlock));
bool HandGlow(CardModel card) => TrainerMod.Patches.CommandHandHighlightPatch.CanHighlight(card);
Check(!HandGlow(claw),"blocked command without recipient stays dark");
var blockedGuard = ModelDb.Card<GuardMaster>().ToMutable();
blockedGuard.Owner = owner;
Check(!blockedGuard.CanPlayTargeting(body), "ordinary self play remains blocked");
var form=(PrimalFormPower)Attach<PrimalFormPower>(3);
form.Set(0,new BeastCommandPower.Slot{LiveCard=claw, CardId=claw.Id});
form.Instinct=2;
var handBattle = new MegaCrit.Sts2.Core.Combat.CombatState();
body.CombatState=handBattle;
((List<MegaCrit.Sts2.Core.Entities.Creatures.Creature>)handBattle.Allies).Add(body);
var emptyWolf=new MegaCrit.Sts2.Core.Entities.Creatures.Creature(ModelDb.Monster<WolfModel>().ToMutable(),body.Side,null);
var attacker=ModelDb.Monster<WolfModel>().ToMutable();
var nextMove=AccessTools.Property(typeof(MonsterModel),nameof(MonsterModel.NextMove));
var sandTrap=ModelDb.Card<QuicksandTrainer>();
var iceTrap=ModelDb.Card<IceTrap>();
nextMove.SetValue(attacker,new MoveState("SINGLE",_=>Task.CompletedTask,new SingleAttackIntent(12)));
Check(TrapIntentDisplay.NeedsRefresh(attacker,[sandTrap]) &&
    !TrapIntentDisplay.NeedsRefresh(attacker,[iceTrap]),"single hit only defers for quicksand");
nextMove.SetValue(attacker,new MoveState("MULTI",_=>Task.CompletedTask,new MultiAttackIntent(7,3)));
Check(TrapIntentDisplay.NeedsRefresh(attacker,[iceTrap]) &&
    TrapIntentDisplay.NeedsRefresh(attacker,[sandTrap,iceTrap]) &&
    !TrapIntentDisplay.NeedsRefresh(attacker,[]),"multi-hit traps and no traps");
nextMove.SetValue(attacker,new MoveState("OTHER",_=>Task.CompletedTask,new DefendIntent()));
Check(!TrapIntentDisplay.NeedsRefresh(attacker,[sandTrap,iceTrap,ModelDb.Card<SnareTrap>()]),"non-attack intent unchanged");
Console.WriteLine("PASS: trap intent visibility for single, multi-hit and non-attack moves");
AccessTools.Field(emptyWolf.GetType(),"_petOwner").SetValue(emptyWolf,owner);
emptyWolf.CombatState=handBattle;
var shedTail = ModelDb.Card<ShedTailTrainer>().ToMutable();
shedTail.Owner = owner;
var tailPlayable = AccessTools.PropertyGetter(typeof(ShedTailTrainer),"IsPlayable");
Check(BeastCommands.GetBeasts(owner).Contains(body) && !(bool)tailPlayable.Invoke(shedTail,null)!, "Primal Form cannot be sacrificed");
var party = (List<MegaCrit.Sts2.Core.Entities.Creatures.Creature>)handBattle.Allies;
party.Add(emptyWolf);
Check((bool)tailPlayable.Invoke(shedTail,null)! && FormationTargets.Living(owner).Single()==emptyWolf,"Shed Tail needs a real beast");
party.Remove(emptyWolf);
Console.WriteLine("PASS: Shed Tail with Primal Form alone and with a pet");
Check(TrainerMod.UI.CommandSlotBar.IsCommandTarget(claw,emptyWolf),"empty wolf slot can accept attack command");
AccessTools.Field(emptyWolf.GetType(),"_petOwner").SetValue(emptyWolf,null);
Check(!TrainerMod.UI.CommandSlotBar.IsCommandTarget(claw,emptyWolf),"unowned beast cannot accept command");
Console.WriteLine("PASS: command target frames for owned beast only");
var plainAttack=ModelDb.Card<StrikeTrainer>().ToMutable();
plainAttack.Owner=owner;
Check(HandGlow(claw) && !claw.CanPlay() && !HandGlow(plainAttack),"only deliverable attack glows without allowing play");
Check(BeastCommands.GetCommandPower(body)==form && InstinctEngine.EndGain(form,1)==3,"primal slot");
foreach(CardModel template in new CardModel[]{ModelDb.Card<RushTrainer>(),ModelDb.Card<GuardMaster>(),
    ModelDb.Card<BeastWithin>(),ModelDb.Card<ToughHideTrainer>(),ModelDb.Card<WoundedBeast>(),ModelDb.Card<GatherStrengthTrainer>(),ModelDb.Card<AllOutAttack>()}){
    var command=template.ToMutable();
    command.Owner=owner;
    foreach(bool plus in new[]{false,true}){
        if(plus){command.UpgradeInternal(true);command.FinalizeUpgradeInternal();}
        Check(TrainerMod.UI.CommandSlotBar.IsCommandTarget(command,body),"gold frame for optional command "+command.Id);
        Check(TrainerCommandCard.UsesSlotDrop(command) && command.IsValidTarget(null) &&
            command.IsValidTarget(body) && command.CanPlayTargeting(body),command.Id+" direct and primal slot");
    }
}
Check(!TrainerCommandCard.UsesSlotDrop(claw) && !claw.IsValidTarget(null),"targeted attack still requires target");
Console.WriteLine("PASS: seven optional command drops, base and upgraded, including Primal Form");
Check(TrainerMod.UI.CommandSlotBar.IsCommandTarget(claw,body) &&
    !TrainerMod.UI.CommandSlotBar.IsCommandTarget(plainAttack,body) &&
    !TrainerMod.UI.CommandSlotBar.IsCommandTarget(null,body),"targeted command and no ordinary/cancel frames");
Check(!blockedGuard.CanPlay() && blockedGuard.CanPlayTargeting(body), "skill may only be delivered");
Check(!claw.CanPlay() && claw.CanPlayTargeting(body), "attack may only be delivered");
OfflineRestriction.Reason |= UnplayableReason.EnergyCostTooHigh;
Check(!HandGlow(claw),"unaffordable command stays dark");
Check(!TrainerMod.UI.CommandSlotBar.IsCommandTarget(claw,body),"no frame when unaffordable");
body.CombatState=null;
Check(!blockedGuard.CanPlayTargeting(body), "targeting rejects insufficient energy");
harmony.Unpatch(checkPlay, simulateBlock);
var blocked = UnplayableReason.BlockedByHook;
Check(TrainerMod.Patches.CommandCanPlayPatch.AllowsDelivery(claw, blocked, body), "blocked command can enter primal slot");
Check(!TrainerMod.Patches.CommandCanPlayPatch.AllowsDelivery(claw, blocked, null), "no target cannot bypass restriction");
Check(!TrainerMod.Patches.CommandCanPlayPatch.AllowsDelivery(claw, blocked | UnplayableReason.EnergyCostTooHigh, body), "delivery still costs energy");
Check(!TrainerMod.Patches.CommandCanPlayPatch.AllowsDelivery(claw, blocked | UnplayableReason.HasUnplayableKeyword, body), "unplayable keyword preserved");
Check(!TrainerMod.Patches.CommandCanPlayPatch.AllowsDelivery(ModelDb.Card<BloodRite>(), blocked, body), "ordinary cards remain blocked");
Console.WriteLine("PASS: command delivery restrictions");
form.SetAmount(7,true);
Check(form.Peek(0)?.LiveCard==claw && form.SlotCount==1 && form.Instinct==2 && InstinctEngine.EndGain(form,2)==7,"primal stacking");
int loopingActions=0;
queue.Offer(wolfSlot);
await queue.Drain(_=>true,_=>{loopingActions++;return Task.FromResult(true);});
Check(loopingActions==128,"infinite chain guard");
Console.WriteLine("PASS: instinct, queue ordering, training, hawk, reflex and primal stacking");
ModelDb.Inject(typeof(MegaCrit.Sts2.Core.Models.Powers.StrengthPower));
var strength=Attach<MegaCrit.Sts2.Core.Models.Powers.StrengthPower>(2);
Check(TakeCoverTrainer.CountStrong([body])==0,"below cover threshold");
strength.SetAmount(3,true);
Check(TakeCoverTrainer.CountStrong([body])==1,"at cover threshold");
var teammate=new MegaCrit.Sts2.Core.Entities.Creatures.Creature(owner,40,40);
ModelDb.Power<MegaCrit.Sts2.Core.Models.Powers.StrengthPower>().ToMutable().ApplyInternal(teammate,4,true);
Check(TakeCoverTrainer.CountStrong([body,teammate])==2,"cover counts other units");
Console.WriteLine("PASS: Take Cover strength threshold and multiple units");
var rabbit=(RabbitCommandPower)ModelDb.Power<RabbitCommandPower>().ToMutable();
Check(Enumerable.Range(1,8).Where(_=>rabbit.CountDraw()).SequenceEqual(new[]{3,6}) && rabbit.CountDraw(),"rabbit triggers on draws 3, 6 and 9");
var freshRabbit=(RabbitCommandPower)ModelDb.Power<RabbitCommandPower>().ToMutable();
Check(!freshRabbit.CountDraw() && !freshRabbit.CountDraw() && freshRabbit.CountDraw(),"rabbit starts clean");
var rend=ModelDb.Card<RendTrainer>().ToMutable();
AccessTools.Field(owner.GetType(),"<Deck>k__BackingField").SetValue(owner,new CardPile(PileType.Deck));
rend.Owner=owner;
await fore.AfterCardEnteredCombat(rend);
Check(rend.DynamicVars.Damage.IntValue==5,"forelimb excludes Rend");
var hideCard=ModelDb.Card<ToughHideTrainer>().ToMutable();
hideCard.Owner=owner;
var hawkOrder=new BeastCommandPower.Slot{LiveCard=hideCard,CardId=hideCard.Id};
hawkOrder.AttachHawk();
hawkOrder.DetachHawk();
Check(hideCard.Keywords.Contains(CardKeyword.Exhaust),"hawk preserves innate exhaust");
var replayClaw=ModelDb.Card<AmbushTrainer>().ToMutable();
replayClaw.Owner=owner;
replayClaw.BaseReplayCount=1;
var replaySlot=new BeastCommandPower.Slot{LiveCard=replayClaw,CardId=replayClaw.Id};
hawkSlot.Set(0,replaySlot);
Check(replayClaw.GetEnchantedReplayCount()==2 && BeastCommands.ExecutionCount(replayClaw)==3
    && replayClaw.Keywords.Contains(CardKeyword.Exhaust),"Hawk + innate replay 1 = 3 executions");
replaySlot.AttachHawk();
Check(BeastCommands.ExecutionCount(replayClaw)==3,"only one Hawk bonus");
replayClaw.ExtraReplayThisTurn=1;
Check(BeastCommands.ExecutionCount(replayClaw)==4,"temporary replay stacks too");
hawkSlot.Take(0);
Check(replayClaw.BaseReplayCount==1 && replayClaw.ExtraReplayThisTurn==1 &&
    !replayClaw.Keywords.Contains(CardKeyword.Exhaust),"only Hawk bonuses removed");
replayClaw.ExtraReplayThisTurn=0;
wolfSlot.Set(0,replaySlot);
Check(BeastCommands.ExecutionCount(replayClaw)==2 && !replayClaw.Keywords.Contains(CardKeyword.Exhaust),"wolf has no Hawk bonus");
wolfSlot.Take(0);
Console.WriteLine("PASS: Hawk adds one replay to innate and temporary replay, restores card on removal");
var survey=ModelDb.Card<SurveyField>();
Check(HandsOnTrainerPower.Qualifies(rend,false,true) && HandsOnTrainerPower.Qualifies(survey,false,true) &&
      !HandsOnTrainerPower.Qualifies(survey,true,true) && !HandsOnTrainerPower.Qualifies(rend,false,false) &&
      !HandsOnTrainerPower.Qualifies(ModelDb.Card<SharpClaw>(),false,true),"manual play only");
Console.WriteLine("PASS: Hands On, Rend, Reckless Charge and Tough Hide");
// Build only the two piles queried by CardModel.Pile, without the Godot state tracker.
var piles=System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(MegaCrit.Sts2.Core.Entities.Players.PlayerCombatState));
var discard=new CardPile(PileType.Discard);
var draw=new CardPile(PileType.Draw);
AccessTools.Field(piles.GetType(),"_piles").SetValue(piles,new[]{discard,draw});
AccessTools.Field(owner.GetType(),"<PlayerCombatState>k__BackingField").SetValue(owner,piles);
var dynamite=(TimedDynamiteTrainer)ModelDb.Card<TimedDynamiteTrainer>().ToMutable();
dynamite.Owner=owner;
((List<CardModel>)discard.Cards).Add(dynamite);
List<CardModel> mix=[dynamite,claw];
dynamite.ModifyShuffleOrder(owner,mix,false);
Check(mix.SequenceEqual([claw]) && dynamite.Pile==discard && dynamite.EnergyCost.Canonical==99,"dynamite stays discarded");
Check(dynamite.Spend(19)==0 && dynamite.DynamicVars["Remaining"].IntValue==1 &&
    dynamite.Spend(3)==1 && dynamite.DynamicVars["Remaining"].IntValue==18 &&
    dynamite.Spend(38)==2 && dynamite.DynamicVars["Remaining"].IntValue==20,"dynamite carry");
((List<CardModel>)discard.Cards).Remove(dynamite);
var flank=(FlankTrainer)ModelDb.Card<FlankTrainer>().ToMutable();
Check(flank.AtEdge([flank]) && flank.AtEdge([flank,claw]) && flank.AtEdge([claw,flank])
    && !flank.AtEdge([claw,flank,dynamite]) && !flank.AtEdge([]),"flank both edges");
Console.WriteLine("PASS: Flank edges, Dynamite shuffle and energy carry");
var chainInDiscard=ModelDb.Card<ChainTrap>().ToMutable();
var chainInDraw=ModelDb.Card<ChainTrap>().ToMutable();
var chainCounter=(ChainTrap)ModelDb.Card<ChainTrap>().ToMutable();
Check(Enumerable.Range(1,6).Where(_=>chainCounter.RecordTrigger()).SequenceEqual(new[]{3,6}),
    "Chain Trap fires every third qualifying trigger");
chainInDiscard.Owner=owner;
chainInDraw.Owner=owner;
((List<CardModel>)discard.Cards).Add(chainInDiscard);
((List<CardModel>)draw.Cards).Add(chainInDraw);
List<CardModel> shuffled=[chainInDiscard,claw,chainInDraw];
chainInDiscard.ModifyShuffleOrder(owner,shuffled,true);
Check(shuffled.Count==3,"opening shuffle unchanged");
chainInDiscard.ModifyShuffleOrder(owner,shuffled,false);
chainInDraw.ModifyShuffleOrder(owner,shuffled,false);
Check(shuffled.SequenceEqual(new[]{claw,chainInDraw}) && chainInDiscard.Pile==discard,"only discarded chain stays");
Console.WriteLine("PASS: Rabbit every third draw, Rend, hawk exhaust and Chain Trap reshuffle");
var commands = new CardPile(TrainerMod.Content.Piles.CommandPile.CommandPileType);
AccessTools.Field(piles.GetType(),"_piles").SetValue(piles,new[]{discard,draw,commands});
var emptySlot=(WolfCommandPower)Attach<WolfCommandPower>(1);
string Meter(BeastCommandPower? p) => TrainerMod.UI.CommandSlotBar.MeterText(p);
Check(Meter(null)=="0/3" && Meter(emptySlot)=="0/3","initial empty meter");
emptySlot.Instinct=6;
Check(!InstinctEngine.CanExecute(emptySlot) && Meter(emptySlot)=="6/3","bank while empty");
((List<CardModel>)commands.Cards).Add(claw);
emptySlot.Set(0,new BeastCommandPower.Slot{LiveCard=claw,CardId=claw.Id});
emptySlot.Instinct+=InstinctEngine.DeliveryGain(true,false,0,null,1);
var readings=new List<string>();
queue.Offer(emptySlot);
await queue.Drain(InstinctEngine.CanExecute,p=>{
    Check(p.TrySpend(),"spend before command");
    readings.Add(Meter(p));
    return Task.FromResult(true);
});
Check(readings.SequenceEqual(new[]{"3/3","0/3"}),"two executions after filling an empty slot");
emptySlot.Take(0);
emptySlot.Threshold=2;
Check(Meter(emptySlot)=="0/2","empty trained slot");
Console.WriteLine("PASS: empty 0/3, banked 6/3, two spends to 0/3 and trained 0/2");
var trainerModel=(TrainerMod.Content.Trainer)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(TrainerMod.Content.Trainer));
Check(trainerModel.StartingHp==60,"Trainer starting HP");
AccessTools.Field(owner.GetType(),"<Character>k__BackingField").SetValue(owner,trainerModel);
Check(BeastCommands.CommandAnimation(body,ModelDb.Card<RushTrainer>().Type)==("Cast",trainerModel.CastAnimDelay),"Rush uses cast");
Check(BeastCommands.CommandAnimation(body,ModelDb.Card<BeastWithin>().Type)==("Cast",trainerModel.CastAnimDelay),"power uses cast");
Check(BeastCommands.CommandAnimation(body,claw.Type)==("Attack",trainerModel.AttackAnimDelay),"claw uses attack");
Console.WriteLine("PASS: primal form command animations for Rush, Beast Within and Claw Flurry");
var trapPool=SetTrapsTrainerPower.Candidates(cards.Select(t=>ModelDb.GetById<CardModel>(ModelDb.GetId(t)))).ToArray();
Check(trapPool.Length==18 && trapPool.Any(c=>c is InspectTrainer) && trapPool.Any(c=>c is LandMineTrainer) && !trapPool.Any(c=>c is SnareTrap or DeathTrap or PrimalWildness),"trap pool "+trapPool.Length);
var foreign=(MegaCrit.Sts2.Core.Entities.Players.Player)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(owner.GetType());
var ironclad=System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(MegaCrit.Sts2.Core.Models.Characters.Ironclad));
AccessTools.Field(owner.GetType(),"<Character>k__BackingField").SetValue(foreign,ironclad);
var foreignBody=new MegaCrit.Sts2.Core.Entities.Creatures.Creature(foreign,75,75);
AccessTools.Field(owner.GetType(),"<Creature>k__BackingField").SetValue(foreign,foreignBody);
var killPet = AccessTools.Method(typeof(CreatureCmd),nameof(CreatureCmd.Kill),[typeof(TestCreature),typeof(bool)]);
var captureKill = AccessTools.Method(typeof(OfflinePetDeath),nameof(OfflinePetDeath.Capture));
harmony.Patch(killPet,prefix:new HarmonyMethod(captureKill));
try {
    var pets = new[]{new TestCreature(ModelDb.Monster<WolfModel>().ToMutable(),body.Side,null),
        new TestCreature(ModelDb.Monster<BearModel>().ToMutable(),body.Side,null),
        new TestCreature(ModelDb.Monster<HawkModel>().ToMutable(),body.Side,null),
        new TestCreature(ModelDb.Monster<RatModel>().ToMutable(),body.Side,null)};
    foreach(var pet in pets) {
        AccessTools.Field(typeof(TestCreature),"_petOwner").SetValue(pet,pet==pets[2]?owner:foreign);
        pet.CombatState=handBattle;
    }
    pets[3].SetCurrentHpInternal(0);
    foreignBody.SetCurrentHpInternal(0);
    foreach(var pet in pets) await pet.Monster!.AfterDeath(null!,foreignBody,null,true,0);
    Check(OfflinePetDeath.Killed.Count==0,"prevented owner death");
    foreach(var pet in pets) await pet.Monster!.AfterDeath(null!,foreignBody,null,false,2.04f);
    Check(OfflinePetDeath.Killed.SequenceEqual(pets.Take(2)),"only living pets of dead owner");
    foreignBody.SetCurrentHpInternal(75);
    Console.WriteLine("PASS: owner death kills own living beasts only, respects prevented death");
} finally { harmony.Unpatch(killPet,captureKill); }
AccessTools.Field(owner.GetType(),"<Deck>k__BackingField").SetValue(foreign,new CardPile(PileType.Deck));
// 控制台没有 Godot 日志服务，代入测试枚举值，仍走实际奖励存读档方法。
AccessTools.Field(typeof(BeastRecruitReward), "Kind").SetValue(null,(MegaCrit.Sts2.Core.Rewards.RewardType)12345);
var rewardSync=(MegaCrit.Sts2.Core.Multiplayer.Game.RewardsSetSynchronizer)System.Runtime.CompilerServices.RuntimeHelpers
    .GetUninitializedObject(typeof(MegaCrit.Sts2.Core.Multiplayer.Game.RewardsSetSynchronizer));
foreach (var rewardRoom in rooms)
{
    var hostRelic = (BoneWhistle)ModelDb.Relic<BoneWhistle>().MutableClone();
    var guestRelic = (BoneHorn)ModelDb.Relic<BoneHorn>().MutableClone();
    hostRelic.Owner = owner;
    guestRelic.Owner = foreign;
    var hostRewards = new MegaCrit.Sts2.Core.Rewards.RewardsSet(owner, rewardSync);
    var guestRewards = new MegaCrit.Sts2.Core.Rewards.RewardsSet(foreign, rewardSync);
    foreach (var set in new[] { hostRewards, guestRewards })
    {
        hostRelic.AddRecruitment(set, rewardRoom);
        guestRelic.AddRecruitment(set, rewardRoom);
        guestRelic.AddRecruitment(set, rewardRoom);
        Check(set.Rewards.Count == 1 && set.Rewards.Single() is BeastRecruitReward, "one reward per owner");
    }
    var hostOffer=(BeastRecruitReward)hostRewards.Rewards.Single();
    var guestOffer=(BeastRecruitReward)guestRewards.Rewards.Single();
    int firstBit=1<<guestRelic.RewardStart(rewardRoom);
    Check(guestOffer.Options().Select(o=>o.Card).OfType<BeastChoice>().Select(c=>c.Bit)
        .SequenceEqual(new[]{ firstBit,firstBit*2,firstBit*4 }), "deterministic choices");
    Check(!guestOffer.Apply(guestRelic,null) && !guestOffer.Apply(guestRelic,3)
        && !guestOffer.Apply(hostRelic,1) && guestRelic.RecruitedBeasts==0, "skip or invalid choice");
    var restoredReward=(BeastRecruitReward)guestOffer.DeserializeMethod(guestOffer.ToSerializable(),foreign);
    var guestChoice = MegaCrit.Sts2.Core.GameActions.PlayerChoiceResult.FromIndex(2);
    Check(restoredReward.Apply(guestRelic,guestChoice.AsIndexOrNull()) && guestRelic.RecruitedBeasts==firstBit*4 &&
        hostRelic.RecruitedBeasts==0, "guest can recruit before host");
    Check(hostOffer.Apply(hostRelic,0) && hostRelic.RecruitedBeasts==firstBit, "independent host pick");
    var restoredHorn=(BoneHorn)ModelDb.Relic<BoneHorn>().MutableClone();
    SavedProperties.From(guestRelic)!.Fill(restoredHorn);
    restoredHorn.Owner=foreign;
    var reloaded=new MegaCrit.Sts2.Core.Rewards.RewardsSet(foreign,rewardSync);
    restoredHorn.AddRecruitment(reloaded,rewardRoom);
    Check(reloaded.Rewards.Count==0 && restoredHorn.RecruitedBeasts==firstBit*4, "do not re-offer a saved recruit");
}
Console.WriteLine("PASS: independent host/guest rewards, skip, restore and Boss reward reload");
var battle=new MegaCrit.Sts2.Core.Combat.CombatState();
var setup=(SetTrapsTrainerPower)ModelDb.Power<SetTrapsTrainerPower>().ToMutable();
setup.ApplyInternal(foreignBody,2,true);
foreach(var model in trapPool){
    var generated=setup.CreateForHolder(battle,model);
    Check(generated.Owner==foreign && generated is TriggerCard && generated!=model,"Ironclad trap "+model.Id);
}
Console.WriteLine("PASS: Set Traps creates every eligible Trigger for Ironclad");
AccessTools.Field(piles.GetType(),"<Hand>k__BackingField").SetValue(piles,new CardPile(PileType.Hand));
var harvest=ModelDb.Card<HarvestTrainer>().ToMutable();
harvest.Owner=owner;
Check(harvest.EnergyCost.GetWithModifiers((CostModifiers)0)==4,"Harvest base cost");
for(int i=1;i<=4;i++){
    InstinctEngine.RecordTrigger(owner);
    Check(harvest.TryModifyEnergyCostInCombat(harvest,4,out var cost) && cost==Math.Max(0,4-i),"harvest cost");
}
Check(InstinctEngine.TriggerCount(foreign)==0,"independent trigger count");
var leftWind=ModelDb.Card<TailwindTrainer>().ToMutable();
var rightWind=ModelDb.Card<TailwindTrainer>().ToMutable();
var farWind=ModelDb.Card<TailwindTrainer>().ToMutable();
HandNeighbors.Remember([leftWind,claw,rightWind,farWind],claw);
Check(HandNeighbors.Adjacent(claw,leftWind) && HandNeighbors.Adjacent(claw,rightWind) && !HandNeighbors.Adjacent(claw,farWind),"wind neighbors");
var muster=Attach<MusterTrainerPower>(1);
Check(muster.ShouldPlay(claw,default),"muster delayed");
await muster.AfterEnergyReset(foreign);
Check(body.GetPower<MusterTrainerPower>()==muster,"other player does not start restriction");
var removePower=AccessTools.Method(typeof(PowerCmd),"Remove",[typeof(PowerModel)]);
var applyPower=typeof(PowerCmd).GetMethods().Single(m=>m.Name=="Apply" && !m.IsGenericMethod && m.GetParameters()[1].ParameterType==typeof(PowerModel));
var mockRemove=AccessTools.Method(typeof(OfflineMuster),"Remove");
var mockApply=AccessTools.Method(typeof(OfflineMuster),"Apply");
harmony.Patch(removePower,prefix:new HarmonyMethod(mockRemove));
harmony.Patch(applyPower,prefix:new HarmonyMethod(mockApply));
body.CombatState=battle;
try {
    await muster.AfterEnergyReset(owner);
    var current=body.GetPower<MusterActivePower>();
    Check(body.GetPower<MusterTrainerPower>()==null && current!=null,"Muster changes power");
    Check(!current!.ShouldPlay(claw,default) && current.ShouldPlay(guard,default) && TrainerMod.Patches.CommandCanPlayPatch.AllowsDelivery(claw,blocked,body),"muster restriction");
    var next=Attach<MusterTrainerPower>(1);
    await current.AfterSideTurnEnd(null!,body.Side,[foreignBody]);
    Check(body.GetPower<MusterActivePower>()==current,"other turn");
    await current.AfterSideTurnEnd(null!,body.Side,[body]);
    Check(body.GetPower<MusterActivePower>()==null && body.GetPower<MusterTrainerPower>()==next,"next Muster survives");
    await next.AfterEnergyReset(owner);
    await body.GetPower<MusterActivePower>()!.AfterSideTurnEnd(null!,body.Side,[body]);
    Check(body.GetPower<MusterActivePower>()==null && body.GetPower<MusterTrainerPower>()==null,"restriction ends");
} finally {
    harmony.Unpatch(removePower,mockRemove);
    harmony.Unpatch(applyPower,mockApply);
}
Console.WriteLine("PASS: Harvest cost, Tailwind neighbors, Muster power swap and consecutive turns");
body.CombatState=battle;
var mined=(LandMineTrainer)ModelDb.Card<LandMineTrainer>().ToMutable();
mined.Owner=owner;
var cardsInDiscard=(List<CardModel>)discard.Cards;
cardsInDiscard.Add(mined);
cardsInDiscard.Add(plainAttack);
Check(mined.EnteredDiscard(mined,PileType.None) && mined.EnteredDiscard(mined,PileType.Hand)
    && !mined.EnteredDiscard(mined,PileType.Discard) && !mined.EnteredDiscard(plainAttack,PileType.Hand),"mine entry conditions");
var targets=LightFuseTrainer.Targets(discard);
cardsInDiscard.Remove(mined);
Check(targets.SequenceEqual(new CardModel[]{chainInDiscard,mined}) && mined.Pile!=discard,"fuse snapshot");
var sharpened=(AmbushTrainer)ModelDb.Card<AmbushTrainer>().ToMutable();
sharpened.Owner=owner;
sharpened.MakeFreeFromSharpen();
Check(sharpened.EnergyCost.GetWithModifiers(CostModifiers.Local)==0,"free claw");
emptySlot.Set(0,new BeastCommandPower.Slot{LiveCard=sharpened,CardId=sharpened.Id});
var inSlot=emptySlot.Peek(0)!.LiveCard!;
Check(inSlot.EnergyCost.GetWithModifiers(CostModifiers.Local)==1,"sharpened claw costs one in slot");
var returnedClaw=emptySlot.Take(0)!.LiveCard!;
Check(returnedClaw==sharpened && returnedClaw.EnergyCost.GetWithModifiers(CostModifiers.Local)==1,"replaced claw costs one");
Console.WriteLine("PASS: mine entry, fuse snapshot and Sharpen delivery");
var cullRun=DispatchProxy.Create<MegaCrit.Sts2.Core.Runs.IRunState, PreviewRun>();
await MegaCrit.Sts2.Core.Hooks.Hook.AfterCurrentHpChanged(cullRun,battle,foreignBody,-8);
await MegaCrit.Sts2.Core.Hooks.Hook.AfterCurrentHpChanged(cullRun,battle,body,2);
await MegaCrit.Sts2.Core.Hooks.Hook.AfterCurrentHpChanged(cullRun,battle,body,-3);
var cull=battle.CreateCard<CullTrainer>(owner);
int CullCost(CardModel c)=>c.EnergyCost.GetWithModifiers(CostModifiers.Local);
Check(CullCost(cull)==8,"Cull includes losses before generation, not healing");
((List<CardModel>)draw.Cards).Add(cull);
await cull.AfterCardEnteredCombat(cull);
var copyCull=battle.CloneCard(cull);
((List<CardModel>)draw.Cards).Add(copyCull);
await copyCull.AfterCardEnteredCombat(copyCull);
Check(CullCost(cull)==8 && CullCost(copyCull)==8,"Cull copy and pile entry do not double count");
((PreviewRun)cullRun).Listeners=[cull,copyCull];
await MegaCrit.Sts2.Core.Hooks.Hook.AfterCurrentHpChanged(cullRun,battle,body,-1);
Check(CullCost(cull)==7 && CullCost(copyCull)==7 && CullCost(battle.CreateCard<CullTrainer>(owner))==7,"Cull counts once across copies");
Check(CullLossHistory.Count(handBattle)==0,"separate combat history");
var volley=ModelDb.Card<VolleyTrainer>().ToMutable();
volley.Owner=owner;
((List<CardModel>)draw.Cards).Add(volley);
var combatManager=MegaCrit.Sts2.Core.Combat.CombatManager.Instance;
var turnField=AccessTools.Field(combatManager.GetType(),"_turnState");
var turn=System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(turnField.FieldType);
AccessTools.Property(turn.GetType(),"IsInProgress").SetValue(turn,true);
turnField.SetValue(combatManager,turn);
try {
    var damage=(MegaCrit.Sts2.Core.Localization.DynamicVars.CalculatedDamageVar)volley.DynamicVars["CalculatedDamage"];
    Check(damage.Calculate(body)==13,"Volley: 5 + 4 x 2");
    volley.UpgradeInternal(true);volley.FinalizeUpgradeInternal();
    Check(damage.Calculate(body)==17,"Volley+: 5 + 4 x 3");
} finally { turnField.SetValue(combatManager,null); }
Console.WriteLine("PASS: Cull HP events and Volley single-hit scaling");
InstinctEngine.RecordTrigger(owner);
Check(harvest.TryModifyEnergyCostInCombat(harvest,4,out var floorCost) && floorCost==0,"Harvest cost floor");
var frontPet=new MegaCrit.Sts2.Core.Entities.Creatures.Creature(owner,15,15);
AccessTools.Field(frontPet.GetType(),"_petOwner").SetValue(frontPet,owner);
var frontPower=(WolfCommandPower)ModelDb.Power<WolfCommandPower>().ToMutable();
frontPower.ApplyInternal(frontPet,1,true);
frontPower.AssignRank(1);
var middlePower=(BearCommandPower)ModelDb.Power<BearCommandPower>().ToMutable();
middlePower.ApplyInternal(frontPet,1,true);
middlePower.AssignRank(2);
middlePower.AssignRank(2);
var rearPower=(LionCommandPower)ModelDb.Power<LionCommandPower>().ToMutable();
rearPower.AssignRank(3);
for(int slot=1;slot<=3;slot++){
    var upgradedPower=(WolfCommandPower)ModelDb.Power<WolfCommandPower>().ToMutable();
    upgradedPower.AssignRank(slot,true);
    upgradedPower.AssignRank(slot,true);
    Check(upgradedPower.StartingMaxHp==(slot==1?6:0) && upgradedPower.Instinct==(slot==2?4:0)
        && upgradedPower.StartingStrength==(slot==3?2:0),"upgraded rank "+slot);
}
Console.WriteLine("PASS: Orobas, Bone Horn save/restore and enhanced ranks");
const MegaCrit.Sts2.Core.ValueProps.ValueProp move=MegaCrit.Sts2.Core.ValueProps.ValueProp.Move;
Check(middlePower.Instinct==2 && middlePower.StartingStrength==0 && rearPower.StartingStrength==1 && rearPower.Instinct==0,"rank bonuses");
Check(frontPower.ModifyUnblockedDamageTarget(body,3,move,null)==frontPet &&
    frontPower.ModifyUnblockedDamageTarget(body,3,MegaCrit.Sts2.Core.ValueProps.ValueProp.Unpowered,null)==body &&
    middlePower.ModifyUnblockedDamageTarget(body,3,move,null)==body,"only front absorbs attacks");
var interception=(FallBackTrainerPower)Attach<FallBackTrainerPower>(1);
interception.Guard=teammate;
Check(frontPower.ModifyUnblockedDamageTarget(body,3,move,null)==body &&
    interception.ModifyUnblockedDamageTarget(body,3,move,null)==teammate,"Fall Back priority");
Console.WriteLine("PASS: front intercept, middle instinct, rear strength and Fall Back priority");
var blast = (BlastTrap)ModelDb.Card<BlastTrap>().ToMutable();
var fullyBlocked = new MegaCrit.Sts2.Core.Entities.Creatures.DamageResult(body, move)
    { BlockedDamage = 7, WasFullyBlocked = true };
Check(!blast.CountHit(fullyBlocked) && blast.CountHit(fullyBlocked), "two fully blocked hits trigger Blast Trap");
Check(!blast.CountHit(new(body, move)) && !blast.CountHit(new(body, move) { BlockedDamage = 2 })
    && !blast.CountHit(new(frontPet, move) { UnblockedDamage = 3 }) && blast.CountHit(fullyBlocked),
    "ignore zero and split block-only results");
Check(!blast.CountHit(new(body, move) { BlockedDamage = 3, UnblockedDamage = 1 })
    && blast.CountHit(new(body, move) { UnblockedDamage = 4 }), "mixed hits count once each");
Check(!blast.CountHit(new(frontPet, move) { OriginalTarget = body, UnblockedDamage = 1, OverkillDamage = 4 })
    && !blast.CountHit(new(body, move) { UnblockedDamage = 4 }) && blast.CountHit(fullyBlocked), "overkill counts once");
var savedId = MegaCrit.Sts2.Core.Context.LocalContext.NetId;
try {
    MegaCrit.Sts2.Core.Context.LocalContext.NetId = owner.NetId;
    Check(!BeastLayout.Remote(owner),"local pet visible");
    MegaCrit.Sts2.Core.Context.LocalContext.NetId = owner.NetId + 1;
    Check(BeastLayout.Remote(owner),"remote pet hidden");
} finally { MegaCrit.Sts2.Core.Context.LocalContext.NetId = savedId; }
var attackCommand = BeastAttack.Build(claw, frontPet, 2);
Check(attackCommand.Attacker == frontPet && attackCommand.ModelSource == claw && attackCommand.CardPlay == null
    && attackCommand.DamageProps.HasFlag(move), "beast is the attacker with card source, no player play");
var run = DispatchProxy.Create<MegaCrit.Sts2.Core.Runs.IRunState, PreviewRun>();
AccessTools.Field(owner.GetType(), "_runState").SetValue(owner, run);
var petStrength = ModelDb.Power<MegaCrit.Sts2.Core.Models.Powers.StrengthPower>().ToMutable();
petStrength.ApplyInternal(frontPet, 6, true);
((PreviewRun)run).Listeners = [strength, petStrength];
body.CombatState = frontPet.CombatState = battle;
Check(AccessTools.Property(typeof(MegaCrit.Sts2.Core.Nodes.Combat.NTargetManager),"HoveredNode")!=null,
    "Blood Rite game hover property");
var wolfArea = new Godot.Rect2(100,200,240,150);
var bearArea = new Godot.Rect2(500,70,-200,280);
var cursor = new Godot.Vector2(335,240);
Check(TrainerMod.Patches.BloodRiteBodyTarget.Distance(wolfArea,new(220,275))==0
    && float.IsPositiveInfinity(TrainerMod.Patches.BloodRiteBodyTarget.Distance(wolfArea,new(220,180)))
    && TrainerMod.Patches.BloodRiteBodyTarget.Distance(bearArea,cursor) < TrainerMod.Patches.BloodRiteBodyTarget.Distance(wolfArea,cursor),
    "Blood Rite body, outside, mirrored and overlapping beasts");
var riteBattle = new MegaCrit.Sts2.Core.Combat.CombatState();
var riteOwner = (MegaCrit.Sts2.Core.Entities.Players.Player)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(owner.GetType());
var riteBody = new MegaCrit.Sts2.Core.Entities.Creatures.Creature(riteOwner,60,60);
AccessTools.Field(owner.GetType(),"<Creature>k__BackingField").SetValue(riteOwner,riteBody);
var riteWolf = new MegaCrit.Sts2.Core.Entities.Creatures.Creature(ModelDb.Monster<WolfModel>().ToMutable(),riteBody.Side,null);
AccessTools.Field(riteWolf.GetType(),"_petOwner").SetValue(riteWolf,riteOwner);
var riteEnemy = new MegaCrit.Sts2.Core.Entities.Creatures.Creature(ModelDb.Monster<RatModel>().ToMutable(),MegaCrit.Sts2.Core.Combat.CombatSide.Enemy,null);
riteBody.CombatState=riteWolf.CombatState=riteEnemy.CombatState=riteBattle;
((List<MegaCrit.Sts2.Core.Entities.Creatures.Creature>)riteBattle.Allies).AddRange([riteBody,riteWolf]);
((List<MegaCrit.Sts2.Core.Entities.Creatures.Creature>)riteBattle.Enemies).Add(riteEnemy);
foreach(var loc in new[]{TrainerStrings.CardsZhs,TrainerStrings.CardsEng})
    Check(loc[TrainerStrings.Prefix+"BLOOD_RITE.description"].Contains("[gold]"+loc[TrainerStrings.Prefix+"ANYONE.title"]+"[/gold]") &&
        !string.IsNullOrWhiteSpace(loc[TrainerStrings.Prefix+"ANYONE.description"]),"Blood Rite Any hover and markup");
var collar = (GiantCollar)ModelDb.Relic<GiantCollar>().MutableClone();
collar.Owner=riteOwner;
var wolfRank=(WolfCommandPower)ModelDb.Power<WolfCommandPower>().ToMutable();
wolfRank.ApplyInternal(riteWolf,1,true);
wolfRank.AssignRank(1);
Check(collar.Matches(riteWolf) && !collar.Matches(frontPet) && !collar.Matches(riteBody),"collar rank and owner");
Check(!FormationTargets.Living(owner).Contains(body) && FormationTargets.Living(riteOwner).Single()==riteWolf,"real pets only");
Console.WriteLine("PASS: Giant Collar front rank and owner, formation targets");
var rite = ModelDb.Card<BloodRite>().ToMutable();
rite.Owner=riteOwner;
foreach(bool plus in new[]{false,true}){
    if(plus){rite.UpgradeInternal(true);rite.FinalizeUpgradeInternal();}
    Check(TrainerCard.CanTargetBeasts(rite) && BeastCommands.IsOwnedBeast(riteWolf,riteOwner)
        && rite.IsValidTarget(riteWolf) && rite.IsValidTarget(riteBody) && rite.IsValidTarget(riteEnemy)
        && !rite.IsValidTarget(frontPet) && !rite.IsValidTarget(null)
        && !TrainerMod.Keywords.TrainerKeywords.IsCommand(rite),"Blood Rite targets without assignment");
}
Console.WriteLine("PASS: Blood Rite and upgrade target wolf, player and enemy without assignment");
var sharedMark=(PursuitPower)ModelDb.Power<PursuitPower>().ToMutable();
sharedMark.Applier=foreignBody;
sharedMark.ApplyInternal(riteEnemy,2,true);
decimal PursuitMultiplier(MegaCrit.Sts2.Core.Entities.Creatures.Creature actor) =>
    sharedMark.ModifyDamageMultiplicative(riteEnemy,10,move,actor,null,null);
Check(PursuitMultiplier(riteWolf)==1.5m && PursuitMultiplier(body)==1.5m && PursuitMultiplier(riteBody)==1m,
    "Pursuit benefits teammate wolf and Primal Form, not normal player");
Check(PowerCmd.FindExistingInstanceForStacking(ModelDb.Power<PursuitPower>(),riteEnemy,riteBody)==sharedMark,
    "Pursuit shares duration across appliers");
var otherEnemy=new MegaCrit.Sts2.Core.Entities.Creatures.Creature(ModelDb.Monster<BearModel>().ToMutable(),riteEnemy.Side,null);
var unmarkedEnemy=new MegaCrit.Sts2.Core.Entities.Creatures.Creature(ModelDb.Monster<HawkModel>().ToMutable(),riteEnemy.Side,null);
var huntTargets=new[]{unmarkedEnemy,otherEnemy,riteEnemy};
Check(PursuitPower.Candidates(huntTargets).Single()==riteEnemy,"shared target");
var ownMark=(PursuitPower)ModelDb.Power<PursuitPower>().ToMutable();
ownMark.Applier=riteBody;
ownMark.ApplyInternal(otherEnemy,3,true);
var markedTargets=PursuitPower.Candidates(huntTargets);
var huntRng=new MegaCrit.Sts2.Core.Random.Rng(123);
Check(markedTargets.Count==2 && Enumerable.Range(0,50).Select(_=>huntRng.NextItem(markedTargets)).ToHashSet().SetEquals([riteEnemy,otherEnemy]),
    "Pursuit random selection from distinct marked enemies");
Check(sharedMark.ModifyDamageMultiplicative(unmarkedEnemy,10,move,riteWolf,null,null)==1m &&
    PursuitPower.Candidates([unmarkedEnemy]).Single()==unmarkedEnemy,"Pursuit only boosts marked targets");
Console.WriteLine("PASS: shared Pursuit damage, duration, Primal Form and random marked targets");
var hover = (AmbushTrainer)claw.ClonePreservingMutability();
hover.PreviewActor = frontPet;
hover.UpdateDynamicVarPreview(CardPreviewMode.Normal, null, hover.DynamicVars);
Check(hover.DynamicVars.Damage.PreviewValue == claw.DynamicVars.Damage.BaseValue + 6 &&
    claw.PreviewActor == null && hover.DynamicVars["Hits"].IntValue == claw.DynamicVars["Hits"].IntValue,
    "hover uses pet strength per hit and leaves original untouched");
petStrength.SetAmount(3, true);
hover.UpdateDynamicVarPreview(CardPreviewMode.Normal, null, hover.DynamicVars);
Check(hover.DynamicVars.Damage.PreviewValue == claw.DynamicVars.Damage.BaseValue + 3, "refresh after strength change");
Console.WriteLine("PASS: Blast Trap, remote visibility, beast attack source and pet strength preview");
ModelDb.Inject(typeof(MegaCrit.Sts2.Core.Models.Powers.DexterityPower));
var playerDex = Attach<MegaCrit.Sts2.Core.Models.Powers.DexterityPower>(2);
var beastDex = ModelDb.Power<MegaCrit.Sts2.Core.Models.Powers.DexterityPower>().ToMutable();
beastDex.ApplyInternal(frontPet,5,true);
var previewCombat=DispatchProxy.Create<MegaCrit.Sts2.Core.Combat.ICombatState,PreviewRun>();
((PreviewRun)previewCombat).Listeners=[playerDex,beastDex,strength,petStrength];
body.CombatState=frontPet.CombatState=previewCombat;
// The engine skips combat modifiers when no turn exists in the offline runner.
AccessTools.Property(turn.GetType(),"IsInProgress").SetValue(turn,false);
AccessTools.Property(turn.GetType(),"IsStarting").SetValue(turn,true);
turnField.SetValue(combatManager,turn);
var handPreview=new CardPile(PileType.Hand);
AccessTools.Field(piles.GetType(),"_piles").SetValue(piles,new[]{discard,draw,commands,handPreview});
foreach(var pile in new[]{handPreview,draw,discard}){
    var ready=ModelDb.Card<ReadyTrainer>().ToMutable();
    ready.Owner=owner;
    ((List<CardModel>)pile.Cards).Add(ready);
    ready.UpdateDynamicVarPreview(CardPreviewMode.Normal,null,ready.DynamicVars);
    Check(ready.DynamicVars.Block.PreviewValue==5 && ready.DynamicVars.Block.BaseValue==3,
        $"Ready in {pile.Type} with 2 dexterity: {ready.DynamicVars.Block.PreviewValue}");
    ((List<CardModel>)pile.Cards).Remove(ready);
    var chain=ModelDb.Card<ChainTrap>().ToMutable();
    chain.Owner=owner;
    ((List<CardModel>)pile.Cards).Add(chain);
    chain.UpdateDynamicVarPreview(CardPreviewMode.Normal,null,chain.DynamicVars);
    Check(chain.DynamicVars.Block.PreviewValue==6 && chain.DynamicVars.Damage.PreviewValue==7,
        $"Chain Trap strength/dexterity in {pile.Type}: {chain.DynamicVars.Damage.PreviewValue}/{chain.DynamicVars.Block.PreviewValue}");
    ((List<CardModel>)pile.Cards).Remove(chain);
}
foreach(var template in new TrainerCommandCard[]{ModelDb.Card<GuardMaster>(),ModelDb.Card<GatherStrengthTrainer>(),ModelDb.Card<ToughHideTrainer>()}){
    var preview=(TrainerCommandCard)template.ToMutable();
    preview.Owner=owner;
    preview.PreviewActor=frontPet;
    preview.UpdateDynamicVarPreview(CardPreviewMode.Normal,null,preview.DynamicVars);
    Check(preview.DynamicVars.Block.PreviewValue==preview.DynamicVars.Block.BaseValue+5,preview.Id+" beast dexterity");
    if(preview is ToughHideTrainer) Check(preview.DynamicVars["Bonus"].PreviewValue==10,"bonus does not double count dexterity");
}
foreach(var template in new CardModel[]{ModelDb.Card<StoneToss>(),ModelDb.Card<WatchFire>()}){
    var fixedPower=template.ToMutable();
    fixedPower.Owner=owner;
    ((List<CardModel>)handPreview.Cards).Add(fixedPower);
    foreach(bool plus in new[]{false,true}){
        if(plus){fixedPower.UpgradeInternal(true);fixedPower.FinalizeUpgradeInternal();}
        fixedPower.UpdateDynamicVarPreview(CardPreviewMode.Normal,null,fixedPower.DynamicVars);
        Check(fixedPower.DynamicVars["Amount"].PreviewValue==(fixedPower is WatchFire ? 1 : plus ? 6 : 4),
            fixedPower.Id+" unpowered amount with strength and dexterity");
    }
    ((List<CardModel>)handPreview.Cards).Remove(fixedPower);
}
AccessTools.Field(piles.GetType(),"_piles").SetValue(piles,new[]{discard,draw,commands});
body.CombatState=frontPet.CombatState=battle;
turnField.SetValue(combatManager,null);
Console.WriteLine("PASS: Ready in hand/draw/discard, command dexterity, fixed Stone Toss and Watch Fire");
var strangle=(StrangleTrainer)ModelDb.Card<StrangleTrainer>().ToMutable();
strangle.Owner=owner;
((PreviewRun)run).Listeners=[strangle];
void CheckStrangle(int expected){
    strangle.DynamicVars.Damage.UpdateCardPreview(strangle,CardPreviewMode.Normal,riteEnemy,true);
    Check(strangle.DynamicVars.Damage.PreviewValue==expected,"Strangle preview "+expected);
}
CheckStrangle(20);
strangle.UpgradeInternal(true);
strangle.FinalizeUpgradeInternal();
CheckStrangle(30);
riteEnemy.SetCurrentHpInternal(riteEnemy.MaxHp-1);
CheckStrangle(10);
Check(strangle.ModifyDamageMultiplicative(riteBody,10,move,body,claw,null)==1,"Strangle source only");
var inspire=(InspireTrainer)ModelDb.Card<InspireTrainer>().ToMutable();
Check(!inspire.Includes(frontPet,frontPet) && inspire.Includes(frontPet,riteWolf),"Inspire excludes actor");
inspire.UpgradeInternal(true);
Check(inspire.Includes(frontPet,frontPet),"Inspire+ includes actor");
riteWolf.SetCurrentHpInternal(riteWolf.MaxHp-1);
riteBody.SetCurrentHpInternal(50);
var woundedAlly=new MegaCrit.Sts2.Core.Entities.Creatures.Creature(foreign,1,60);
Check(BattleFuryTrainer.CountWounded(riteOwner,[riteBody,riteWolf,riteEnemy,woundedAlly])==3,"count own pets and enemies");
riteBody.SetCurrentHpInternal(riteBody.MaxHp);
Check(BattleFuryTrainer.CountWounded(riteOwner,riteBattle.Creatures)==2,"recompute after heal");
var follow=(FollowUpTrainer)ModelDb.Card<FollowUpTrainer>().ToMutable();
follow.Owner=owner;
for(int i=1;i<=4;i++){
    InstinctEngine.RecordAction(owner);
    Check(follow.TryModifyEnergyCostInCombat(follow,3,out var fee) && fee==Math.Max(0,3-i),"Follow-Up cost");
}
owner.PlayerCombatState!.IncrementTurnNumber();
Check(!follow.TryModifyEnergyCostInCombat(follow,3,out var resetFee) && resetFee==3,"Follow-Up resets");
Check(ScavengeTrainerPower.Qualifies(riteWolf,false) && !ScavengeTrainerPower.Qualifies(riteWolf,true),"friendly and prevented death");
ModelDb.Inject(typeof(MegaCrit.Sts2.Core.Models.Powers.MinionPower));
ModelDb.Power<MegaCrit.Sts2.Core.Models.Powers.MinionPower>().ToMutable().ApplyInternal(unmarkedEnemy,1,true);
Check(!ScavengeTrainerPower.Qualifies(unmarkedEnemy,false),"minion");
ModelDb.Inject(typeof(MegaCrit.Sts2.Core.Models.Powers.ReattachPower));
otherEnemy.CombatState=riteBattle;
((List<MegaCrit.Sts2.Core.Entities.Creatures.Creature>)riteBattle.Enemies).Add(otherEnemy);
foreach(var segment in new[]{riteEnemy,otherEnemy})
    ModelDb.Power<MegaCrit.Sts2.Core.Models.Powers.ReattachPower>().ToMutable().ApplyInternal(segment,25,true);
Check(!ScavengeTrainerPower.Qualifies(riteEnemy,false),"revivable segment");
riteEnemy.SetCurrentHpInternal(0);
Check(ScavengeTrainerPower.Qualifies(otherEnemy,false),"last segment");
Console.WriteLine("PASS: Strangle previews, Inspire, Battle Fury, Follow-Up, Roar and Scavenge");
public class PreviewRun : DispatchProxy {
    public IEnumerable<AbstractModel> Listeners = [];
    protected override object? Invoke(MethodInfo? method, object?[]? args) =>
        method?.Name == "IterateHookListeners" ? Listeners : throw new NotSupportedException(method?.Name);
}
static class OfflinePetDeath {
    public static readonly List<TestCreature> Killed = new();
    public static bool Capture(TestCreature creature,bool force,ref Task __result) {
        if (!force) throw new Exception("owner death must force beast death");
        Killed.Add(creature);
        __result=Task.CompletedTask;
        return false;
    }
}
static class OfflineRestriction {
    public static UnplayableReason Reason = UnplayableReason.BlockedByHook;
    public static bool Block(ref UnplayableReason reason, ref AbstractModel? preventer, ref bool __result) {
        reason = Reason;
        preventer = null;
        __result = false;
        return false;
    }
}
static class OfflineHover {
    public static bool Raw(ref string __result){__result="";return false;}
    public static bool Keyword(ref MegaCrit.Sts2.Core.HoverTips.IHoverTip __result){
        __result=default(MegaCrit.Sts2.Core.HoverTips.HoverTip);return false;
    }
}

static class OfflineTangled {
    public static bool Tick(PowerModel __0,ref Task __result){
        __0.SetAmount(__0.Amount-1,true);
        __result=Task.CompletedTask;
        return false;
    }
}

static class OfflineMuster {
    public static bool Remove(PowerModel __0,ref Task __result){
        __0.RemoveInternal();
        __result=Task.CompletedTask;
        return false;
    }
    public static bool Apply(PowerModel __1,MegaCrit.Sts2.Core.Entities.Creatures.Creature __2,decimal __3,ref Task __result){
        __1.ApplyInternal(__2,__3,true);
        __result=Task.CompletedTask;
        return false;
    }
}
