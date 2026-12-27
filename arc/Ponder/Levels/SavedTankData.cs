using ArcCreate.Fluids;
using ArcCreate.Fluids.Tanks;
using ArcCreate.Multiblocks;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Ponder.Levels;

internal static class SavedTankData
{
    private const string ControllerTag = "Controller";
    private const string PlaceTag = "LastKnownPos";
    private const string WidthTag = "Size";
    private const string HeightTag = "Height";
    private const string LengthTag = "Length";
    private const string ContentTag = "TankContent";
    private const string CellsTag = "Tanks";
    private const string CellTag = "Tank";
    private const string FluidTag = "Fluid";
    private const string NewNameTag = "id";
    private const string NewAmountTag = "amount";
    private const string NameTag = "FluidName";
    private const string AmountTag = "Amount";

    internal static void ReadTank(CompoundTag saved, CompoundTag data)
    {
        ReadShape(saved, data);
        if (saved.Contains(ContentTag))
            data.Put(TankBlockEntity.ContentTag, ReadContent(saved.GetCompound(ContentTag)));
    }

    internal static void ReadShape(CompoundTag saved, CompoundTag data)
    {
        if (saved.Contains(ControllerTag) && saved.Contains(PlaceTag))
            MultiblockEntity.WriteShape(data, NbtUtils.ReadBlockPos(saved.GetCompound(ControllerTag)) -
                NbtUtils.ReadBlockPos(saved.GetCompound(PlaceTag)), 1, 1);
        else
            MultiblockEntity.WriteShape(data, BlockPos.Zero, saved.GetInt(WidthTag),
                saved.GetInt(saved.Contains(LengthTag) ? LengthTag : HeightTag));
    }

    internal static void ReadSpout(CompoundTag saved, CompoundTag data)
    {
        ListTag cells = saved.GetList(CellsTag, Tag.TagCompound);
        if (cells.Size() > 0)
            data.Put(CellTag, ReadContent(cells.GetCompound(0).GetCompound(ContentTag)));
    }

    internal static void ReadPulley(CompoundTag saved, CompoundTag data)
    {
        data.Put(CellTag, ReadContent(saved.GetCompound(CellTag)));
    }

    private static CompoundTag ReadContent(CompoundTag saved)
    {
        CompoundTag fluid = saved.GetCompound(FluidTag);
        bool isNew = saved.Contains(FluidTag);
        string name = isNew ? fluid.GetString(NewNameTag) : saved.GetString(NameTag);
        int amount = isNew ? fluid.GetInt(NewAmountTag) : saved.GetInt(AmountTag);
        var content = new CompoundTag();
        content.PutString(FluidTag, name);
        content.PutLong(AmountTag, amount * FluidUnits.Smallest);
        return content;
    }
}
