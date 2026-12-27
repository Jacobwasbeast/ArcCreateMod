using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels.Storage.Fixes;

namespace ArcCreate.Decoration.Copycats;

internal static class MaterialTurning
{
    private const string Facing = "facing";
    private const string Axis = "axis";
    private const string Snowy = "snowy";
    private const string No = "false";
    private static readonly string[] s_switches = { "lit", "powering" };

    internal static BlockState Face(BlockState material, Direction face)
    {
        return Set(Set(ClearSnow(material), Facing, face.Name), Axis, face.Axis.Name);
    }

    internal static BlockState ClearSnow(BlockState material) => Set(material, Snowy, No);

    internal static BlockState Turn(BlockState material)
    {
        if (material.GetBlock() is TrapDoorBlock && material.GetValue(TrapDoorBlock.Open))
            return material.Cycle(TrapDoorBlock.Half);
        if (Find(material, Facing) is AbstractProperty<Direction> facing)
            return Set(material, Facing, Direction.UP.Name) != material || material.GetValue(facing) == Direction.UP
                ? material.Cycle(facing)
                : material.SetValue(facing, material.GetValue(facing).GetClockWise());
        if (Find(material, Axis) is { } axis)
            return material.Cycle(axis);
        foreach (string name in s_switches)
            if (Find(material, name) is { } property)
                return material.Cycle(property);
        return null;
    }

    private static BlockState Set(BlockState material, string name, string wanted)
    {
        if (Find(material, name) is not { } property)
            return material;
        foreach (Boxed value in property.GetPossibleValues())
            if (property.GetName(value) == wanted)
                return material.SetBoxedValue(property, value);
        return material;
    }

    private static Property Find(BlockState material, string name)
    {
        foreach (Property property in material.GetProperties())
            if (property.GetName() == name)
                return property;
        return null;
    }
}
