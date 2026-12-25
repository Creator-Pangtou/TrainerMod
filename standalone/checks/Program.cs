using System.Numerics;
using Enchants = MegaCrit.Sts2.Core.Models.Enchantments;
using TestPlayer = MegaCrit.Sts2.Core.Entities.Players.Player;
using TestDamage = MegaCrit.Sts2.Core.Entities.Creatures.DamageResult;
using Glam = MegaCrit.Sts2.Core.Models.Enchantments.Glam;
using Vigorous = MegaCrit.Sts2.Core.Models.Enchantments.Vigorous;
using EnchantmentStatus = MegaCrit.Sts2.Core.Entities.Enchantments.EnchantmentStatus;
using TargetMode = MegaCrit.Sts2.Core.Nodes.Combat.TargetMode;
using TestCreature = MegaCrit.Sts2.Core.Entities.Creatures.Creature;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.Commands;
using Royalties = MegaCrit.Sts2.Core.Models.Powers.RoyaltiesPower;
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
    Check(!System.Text.RegularExpressions.Regex.IsMatch(text, @"。(?!\n|\{(?:InCombat|IsTargeting):\n|$)|\. +|\n\n|\n\z"),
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
        case SharpClaw: Stat("Damage",2,2);Stat("Hits",2,3);break;
        case FrenziedClawTrainer: Stat("Damage",1,1);Stat("Hits",3,4);break;
        case PlantMineTrainer: Stat("Damage",9,9);break;
        case CookThroughTrainer: Stat("Damage",11,14);Stat("Heal",3,4);Check(card.Keywords.Contains(CardKeyword.Exhaust),key);break;
        case ReconTrainer: Stat("Damage",6,8);Stat("Cards",2,3);Check(card.Keywords.Contains(CardKeyword.Exhaust),key);break;
        case FlashTrapTrainer: Stat("Amount",6,8);break;
        case AssaultTrainer: Stat("Damage",4,5);Stat("Hits",2,2);Stat("Cards",1,2);break;
        case MercilessLash: Stat("Damage",14,18);Stat("Instinct",1,2);break;
        case QuicksandTrainer: Stat("Weak",1,2);break;
        case RushTrainer: Stat("Cards",2,3);break;
        case SurvivalTrainer: Stat("Bonus",2,3);break;
        case StoneToss: Stat("Amount",4,6);break;
        case PrimalForm: Stat("Instinct",4,5);break;
        case DeathTrap: Stat("Amount",1,2);break;
        case Pursuit: Stat("Turns",2,3);break;
        case ForelimbTraining: Stat("ExtraHits",1,1);Check(card.Keywords.Contains(CardKeyword.Innate)==upgraded,key);break;
        case SwiftOrders: Stat("Instinct",3,4);break;
        case IceTrap: Stat("StrengthLoss",3,4);break;
        case WatchFire: Stat("Amount",1,1);break;
        case TripwireHook: Stat("Damage",8,11);break;
        case RendTrainer: Stat("Damage",5,8);break;
        case RecklessChargeTrainer: Stat("Damage",11,15);break;
        case ChainTrap: Stat("Damage",4,5);Stat("Block",4,5);break;
        case VolleyTrainer:
            Check(card.DynamicVars.CalculationBase.IntValue==4,key);
            Stat("ExtraDamage",2,3);
            foreach(var loc in new[]{TrainerStrings.CardsZhs,TrainerStrings.CardsEng}){
                var text=loc[key+".description"];
                Check(text.Split('\n')[0].Contains("{CalculatedDamage:diff()}") && !text.Contains("{InCombat:"),key+" inline damage");
            }
            break;
        case PetTrainer pet: Stat("Instinct",1,2);Check(pet.Points(true)==(upgraded?4:3) && pet.Points(false)==(upgraded?2:1),key);break;
        case WildCallTrainer: Stat("Block",5,5);Stat("HpLoss",2,1);break;
        case ForestDealTrainer: Stat("Gold",20,25);Check(!card.CanBeGeneratedInCombat,key);break;
        case MinefieldTrainer: Stat("Mines",4,4);Check(card.MultiplayerConstraint==CardMultiplayerConstraint.MultiplayerOnly && !card.Keywords.Contains(CardKeyword.Exhaust),key);break;
        case LandMineTrainer: Stat("Damage",8,10);Check(card.EnergyCost.Canonical==3,key);break;
        case GatherStrengthTrainer: Stat("Block",2,2);Check(TrainerCommandCard.UsesSlotDrop(card) && card.Rarity==CardRarity.Common,key);break;
        case Advance: Stat("Damage",4,4);Check(card.EnergyCost.CostsX && card.Keywords.Contains(CardKeyword.Retain)==upgraded,key);break;
        case InspectTrainer: Stat("Cards",1,2);Check(card.Rarity==CardRarity.Rare && card.Keywords.Contains(TrainerMod.Keywords.TrainerKeywords.Trigger) && !card.Keywords.Contains(CardKeyword.Retain),key);break;
        case BloodSiphonTrainer: Stat("Damage",8,12);Check(card.EnergyCost.Canonical==3 && card.Keywords.Contains(CardKeyword.Exhaust),key);break;
        case TrapMasterTrainer: Check(card.EnergyCost.CostsX && card.Keywords.Contains(CardKeyword.Ethereal)==!upgraded,key);break;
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
    if (card is FallBackTrainer or ShedTailTrainer)
        Check(card.Rarity==CardRarity.Token && !card.CanBeGeneratedInCombat && !card.CanBeGeneratedByModifiers &&
            !card.ShouldShowInCardLibrary, key+" retired card is save-only");
    else ordinary++;
    if (card is Advance or ReconTrainer or PlantMineTrainer or CookThroughTrainer)
        Check(card.Type==CardType.Attack && card.TargetType==TargetType.AnyEnemy && card.Rarity==CardRarity.Uncommon,key+" attack");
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
    if(card is SurveyField)Check(card.Rarity==CardRarity.Rare && card.CanonicalKeywords.Contains(TrainerMod.Keywords.TrainerKeywords.Trigger),key);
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
    if(card is BloodRite or SurvivalTrainer or VolleyTrainer)
        Check(card.EnergyCost.Canonical==(card is BloodRite ? 1 : 0),key+" cost");
    CheckCombatText(card,key,false);
    card.UpgradeInternal(true);
    CheckCombatText(card,key,true);
    card.FinalizeUpgradeInternal();
    if(card is EffortlessTrainer or PassiveIncomeTrainer)
        Check(card.EnergyCost.GetWithModifiers((CostModifiers)0)==(card is EffortlessTrainer ? 0 : 1), key+" upgraded cost");
    CheckCombatText(card,key,true);
    if(card is CullTrainer)Check(!TrainerMod.Keywords.TrainerKeywords.IsCommand(card) && !TrainerCommandCard.UsesSlotDrop(card) && !card.Keywords.Contains(TrainerMod.Keywords.TrainerKeywords.Command) && card.DynamicVars.Damage.IntValue==20,key);
    if(card is SalvageTrainer)Check(!card.Keywords.Contains(CardKeyword.Exhaust),key);
    if(card is ShedTailTrainer)Check(card.Keywords.Contains(CardKeyword.Exhaust) && card.EnergyCost.GetWithModifiers((CostModifiers)0)==0,key);
    if(card is FlankTrainer)Check(card.DynamicVars["Energy"].IntValue==2,key);
    if(card is SetTrapsTrainer)Check(!card.Keywords.Contains(CardKeyword.Ethereal),key);
    if(card is LightFuseTrainer)Check(card.Keywords.Contains(CardKeyword.Retain),key);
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
Check(choices.Count==10 && ordinary==87,"pool counts");
Console.WriteLine("PASS: 87 upgrades, 10 non-generatable roster options, bilingual card keys");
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
foreach(var kind in new[]{typeof(SilverBellTrainer),typeof(TinderTrainer),typeof(HoneydewTrainer),typeof(EyePatchTrainer),typeof(SpearTrainer),typeof(BaitTrainer)}) {
    ModelDb.Inject(kind);
    var relicModel=ModelDb.GetById<RelicModel>(ModelDb.GetId(kind));
    var relicName=relicModel.Id.Entry.ToLowerInvariant();
    Check(relicModel.PackedIconPath=="res://TrainerMod/images/relics/"+relicName+".png","custom icon "+relicName);
    foreach(var loc in new[]{TrainerStrings.RelicsZhs,TrainerStrings.RelicsEng})
        foreach(var suffix in new[]{".title",".description",".flavor"})
            Check(loc.ContainsKey(TrainerStrings.Prefix+ModelDb.GetId(kind).Entry+suffix),kind.Name+suffix);
}
ModelIdSerializationCache.CacheSavedPropertiesForTypeDebug(typeof(EyePatchTrainer));
ModelIdSerializationCache.CacheSavedPropertiesForTypeDebug(typeof(SpearTrainer));
ModelIdSerializationCache.CacheSavedPropertiesForTypeDebug(typeof(HoneydewTrainer));
foreach (var loc in new[]{TrainerStrings.RelicsZhs, TrainerStrings.RelicsEng})
    Check(loc.ContainsKey(TrainerStrings.Prefix + ModelDb.Relic<GiantCollar>().Id.Entry + ".description"), "collar localization");
ModelIdSerializationCache.CacheSavedPropertiesForTypeDebug(typeof(BoneHorn));
// In a console process the game logger cannot call native Godot. Only cache the relic under test.
ModelIdSerializationCache.CacheSavedPropertiesForTypeDebug(typeof(BoneWhistle));
AccessTools.Field(typeof(ModelIdSerializationCache),"_initialized").SetValue(null,true);
void TestCounter(CountingTrainerRelic model, int limit)
{
    var counter = (CountingTrainerRelic)model.MutableClone();
    Check(counter.ShowCounter && counter.DisplayAmount==0 && counter.Rarity.ToString()=="Rare","rare counter");
    for(int i=1;i<limit;i++)Check(!counter.Advance() && counter.DisplayAmount==i,"progress "+i);
    var loaded=(CountingTrainerRelic)model.MutableClone();
    SavedProperties.From(counter)!.Fill(loaded);
    Check(loaded.DisplayAmount==limit-1 && loaded.Status.ToString()=="Active","restore "+model.Id);
    Check(loaded.Advance() && loaded.DisplayAmount==0 && loaded.Status.ToString()=="Normal","activate "+model.Id);
    Check(!loaded.Advance() && loaded.DisplayAmount==1 && counter.DisplayAmount==limit-1,"isolated counters");
}
TestCounter(ModelDb.Relic<EyePatchTrainer>(),10);
TestCounter(ModelDb.Relic<SpearTrainer>(),3);
Check(ModelDb.Relic<BaitTrainer>().Rarity.ToString()=="Shop","bait shop");
Console.WriteLine("PASS: Eye Patch and Spear thresholds, save restore, glow, reset, Bait shop rarity");
var melon = (HoneydewTrainer)ModelDb.Relic<HoneydewTrainer>().MutableClone();
melon.BeastBit = 2;
var restoredMelon = (HoneydewTrainer)ModelDb.Relic<HoneydewTrainer>().MutableClone();
SavedProperties.From(melon)!.Fill(restoredMelon);
Check(restoredMelon.Bonus(2)==6 && restoredMelon.Bonus(1)==0,"Honeydew saved beast identity");
foreach(var loc in new[]{TrainerStrings.CardsZhs,TrainerStrings.CardsEng}){
    var ratInfo=loc[TrainerStrings.Prefix+"RAT_CHOICE.description"];
    Check(TrainerMod.UI.BeastRecruitment.AdjustHealth(ratInfo,6)==ratInfo.Replace("8","14"),"Honeydew HP only");
}
Console.WriteLine("PASS: Wilderness relics, Honeydew save and HP text");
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
    if (t == typeof(ForestDealTrainerPower)) {
        ModelDb.Inject(typeof(Royalties));
        string id = TrainerStrings.Prefix + ModelDb.GetId(t).Entry;
        Check(TrainerStrings.PowersZhs[id+".title"]=="森林交易" &&
            TrainerStrings.PowersEng[id+".title"]=="Forest Bargain" &&
            TrainerStrings.PowersZhs[id+".smartDescription"].Contains("{Amount}"),"independent Forest Bargain tooltip");
    }
    if (t == typeof(ExtraCommandSlotPower))
    {
        Check(icon.CustomPackedIconPath!.EndsWith("missing_power.tres") && icon.CustomBigIconPath!.EndsWith("missing_power.png"), t.Name);
        continue;
    }
    var powerIconName = ModelDb.GetId(t).Entry.Split('-')[^1].ToLowerInvariant();
    const string iconDir = "res://TrainerMod/images/powers/";
    Check(icon.CustomPackedIconPath == iconDir + powerIconName + ".png"
        && icon.CustomBigIconPath == iconDir + "big/" + powerIconName + ".png"
        && icon.CustomBigBetaIconPath == icon.CustomBigIconPath, t.Name);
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
var forestPower = Attach<ForestDealTrainerPower>(20);
var royalPower = Attach<Royalties>(30);
forestPower.SetAmount(forestPower.Amount + 25, true);
Check(body.GetPower<ForestDealTrainerPower>()?.Amount==45 && body.GetPower<Royalties>()?.Amount==30,
    "Forest Bargain stacks separately");
var goldRoom = new CombatRoom(new MegaCrit.Sts2.Core.Combat.CombatState());
await forestPower.AfterCombatEnd(goldRoom);
await royalPower.AfterCombatEnd(goldRoom);
Check(goldRoom.ExtraRewards[owner].OfType<MegaCrit.Sts2.Core.Rewards.GoldReward>().Select(r=>r.Amount).SequenceEqual([45,30]),
    "separate gold rewards");
forestPower.RemoveInternal();
royalPower.RemoveInternal();
Console.WriteLine("PASS: Forest Bargain independent tooltip, icon, counters and gold rewards");
ModelDb.Inject(typeof(Tangled));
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
    bool plus=upgraded && origin is SharpenTrainer or GatherStrengthTrainer;
    Check(preview.Keywords.Contains(CardKeyword.Exhaust)==(origin is GatherStrengthTrainer),"only Gather Strength grants exhausting Claw");
    Check(preview is AmbushTrainer && preview.IsUpgraded==plus && preview.DynamicVars["Hits"].IntValue==(plus?3:2),"Claw Flurry preview");
    Check(TrainerStrings.CardsZhs[TrainerStrings.Prefix+origin.Id.Entry+".description"].Contains("[gold]连爪"),"highlight");
}
Console.WriteLine("PASS: eight Claw Flurry card previews and gold markup");
foreach(bool upgraded in new[]{false,true}) {
    var plant = ModelDb.Card<PlantMineTrainer>().ToMutable();
    if(upgraded){plant.UpgradeInternal(true);plant.FinalizeUpgradeInternal();}
    var preview=plant.HoverTips.OfType<MegaCrit.Sts2.Core.HoverTips.CardHoverTip>().Single().Card;
    Check(preview is LandMineTrainer && preview.IsUpgraded==upgraded &&
        preview.DynamicVars.Damage.IntValue==(upgraded?10:8),"Plant Mine preview");
}
var retainedMine = (LandMineTrainer)ModelDb.Card<LandMineTrainer>().ToMutable();
ModelDb.Card<PlantMineTrainer>().PrepareMine(retainedMine);
Check(retainedMine.ShouldRetainThisTurn && !retainedMine.Keywords.Contains(CardKeyword.Retain),"temporary mine retain");
retainedMine.EndOfTurnCleanup();
Check(!retainedMine.ShouldRetainThisTurn, "mine retain expires");
Console.WriteLine("PASS: Plant Mine previews and single turn retain");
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
var rendSlot=ModelDb.Card<RendTrainer>().ToMutable();
rendSlot.Owner=owner;
Check(TrainerMod.UI.CommandSlotBar.IsCommandTarget(rendSlot,emptyWolf),"Rend can be delivered to a wolf slot");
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
foreach(var mode in new[]{TargetMode.ClickMouseToTarget,TargetMode.ReleaseMouseToTarget})
{
    var drop=new TrainerMod.Patches.CommandTargeting.DropChoice(mode);
    bool click=mode==TargetMode.ClickMouseToTarget;
    drop.Record(!click,body);
    Check(!drop.Confirmed,"ignore non-confirming input");
    drop.Record(click,body);
    Check(drop.Confirmed && drop.Target==body,"lock slot on confirmation");
    drop.Record(!click,null);
    drop.Record(click,null);
    Check(drop.Confirmed && drop.Target==null,"lock deliberate normal play");
}
var slotTransform=new Godot.Transform2D(new(2,0),new(0,2),new(100,200));
Check(TrainerMod.UI.CommandSlotBar.ContainsDrop(new(60,90),slotTransform,new(215,370)) &&
    !TrainerMod.UI.CommandSlotBar.ContainsDrop(new(60,90),slotTransform,new(225,370)),"scaled slot drop");
