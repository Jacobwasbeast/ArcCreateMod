using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcCreate.Contraptions.Movement;
using ArcCreate.Logistics.Funnels;
using ConsolesForever.Blocks;

namespace ArcCreate.Redstone.Detectors;

internal static class CreateDetectors
{
    private const float Hardness = 1.5f;
    private const float Resistance = 6.0f;

    internal static BlockEntityType<SmartObserverBlockEntity> ObserverType { get; private set; }
    internal static BlockEntityType<ThresholdSwitchBlockEntity> ThresholdType { get; private set; }

    internal static void Register()
    {
        ObserverType = CreateRegistry.AddType("content_observer", () => new SmartObserverBlockEntity(),
            Add("content_observer", new SmartObserverBlock()));
        ThresholdType = CreateRegistry.AddType("stockpile_switch", () => new ThresholdSwitchBlockEntity(),
            Add("stockpile_switch", new ThresholdSwitchBlock()));
        FunnelBlockEntity.Moved += SmartObserverBlock.OnFunnelMoved;
        ThresholdChannel.Register();
    }

    private static T Add<T>(string name, T block) where T : DetectorBlock
    {
        CreateRedstone.Add(name, block,
            ArcBlockSettings.Of(Material.Stone, MaterialColor.TerracottaBrown).Strength(Hardness, Resistance)
                .Sounds(SoundType.Stone).BreakByTool(ArcToolTags.Pickaxes).BreakByTool(ArcToolTags.Axes).NonOpaque());
        BlockMovement.Register(block, new DetectorMovement());
        return block;
    }
}
