using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;
using TrainerMod.Systems;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;

namespace TrainerMod.Content.Relics;

[Pool(typeof(TrainerRelicPool))]
public sealed class GiantCollar : CustomRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;
#if TRAINER_115
    private const string RelicDir = Trainer.ResourceRoot + "/images/relics/";
    protected override string IconBaseName => "giant_collar";
    public override string PackedIconPath => RelicDir + IconBaseName + ".png";
    protected override string PackedIconOutlinePath => RelicDir + IconBaseName + "_outline.png";
    protected override string BigIconPath => RelicDir + "big/" + IconBaseName + ".png";
#else
    protected override string IconBaseName => "vajra";
#endif

    internal bool Matches(Creature creature) =>
        creature.PetOwner == Owner && BeastCommands.GetCommandPower(creature)?.Rank == 1;

    public override async Task AfterDeath(PlayerChoiceContext ctx, Creature creature,
#if TRAINER_115
        MegaCrit.Sts2.Core.Models.CardModel? source,
#endif
        bool wasRemovalPrevented, float deathAnimLength)
    {
        if (wasRemovalPrevented || !Matches(creature)
            || Owner.Creature.CombatState is not { } combat) return;
        Flash();
        await CreatureCmd.Damage(ctx, combat.HittableEnemies, creature.MaxHp, ValueProp.Unpowered, Owner.Creature);
    }
}