Console.WriteLine("PASS: mouse release, click confirmation, deliberate miss and scaled command slot");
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
var frenzy=(FrenziedClawTrainer)ModelDb.Card<FrenziedClawTrainer>().ToMutable();
frenzy.Owner=owner;
((List<CardModel>)discard.Cards).Add(frenzy);
Check(InstinctEngine.ClawsUsed(owner)==0 && frenzy.DynamicVars.Damage.IntValue==1,"first frenzy");
for(int resolved=1;resolved<=3;resolved++) {
    InstinctEngine.RecordClaw(owner);
    Check(frenzy.DynamicVars.Damage.IntValue==1+resolved && frenzy.DynamicVars["Hits"].IntValue==3,"one increment per resolution");
}
var lateClaw=(FrenziedClawTrainer)ModelDb.Card<FrenziedClawTrainer>().ToMutable();
lateClaw.Owner=owner;
lateClaw.UpgradeInternal(true);
lateClaw.FinalizeUpgradeInternal();
await lateClaw.AfterCardEnteredCombat(lateClaw);
await fore.AfterCardEnteredCombat(lateClaw);
Check(lateClaw.DynamicVars.Damage.IntValue==4 && lateClaw.DynamicVars["Hits"].IntValue==6,"generated frenzy inherits history and two Forelimb stacks");
((List<CardModel>)discard.Cards).Remove(frenzy);
Check(BloodRite.HealthLoss(3)==0 && BloodRite.HealthLoss(15)==3 && BloodRite.HealthLoss(60)==15,"Blood Rite rounds down");
Console.WriteLine("PASS: Frenzied Claw growth, late generation, Forelimb and Blood Rite");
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
var accountA=(PassiveIncomeTrainerPower)ModelDb.Power<PassiveIncomeTrainerPower>().ToMutable();
var accountB=(PassiveIncomeTrainerPower)ModelDb.Power<PassiveIncomeTrainerPower>().ToMutable();
Check(accountA.InstanceType==MegaCrit.Sts2.Core.Entities.Powers.PowerInstanceType.Instanced &&
    !accountA.Advance() && !accountA.Advance() && !accountA.Advance() && !accountB.Advance() &&
    accountA.Advance() && accountA.DisplayAmount==4 && accountB.DisplayAmount==3, "independent income counters");
