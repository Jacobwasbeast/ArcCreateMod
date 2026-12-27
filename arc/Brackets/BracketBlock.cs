using System.Collections.Generic;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Brackets;

public sealed class BracketBlock : DirectionalBlock
{
    private static readonly EnumProperty<BracketType> s_type =
        new("type", typeof(BracketType), new HashSet<BracketType>(BracketType.All));

    public BracketBlock(Material material) : base(material)
    {
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(FacingProperty, Direction.UP)
            .SetValue(SidewaysKineticBlock.AlongFirst, false).SetValue(s_type, BracketType.Shaft));
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        Property[] properties = { FacingProperty, SidewaysKineticBlock.AlongFirst, s_type };
        return new BlockStateDefinition(this, properties, (uint)properties.Length);
    }

    internal BlockState FindFitting(BlockState carrier, Direction side)
    {
        var bracketable = (IBracketable)carrier.GetBlock();
        DirectionAxis along = bracketable.FindBracketAxis(carrier);
        if (along == null || along == side.Axis)
            return null;
        bool isAcross = along != (side.Axis != DirectionAxis.Z ? DirectionAxis.Z : DirectionAxis.Y);
        return DefaultBlockState.SetValue(s_type, bracketable.BracketType).SetValue(FacingProperty, side)
            .SetValue(SidewaysKineticBlock.AlongFirst, isAcross);
    }
}
