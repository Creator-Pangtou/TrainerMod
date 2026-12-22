using System.Numerics;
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
    var stitched = BeastLayout.FlyingOffset(false, paired, slot);
    Check(hawk.Y == -380f && stitched.Y == -380f, "flight height");
    Check(hawk.Y+43 <= -295-36 && stitched.Y+32 <= -295-36, "head clearance");
    Check(hawk.X <= -150 && stitched.X >= 150, "clear central lane");
    if (paired) Check(stitched.X-hawk.X >= 320f, "wing clearance");
    if (slot) Check(stitched.X >= 190, "player command slot");
}
Console.WriteLine("PASS: flying anchors");
var row = new string?[3];
var summonOrder = new[] { "bear", "wolf", "rat" };
var expectedX = new[] { -318f, 348f, 622f };
for (int i = 2; i >= 0; i--)
{
    var pos = BeastLayout.GroundOffset(row, summonOrder, summonOrder[i]);
    Check(pos?.X == expectedX[i] && pos?.Y == 10, "ground summon order");
}
for (int gap = 0; gap < 3; gap++)
{
    var copy = (string?[])row.Clone();
    var next = summonOrder.Where((_, i) => i != gap).Append("turtle").ToArray();
    Check(BeastLayout.GroundOffset(copy, next, "turtle")?.X == expectedX[gap], "first empty ground slot");
    for (int j = 0; j < 3; j++)
        if (j != gap) Check(copy[j] == summonOrder[j], "preserve survivors");
}
for (int e = -1; e < 3; e++)
{
    var placements = expectedX.Select(x=>BeastLayout.ElephantSpacing(new Godot.Vector2(x,10),e)).ToArray();
    Check(placements.All(p=>p.Y==10), "same ground line");
    Check(placements[0].X + (e==0?226:136) <= -166-8 && placements[1].X - (e==1?183:145) >= 187+8, "trainer clearance");
    Check(placements[2].X-placements[1].X >= (e==1?226+119+8:e==2?136+183+8:136+119+8), "elephant clearance");
}
Console.WriteLine("PASS: elephant spacing in each ground slot");
var secondRow = new string?[3];
Check(BeastLayout.GroundOffset(secondRow, new[]{"rat"}, "rat")?.X == -318 && row[0] == "bear", "separate rows");
Console.WriteLine("PASS: ground order, vacancies and independent owners");
var cards=types.Where(t=>typeof(TrainerCard).IsAssignableFrom(t)&&!t.IsAbstract).ToArray();
string[] recruitIds = ["wolf","rat","turtle","rabbit","hawk","stitched","fox","bear","lion","elephant"];
foreach (var loc in new[] { TrainerStrings.CardsZhs, TrainerStrings.CardsEng })
foreach (var (key, text) in loc.Where(pair => pair.Key.EndsWith(".description")))
{
    Check(!System.Text.RegularExpressions.Regex.IsMatch(text, @"。(?!\n|$)|\. +|\n\n|\n\z"),
        $"Check sentence breaks: {key}");
}
Console.WriteLine("PASS: bilingual card description line breaks");
foreach(var loc in new[]{TrainerStrings.CardsZhs,TrainerStrings.CardsEng})
    foreach(var ui in new[]{"RECRUIT.prompt", "TEAM.prompt", "TEAM.active"})
        Check(!string.IsNullOrWhiteSpace(loc[TrainerStrings.Prefix+ui]),ui);