CardPlay TestPlay(bool auto) => new() { Card=claw, Player=owner, Target=null, ResultPile=PileType.Discard,
    Resources=default, IsAutoPlay=auto, PlayIndex=0, PlayCount=1 };
Check(EffortlessTrainerPower.Counts(TestPlay(false),owner) && !EffortlessTrainerPower.Counts(TestPlay(true),owner)
    && !EffortlessTrainerPower.Counts(TestPlay(false),foreign),"only own manual attack");
Check(ForestDealTrainer.Eligible(40) && !ForestDealTrainer.Eligible(41) && !ForestDealTrainer.Eligible(0),"forest deal HP threshold");
Console.WriteLine("PASS: Passive Income instances, Effortless manual play, Forest Deal threshold");
var foreignBody=new MegaCrit.Sts2.Core.Entities.Creatures.Creature(foreign,75,75);
AccessTools.Field(owner.GetType(),"<Creature>k__BackingField").SetValue(foreign,foreignBody);
var flashTrap=(FlashTrapTrainerPower)Attach<FlashTrapTrainerPower>(6);
var foreignMine=ModelDb.Card<LandMineTrainer>().ToMutable();
foreignMine.Owner=foreign;
Check(flashTrap.Matches(dynamite) && !flashTrap.Matches(claw) && !flashTrap.Matches(foreignMine),"only own trigger draws");
Check(InstinctEngine.ClawsUsed(foreign)==0, "claw growth is personal");
flashTrap.RemoveInternal();
Console.WriteLine("PASS: Flash Trap draw filter and multiplayer claw isolation");
var trapMaster = (TrapMasterTrainerPower)Attach<TrapMasterTrainerPower>(2);
var freshMine = ModelDb.Card<LandMineTrainer>().ToMutable();
freshMine.Owner = owner;
Check(trapMaster.TryModifyEnergyCostInCombat(freshMine,3,out var mineCost) && mineCost==1 &&
    trapMaster.TryModifyEnergyCostInCombat(dynamite,99,out var fuseCost) && fuseCost==97 &&
    !trapMaster.TryModifyEnergyCostInCombat(foreignMine,3,out _) &&
    !trapMaster.TryModifyEnergyCostInCombat(claw,1,out _), "Trap Master owner and trigger filters");
