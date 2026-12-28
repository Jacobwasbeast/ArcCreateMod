using Arc.Api.BlockEntities;
using Arc.Api.Transfer;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;

namespace ArcCreate.Fluids.Hoses;

internal static class CreateHoses
{
    private const float PulleyImpact = 4.0f;

    internal static BlockEntityType<HosePulleyBlockEntity> PulleyType { get; private set; }

    internal static void Register()
    {
        HosePulleyBlock pulley = CreateRegistry.AddBlock("hose_pulley", SoundType.Metal,
            new HosePulleyBlock { StressImpact = PulleyImpact });
        CreateRegistry.AddItem("hose_pulley", new KineticItem(pulley));
        PulleyType = CreateRegistry.AddType("hose_pulley", () => new HosePulleyBlockEntity(), pulley);
        FluidStorage.Sided.RegisterForBlockEntity(PulleyType, (entity, side) => entity.FindStorage(side));
    }
}
