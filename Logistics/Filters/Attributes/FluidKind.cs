using System;
using System.Collections.Generic;
using Arc.Api.Transfer;
using ArcCreate.Processing;
using ConsolesForever.Blocks;
using ConsolesForever.Items;
using ConsolesForever.Util.Text;

namespace ArcCreate.Logistics.Filters.Attributes;

internal sealed class FluidKind : AttributeKind
{
    private const string Nothing = "minecraft:empty";
    private const string NothingLabel = "block.minecraft.air";

    internal FluidKind() : base("has_fluid")
    {
    }

    internal static bool IsContainer(ItemInstance stack) => new ItemContainer(stack).FindFluids() != null;

    internal override string GetLabel(string value)
    {
        return value == Nothing ? L10N.GetString(NothingLabel)
            : Block.ByString(value) is { } fluid ? L10N.GetString(fluid.GetDescriptionId(-1))
            : value;
    }

    internal override void FindValues(ItemInstance stack, List<string> values)
    {
        if (new ItemContainer(stack).FindFluids() is not { } fluids)
            return;
        foreach (FluidVariant fluid in fluids)
            values.Add(GetName(fluid));
        if (fluids.Count == 0)
            values.Add(Nothing);
    }

    internal override Predicate<ItemInstance> MakeTest(string value) => stack => Holds(stack, value);

    private static bool Holds(ItemInstance stack, string name)
    {
        if (new ItemContainer(stack).FindFluids() is not { } fluids)
            return false;
        foreach (FluidVariant fluid in fluids)
            if (GetName(fluid) == name)
                return true;
        return fluids.Count == 0 && name == Nothing;
    }

    private static string GetName(FluidVariant fluid)
    {
        return fluid.IsBlank ? Nothing : Block.BlockRegistry.GetKey(fluid.Fluid).ToString();
    }
}