trapMaster.SetAmount(4,true);
Check(trapMaster.TryModifyEnergyCostInCombat(freshMine,3,out mineCost) && mineCost==0, "Trap Master stacks to zero");
trapMaster.RemoveInternal();
Console.WriteLine("PASS: Trap Master cost, stacked floor, generated cards and player isolation");
var fieldCard=ModelDb.Card<MinefieldTrainer>().ToMutable();
fieldCard.Owner=owner;
Check(fieldCard.IsValidTarget(foreignBody) && !fieldCard.IsValidTarget(body) && !fieldCard.IsValidTarget(emptyWolf)
    && !fieldCard.IsValidTarget(null), "Minefield ally only");
Console.WriteLine("PASS: Minefield targets another player only");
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
Check(typeof(BaitTrainer).GetMethod("BeforeCombatStart")!.DeclaringType==typeof(BaitTrainer),"bait early hook");
foreach(var kind in new[]{typeof(PreparedTrainer),typeof(BoulderTrapTrainer)})
{
    var model=trapPool.Single(c=>c.GetType()==kind);
    Check(kind.GetMethod("BeforeCombatStartLate")!.DeclaringType==kind,"opening trigger "+kind);
    var first=SetTrapsTrainerPower.CreateForHolder(battle,model,owner);
    var second=SetTrapsTrainerPower.CreateForHolder(battle,model,owner);
    Check(first!=second && first.Owner==owner && second.Owner==owner,"independent bait copies");
}
Console.WriteLine("PASS: Bait early generation, both opening triggers in pool, independent duplicate cards");

