using Arc.Api.BlockEntities;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Decoration.Copycats;

public sealed class CopycatBlockEntity : BlockEntity, IBlockEntityClientSerializable
{
    private const string ItemTag = "Item";
    private const string MaterialTag = "Material";

    internal BlockState Material { get; private set; } = CopycatMaterials.Plain;
    internal ItemInstance Consumed { get; set; } = ItemInstance.Empty;
    internal bool IsRefitting { get; set; }

    public override ulong GetType() => CreateCopycats.CopycatType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new CopycatBlockEntity();
        Clone(copy);
        return copy;
    }

    internal void Fill(BlockState material, ItemInstance stack)
    {
        Consumed = stack.Copy();
        Consumed.SetCount(1);
        SetMaterial(material);
    }

    internal void Clear()
    {
        Consumed = ItemInstance.Empty;
        SetMaterial(CopycatMaterials.Plain);
    }

    internal void SetMaterial(BlockState material)
    {
        BlockState state = Level.GetBlockState(Pos);
        if (state.GetBlock() is not CopycatBlock block)
            return;
        Material = material.GetBlock() == Material.GetBlock() ? material : MatchBeside(block, state, material);
        block.Refit(Level, this, state);
        Level.BlockEntityChanged(Pos, this);
        this.Sync();
    }

    public void FromClientTag(CompoundTag tag) => Read(tag);

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        Write(tag);
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Read(tag);
        if (Consumed.IsEmpty() || Consumed.GetItem() is not BlockItem item || item.Block != Material.GetBlock())
        {
            Consumed = ItemInstance.Empty;
            Material = CopycatMaterials.Plain;
        }
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        Write(tag);
        return tag;
    }

    private BlockState MatchBeside(CopycatBlock block, BlockState state, BlockState material)
    {
        foreach (Direction side in Direction.Values)
        {
            BlockPos beside = Pos.Relative(side);
            if (block.IsAlike(state, Level.GetBlockState(beside)) &&
                Level.GetBlockEntity(beside) is CopycatBlockEntity other &&
                other.Material.GetBlock() == material.GetBlock())
                return other.Material;
        }

        return material;
    }

    private void Read(CompoundTag tag)
    {
        Consumed = tag.Contains(ItemTag) ? new ItemInstance(tag.GetCompound(ItemTag)) : ItemInstance.Empty;
        Material = tag.Contains(MaterialTag)
            ? MaterialTurning.ClearSnow(NbtUtils.ReadNamedBlockState(tag.GetCompound(MaterialTag)))
            : CopycatMaterials.Plain;
    }

    private void Write(CompoundTag tag)
    {
        if (CopycatMaterials.IsPlain(Material))
            return;
        if (!Consumed.IsEmpty())
            tag.Put(ItemTag, Consumed.Save(new CompoundTag()));
        tag.Put(MaterialTag, NbtUtils.WriteBlockState(Material));
    }
}
