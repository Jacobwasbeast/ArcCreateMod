using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;

namespace ArcCreate.Decoration;

public abstract class PropertyBlock : Block
{
    private readonly Property[] _properties;

    protected PropertyBlock(Material material, params Property[] properties) : base(material)
    {
        _properties = properties;
        StoresAllStates = true;
        DerivedInit();
    }

    public override BlockState GetBlockState(int data) => DefaultBlockState;

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, _properties, (uint)_properties.Length);
    }
}