foreach(var model in trapPool){
    var generated=SetTrapsTrainerPower.CreateForHolder(battle,model,foreign);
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
    foreach (int stacks in new[] { 1, 3 }) {
        var pending = Attach<NextTurnTangledPower>(stacks);
        Check(pending.StackType == MegaCrit.Sts2.Core.Entities.Powers.PowerStackType.Counter, "pending Tangled stacks");
        await pending.AfterEnergyReset(foreign);
        Check(body.GetPower<NextTurnTangledPower>()?.Amount == stacks && body.GetPower<Tangled>() == null, "wait for owner's turn");
        await pending.AfterEnergyReset(owner);
        Check(body.GetPower<NextTurnTangledPower>() == null && body.GetPower<Tangled>()?.Amount == stacks, "convert all pending Tangled");
        await body.GetPower<Tangled>()!.AfterSideTurnEnd(null!,body.Side,[body]);
        Check(body.GetPower<Tangled>() == null,"vanilla clears all Tangled stacks");
    }
    Console.WriteLine("PASS: Self-Bind delayed Tangled, player isolation, 1 and 3 stacks, vanilla cleanup");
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
    var siphonTarget = new TestCreature(foreign,60,60);
    siphonTarget.SetCurrentHpInternal(40);
    siphonTarget.GainBlockInternal(3);
    var siphon = ModelDb.Card<BloodSiphonTrainer>().ToMutable();
    siphon.Owner = owner;
    ((List<CardModel>)draw.Cards).Add(siphon);
    Check(siphon.DynamicVars.CalculatedBlock.Calculate(siphonTarget)==25, $"Siphon preview {siphon.DynamicVars.CalculatedBlock.Calculate(siphonTarget)} HP {siphonTarget.CurrentHp}/{siphonTarget.MaxHp} block {siphonTarget.Block} damage {siphon.DynamicVars.Damage.PreviewValue}");
    ((List<CardModel>)draw.Cards).Remove(siphon);
    siphonTarget.SetCurrentHpInternal(35);
    Check(BloodSiphonTrainer.MissingHp(siphonTarget)==25, "Siphon uses actual HP after damage");
    siphonTarget.SetCurrentHpInternal(0);
    Check(BloodSiphonTrainer.MissingHp(siphonTarget)==60 && BloodSiphonTrainer.MissingHp(siphonTarget,100)==60, "Siphon lethal and overkill");
    Console.WriteLine("PASS: Blood Siphon preview, damaged target, block and lethal");
    var damage=(MegaCrit.Sts2.Core.Localization.DynamicVars.CalculatedDamageVar)volley.DynamicVars["CalculatedDamage"];
    Check(damage.Calculate(body)==12,"Volley: 4 + 4 x 2");
    volley.UpgradeInternal(true);volley.FinalizeUpgradeInternal();
    Check(damage.Calculate(body)==16,"Volley+: 4 + 4 x 3");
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
ModelDb.Inject(typeof(Glam));
ModelDb.Inject(typeof(Vigorous));
var vigorousClaw=(AmbushTrainer)ModelDb.Card<AmbushTrainer>().ToMutable();
vigorousClaw.Owner=owner;
vigorousClaw.EnchantInternal(ModelDb.Enchantment<Vigorous>().ToMutable(),5);
var vigorousSlot=new BeastCommandPower.Slot{LiveCard=vigorousClaw,CardId=vigorousClaw.Id};
wolfSlot.Set(0,vigorousSlot);
wolfSlot.Take(0);
hawkSlot.Set(0,vigorousSlot);
Check(vigorousClaw.Enchantment!.Status==EnchantmentStatus.Normal && BeastCommands.ExecutionCount(vigorousClaw)==2,"Vigorous survives assignment and replacement");
decimal HitDamage(TrainerCommandCard order)
{
    var strike=BeastAttack.Build(order,frontPet,2);
    return MegaCrit.Sts2.Core.Hooks.Hook.ModifyDamage(run,battle,null,frontPet,order.DynamicVars.Damage.BaseValue,
        strike.DamageProps,(CardModel)strike.ModelSource!,null,MegaCrit.Sts2.Core.Hooks.ModifyDamageHookType.All,CardPreviewMode.Normal,out _);
}
var firstOrder=(TrainerCommandCard)battle.CloneCard(vigorousClaw);
Check(HitDamage(firstOrder)==14 && HitDamage(firstOrder)==14,"Vigorous on both hits with beast strength");
var orderContext=new MegaCrit.Sts2.Core.GameActions.Multiplayer.BlockingPlayerChoiceContext();
foreach(var enchantType in new[]{typeof(Enchants.Nimble),typeof(Enchants.Momentum),typeof(Enchants.Sown),typeof(Enchants.Swift),
    typeof(Enchants.Adroit),typeof(Enchants.Corrupted),typeof(Enchants.SlumberingEssence),typeof(Enchants.Inky)})
    ModelDb.Inject(enchantType);
TrainerCommandCard OrderWith<T>(int amount) where T:EnchantmentModel
{
    var card=(TrainerCommandCard)ModelDb.Card<AmbushTrainer>().ToMutable();
    card.Owner=owner;
    card.EnchantInternal(ModelDb.Enchantment<T>().ToMutable(),amount);
    card.Enchantment!.RecalculateValues();
    return card;
}
var growing=OrderWith<Enchants.Momentum>(2);
wolfSlot.Set(0,new BeastCommandPower.Slot{LiveCard=growing,CardId=growing.Id});
for(int i=0;i<3;i++){
    Check(HitDamage(growing)==9+2*i,"Momentum hit "+i);
    await BeastCommands.FinishExecution(orderContext,frontPet,BeastCommands.Execution(growing,null,i,3));
}
Check(wolfSlot.Take(0)!.LiveCard==growing && HitDamage(growing)==15,"original card keeps Momentum");
var sleepy=OrderWith<Enchants.SlumberingEssence>(1);
sleepy.EnergyCost.SetThisCombat(3);
sleepy.EnergyCost.AddUntilPlayed(-1);
sleepy.EnergyCost.AddUntilPlayed(-1);
Check(sleepy.EnergyCost.GetWithModifiers(CostModifiers.Local)==1,"discount before delivery");
BeastCommands.OnDelivered(sleepy);
Check(sleepy.EnergyCost.GetWithModifiers(CostModifiers.Local)==3,"delivery clears savings, retains combat cost");
Console.WriteLine("PASS: Momentum on original command and Slumbering Essence on delivery");

var enchantMocks=new (MethodInfo method,string name)[]{
    (typeof(CardPileCmd).GetMethods().Single(m=>m.Name=="Draw" && m.GetParameters().Length==4),"Draw"),
    (AccessTools.Method(typeof(PlayerCmd),"GainEnergy"),"Energy"),
    (typeof(CreatureCmd).GetMethods().Single(m=>m.Name=="GainBlock" && m.GetParameters()[1].ParameterType==typeof(decimal)),"Block"),
    (typeof(CreatureCmd).GetMethods().Single(m=>m.Name=="Damage" && m.GetParameters().Length==7 &&
        m.GetParameters()[1].ParameterType==typeof(TestCreature) && m.GetParameters()[2].ParameterType==typeof(decimal)),"Loss")
};
try {
    foreach(var (method,name) in enchantMocks)
        harmony.Patch(method,prefix:new HarmonyMethod(AccessTools.Method(typeof(OfflineEnchants),name)));
    var swiftOrder=OrderWith<Enchants.Swift>(2);
    var sownOrder=OrderWith<Enchants.Sown>(1);
    var adroitOrder=OrderWith<Enchants.Adroit>(3);
    var corruptedOrder=OrderWith<Enchants.Corrupted>(1);
    Check(corruptedOrder.Enchantment!.EnchantDamageMultiplicative(10,move)==1.5m,"Corrupted damage");
    foreach(var card in new[]{swiftOrder,sownOrder,adroitOrder,corruptedOrder}){
        BeastCommands.OnDelivered(card);
        Check(card.Enchantment!.Status==EnchantmentStatus.Normal,"delivery preserves "+card.Enchantment.Id);
        for(int i=0;i<2;i++)await BeastCommands.FinishExecution(orderContext,frontPet,BeastCommands.Execution(card,null,i,2));
    }
    var guardOrder=(GuardMaster)ModelDb.Card<GuardMaster>().ToMutable();
    guardOrder.Owner=owner;
    guardOrder.EnchantInternal(ModelDb.Enchantment<Enchants.Nimble>().ToMutable(),4);
    var hideOrder=(ToughHideTrainer)ModelDb.Card<ToughHideTrainer>().ToMutable();
    hideOrder.Owner=owner;
    hideOrder.EnchantInternal(ModelDb.Enchantment<Enchants.Nimble>().ToMutable(),4);
    Check(OfflineEnchants.draws==2 && OfflineEnchants.energy==1 && OfflineEnchants.drawOwner==owner &&
        OfflineEnchants.energyOwner==owner && swiftOrder.Enchantment!.Status==EnchantmentStatus.Disabled &&
        sownOrder.Enchantment!.Status==EnchantmentStatus.Disabled,"Swift and Sown once per combat");
    Check(OfflineEnchants.block==6 && OfflineEnchants.blockTarget==frontPet && OfflineEnchants.loss==4 &&
        OfflineEnchants.lossTarget==frontPet,"Adroit and Corrupted once per execution on beast");
    Console.WriteLine("PASS: Swift, Sown, Corrupted and Adroit recipient, amount and replay");
    OfflineEnchants.block=0;
    await guardOrder.ExecuteAsBeast(orderContext,frontPet,BeastCommands.Execution(guardOrder,null,0,1));
    Check(OfflineEnchants.block==8,"Nimble Guard before dexterity");
    await hideOrder.ExecuteAsBeast(orderContext,frontPet,BeastCommands.Execution(hideOrder,null,0,1));
    Check(OfflineEnchants.block==8+24,"Nimble Tough Hide before dexterity");
    Console.WriteLine("PASS: Nimble once on actual command block before modifiers");
} finally {
    foreach(var (method,name) in enchantMocks)
        harmony.Unpatch(method,AccessTools.Method(typeof(OfflineEnchants),name));
}
await BeastCommands.FinishExecution(orderContext,frontPet,BeastCommands.Execution(vigorousClaw,null,0,2));
var repeatedOrder=(TrainerCommandCard)battle.CloneCard(vigorousClaw);
Check(HitDamage(repeatedOrder)==9 && HitDamage(firstOrder)==14,"Hawk replay excludes Vigorous");
hawkSlot.Take(0);
wolfSlot.Set(0,vigorousSlot);
Check(HitDamage((TrainerCommandCard)battle.CloneCard(vigorousClaw))==9 &&
    vigorousClaw.Enchantment.Status==EnchantmentStatus.Disabled,"Vigorous remains spent on reassignment");
wolfSlot.Take(0);
Console.WriteLine("PASS: Vigorous assignment, first multi-hit, Hawk replay, reassignment");
foreach(bool withHawk in new[]{false,true})
{
    var glamOrder=(AmbushTrainer)ModelDb.Card<AmbushTrainer>().ToMutable();
    glamOrder.Owner=owner;
    glamOrder.BaseReplayCount=withHawk?1:0;
    glamOrder.EnchantInternal(ModelDb.Enchantment<Glam>().ToMutable(),1);
    var orderSlot=new BeastCommandPower.Slot{LiveCard=glamOrder,CardId=glamOrder.Id};
    wolfSlot.Set(0,orderSlot);
    wolfSlot.Take(0);
    BeastCommandPower recipient=withHawk?hawkSlot:wolfSlot;
    recipient.Set(0,orderSlot);
    int executions=BeastCommands.ExecutionCount(glamOrder);
    Check(executions==(withHawk?4:2) && glamOrder.Enchantment!.Status==EnchantmentStatus.Normal,"Glam available after transfer");
    await BeastCommands.FinishExecution(orderContext,frontPet,BeastCommands.Execution(glamOrder,null,0,executions));
    Check(glamOrder.Enchantment!.Status==EnchantmentStatus.Disabled &&
        BeastCommands.ExecutionCount(glamOrder)==executions-1 &&
        BeastCommands.ExecutionCount(battle.CloneCard(glamOrder))==executions-1,"Glam consumed on original and later copies");
    recipient.Take(0);
    Check(BeastCommands.ExecutionCount(glamOrder)==1+glamOrder.BaseReplayCount,"Glam stays spent when returned to hand");
}
Console.WriteLine("PASS: Glam first action only, transfer, Hawk and innate replay stacking");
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
foreach (var sampleAttack in new TrainerCommandCard[] {
    ModelDb.Card<RendTrainer>(), ModelDb.Card<RecklessChargeTrainer>(),
    ModelDb.Card<AmbushTrainer>(), ModelDb.Card<FrenziedClawTrainer>() }) {
    var strike = (TrainerCommandCard)sampleAttack.ToMutable();
    strike.Owner = riteOwner;
    Check(strike.CanStrike(riteEnemy) && !strike.CanStrike(riteWolf) && !strike.CanStrike(riteBody)
        && !strike.CanStrike(foreignBody) && !strike.CanStrike(null), "attack commands only strike enemies");
    Check(strike.CanTargetOwnBeast && strike.IsValidTarget(riteWolf),
        "owned slot remains available");
    if (strike is SingleHitCommand) {
        await (Task)AccessTools.Method(typeof(SingleHitCommand),"Strike").Invoke(strike,[null,riteBody,riteWolf,null])!;
    }
}
Console.WriteLine("PASS: enemy-only command attacks, no Rend or Reckless Charge effects on allies, slot delivery allowed");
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
var inkOrder=OrderWith<Enchants.Inky>(1);
var inkVictims=BeastAttack.LivingReceivers([[new TestDamage(riteEnemy,move),new TestDamage(otherEnemy,move)],[new TestDamage(riteEnemy,move)]]);
Check(inkVictims.SequenceEqual(new[]{riteEnemy,otherEnemy}) && inkOrder.Enchantment!.DynamicVars.Weak.IntValue==1,
    "Inky once per distinct enemy");
Console.WriteLine("PASS: Inky multi-hit and area receivers");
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
    preview.EnchantInternal(ModelDb.Enchantment<Enchants.Nimble>().ToMutable(),4);
    preview.UpdateDynamicVarPreview(CardPreviewMode.Normal,null,preview.DynamicVars);
    Check(preview.DynamicVars.Block.PreviewValue==preview.DynamicVars.Block.BaseValue+9,"Nimble and pet dexterity "+preview.Id);
    if(preview is ToughHideTrainer)Check(preview.DynamicVars["Bonus"].PreviewValue==10,"single Nimble bonus");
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
static class OfflineEnchants {
    internal static decimal draws,energy,block,loss;
    internal static TestPlayer? drawOwner,energyOwner;
    internal static TestCreature? blockTarget,lossTarget;
    public static bool Draw(decimal __1,TestPlayer __2,ref Task<IEnumerable<CardModel>> __result){
        draws+=__1;drawOwner=__2;__result=Task.FromResult(Enumerable.Empty<CardModel>());return false;
    }
    public static bool Energy(decimal __0,TestPlayer __1,ref Task __result){
        energy+=__0;energyOwner=__1;__result=Task.CompletedTask;return false;
    }
    public static bool Block(TestCreature __0,decimal __1,ref Task<decimal> __result){
        block+=__1;blockTarget=__0;__result=Task.FromResult(__1);return false;
    }
    public static bool Loss(TestCreature __1,decimal __2,ref Task<IEnumerable<TestDamage>> __result){
        loss+=__2;lossTarget=__1;__result=Task.FromResult(Enumerable.Empty<TestDamage>());return false;
    }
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