for(int count=1;count<=4;count++)
foreach(float width in new float[]{1120,1280,1600,1920}) {
    var x=Enumerable.Range(0,count).Select(i=>TrainerMod.UI.BeastFormation.RowX(width,count,i)).ToArray();
    Check(Math.Abs(x[0]+x[^1]-width)<.01f && x[0]>=149.9f, "centered formation");
    for(int i=1;i<count;i++)Check(x[i]-x[i-1]>270,"hover spacing");
}
Console.WriteLine("PASS: formation layout at four widths, solo through full roster");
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
    if(card is AllOutAttack){
        Check(card.TargetType==TargetType.AllAllies && card.IsValidTarget(null),"All Out Attack must play without a target");
        Check(TrainerCard.CanTargetBeasts(card) && card.DynamicVars.Strength.BaseValue==2,key);
    }
    if(card is RendTrainer)Check(card.DynamicVars.Damage.IntValue==5 && !card.CanonicalKeywords.Contains(CardKeyword.Exhaust),key);
    if(card is RecklessChargeTrainer)Check(card.DynamicVars.Damage.IntValue==13 && card.EnergyCost.GetWithModifiers((CostModifiers)0)==2,key);
    if(card is ToughHideTrainer hide)Check(hide.BeastBlock==20 && hide.DynamicVars.Block.IntValue==10 && hide.CanonicalKeywords.Contains(CardKeyword.Exhaust),key);
    if(card is HandsOnTrainer)Check(card.DynamicVars["Amount"].IntValue==2,key);
    if(card is SurveyField)Check(card.CanonicalKeywords.Contains(TrainerMod.Keywords.TrainerKeywords.Trigger),key);
    if(card is FeedBeasts or TakeCoverTrainer)
        Check(card.Rarity==CardRarity.Uncommon && card.Type==CardType.Skill &&
              card.EnergyCost.GetWithModifiers((CostModifiers)0)==1,key);
    if(card is FeedBeasts)Check(card.DynamicVars.Strength.IntValue==3,key);
    if(card is TakeCoverTrainer)Check(card.DynamicVars.Block.IntValue==6,key);
    if(card is SelfBind)Check(card.DynamicVars.Block.IntValue==11,key);
    Check(card.MaxUpgradeLevel==1,key);
    if(card is SnareTrap)Check(card.TargetType==TargetType.AnyEnemy,key);
    card.UpgradeInternal(true);card.FinalizeUpgradeInternal();
    if(card is SnareTrap)Check(card.TargetType==TargetType.AllEnemies,key);
    if(card is FeedBeasts)Check(card.DynamicVars.Strength.IntValue==4,key);
    if(card is TakeCoverTrainer)Check(card.DynamicVars.Block.IntValue==8,key);
    if(card is SelfBind)Check(card.DynamicVars.Block.IntValue==14,key);
    if(card is ReserveFood)Check(card.DynamicVars["Energy"].IntValue==3,key);
    if(card is GuardMaster)Check(card.DynamicVars.Block.IntValue==6,key);
    if(card is AmbushTrainer)Check(card.DynamicVars["Hits"].IntValue==3,key);
    if(card is SurveyField)Check(card.EnergyCost.GetWithModifiers((CostModifiers)0)==1 && !card.CanonicalKeywords.Contains(CardKeyword.Exhaust),key);
    if(card is AllOutAttack){
        Check(card.TargetType==TargetType.AllAllies && card.IsValidTarget(null),"All Out Attack must play without a target");
        Check(TrainerCard.CanTargetBeasts(card) && card.DynamicVars.Strength.BaseValue==3,key);
    }
    if(card is RendTrainer)Check(card.DynamicVars.Damage.IntValue==8,key);
    if(card is RecklessChargeTrainer)Check(card.DynamicVars.Damage.IntValue==17,key);
    if(card is ToughHideTrainer plusHide)Check(plusHide.BeastBlock==25 && plusHide.DynamicVars.Block.IntValue==10,key);
    if(card is HandsOnTrainer)Check(card.DynamicVars["Amount"].IntValue==3,key);
    if(card is HasteTrainer)Check(card.EnergyCost.GetWithModifiers((CostModifiers)0)==0,key);
}
Check(choices.Count==10 && ordinary==47,"pool counts");
Console.WriteLine("PASS: 47 upgrades, 10 non-generatable roster options, bilingual card keys");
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
Check(ModelDb.Card<AllOutAttack>().IsValidTarget(null),"all allies after patches");
Console.WriteLine("PASS: All Out Attack and upgrade allow untargeted play, 2/3 strength");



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
var wolfSlot=(WolfCommandPower)ModelDb.Power<WolfCommandPower>().ToMutable();
var hawkSlot=(HawkCommandPower)ModelDb.Power<HawkCommandPower>().ToMutable();
var turtleSlot=ModelDb.Power<TurtleCommandPower>();
Check(wolfSlot.SlotCount==1 && InstinctEngine.EndGain(wolfSlot,2)==3,"wolf");
Check(InstinctEngine.EndGain(turtleSlot,1)==0 && InstinctEngine.EndGain(turtleSlot,2)==3,"turtle parity");
Check(InstinctEngine.EndGain(ModelDb.Power<RatCommandPower>(),5)==5,"rat growth");
Check(InstinctEngine.TriggerGain(wolfSlot,0)==0 && InstinctEngine.TriggerGain(wolfSlot,2)==2 &&
    InstinctEngine.TriggerGain(hawkSlot,0)==3 && InstinctEngine.TriggerGain(hawkSlot,3)==6,"hawk and reflex");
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
var blockedGuard = ModelDb.Card<GuardMaster>().ToMutable();
blockedGuard.Owner = owner;
Check(!blockedGuard.CanPlayTargeting(body), "ordinary self play remains blocked");
var form=(PrimalFormPower)Attach<PrimalFormPower>(3);
form.Set(0,new BeastCommandPower.Slot{LiveCard=claw, CardId=claw.Id});
form.Instinct=2;
Check(BeastCommands.GetCommandPower(body)==form && InstinctEngine.EndGain(form,1)==3,"primal slot");
Check(!blockedGuard.CanPlay() && blockedGuard.CanPlayTargeting(body), "skill may only be delivered");
Check(!claw.CanPlay() && claw.CanPlayTargeting(body), "attack may only be delivered");
OfflineRestriction.Reason |= UnplayableReason.EnergyCostTooHigh;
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
Check(Enumerable.Range(1,5).Count(_=>rabbit.CountDraw())==2 && rabbit.CountDraw(),"rabbit carries odd draw");
var freshRabbit=(RabbitCommandPower)ModelDb.Power<RabbitCommandPower>().ToMutable();
Check(!freshRabbit.CountDraw() && freshRabbit.CountDraw(),"rabbit starts clean");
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
var chainInDiscard=ModelDb.Card<ChainTrap>().ToMutable();
var chainInDraw=ModelDb.Card<ChainTrap>().ToMutable();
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
Console.WriteLine("PASS: Rabbit draw pairs, Rend, hawk exhaust and Chain Trap reshuffle");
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
