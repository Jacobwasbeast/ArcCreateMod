using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcCreate.Contraptions.Movement;
using ConsolesForever.Blocks;
using ConsolesForever.Items;
using static ArcCreate.CreateRegistry;

namespace ArcCreate.Contraptions.Chassis;

internal static class CreateChassis
{
    internal const string BlocksUnit = "arccreate.unit.blocks";

    private const float Hardness = 2.0f;
    private const float Resistance = 3.0f;

    private static readonly ChassisMovement s_movement = new();

    internal static LinearChassisBlock Linear { get; private set; }
    internal static LinearChassisBlock SecondaryLinear { get; private set; }
    internal static BlockEntityType<LinearChassisBlockEntity> LinearType { get; private set; }
    internal static BlockEntityType<RadialChassisBlockEntity> RadialType { get; private set; }

    internal static void Register()
    {
        Linear = Add("linear_chassis", new LinearChassisBlock(), MaterialColor.TerracottaBrown);
        SecondaryLinear = Add("secondary_linear_chassis", new LinearChassisBlock(), MaterialColor.Podzol);
        RadialChassisBlock radial = Add("radial_chassis", new RadialChassisBlock(), MaterialColor.Dirt);
        LinearType = AddType("linear_chassis", () => new LinearChassisBlockEntity(), Linear, SecondaryLinear);
        RadialType = AddType("radial_chassis", () => new RadialChassisBlockEntity(), radial);
    }

    private static T Add<T>(string name, T block, MaterialColor color) where T : ChassisBlock
    {
        AddBlock(name, block, ArcBlockSettings.Of(Material.Wood, color).Strength(Hardness, Resistance)
            .Sounds(SoundType.Wood).BreakByTool(ArcToolTags.Axes).BreakByTool(ArcToolTags.Pickaxes));
        BlockMovement.Register(block, s_movement);
        AddItem(name, new BlockItem(block));
        return block;
    }
}
