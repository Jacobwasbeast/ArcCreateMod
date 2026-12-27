using ArcCreate.Packages.Ports;
using ArcCreate.Stock.Gauges;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Ponder.Levels;

internal static class SavedPackageData
{
    private const string LinksTag = "Connections";
    private const string TargetTag = "Target";
    private const string AddressTag = "AddressFilter";
    private const string AcceptsTag = "AcceptsPackages";
    private const string YawTag = "PlacedYaw";
    private const string KindTag = "type";
    private const string OffsetTag = "relative_pos";
    private const string PositionTag = "chain_pos";
    private const string LinkTag = "connection";
    private const string FlippedTag = "flipped";
    private const int Axes = 3;

    private static readonly string[] s_wires = { "Targeting", "TargetedBy", "TargetedByLinks", "Freq" };

    internal static void ReadConveyor(CompoundTag saved, CompoundTag data)
    {
        ListTag links = saved.GetList(LinksTag, Tag.TagIntArray);
        var offsets = new ListTag();
        for (int i = 0; i < links.Size(); i++)
            offsets.Add(NbtUtils.WriteBlockPos(ReadPos(links.GetIntArray(i))));
        data.Put(LinksTag, offsets);
    }

    internal static void ReadPort(CompoundTag saved, CompoundTag data)
    {
        data.PutString(AddressTag, saved.GetString(AddressTag));
        data.PutBoolean(AcceptsTag, saved.GetBoolean(AcceptsTag));
        data.PutFloat(YawTag, saved.GetFloat(YawTag));
        if (!saved.Contains(TargetTag))
            return;
        CompoundTag target = saved.GetCompound(TargetTag);
        if (target.GetString(KindTag) != CreateMod.Id + ":" + ChainTarget.KindName)
            return;
        BlockPos? link = target.Contains(LinkTag) ? ReadPos(target.GetIntArray(LinkTag)) : null;
        data.Put(TargetTag, new ChainTarget(ReadPos(target.GetIntArray(OffsetTag)), link,
            target.GetFloat(PositionTag), target.GetBoolean(FlippedTag)).Save(new CompoundTag()));
    }

    internal static void ReadGauge(CompoundTag saved, CompoundTag data)
    {
        for (int slot = 0; slot < GaugeSlots.Count; slot++)
        {
            string name = GaugeSlots.NameOf(slot);
            if (!saved.Contains(name))
                continue;
            CompoundTag panel = saved.GetCompound(name).Copy();
            foreach (string wire in s_wires)
                panel.Remove(wire);
            data.Put(name, panel);
        }
    }

    private static BlockPos ReadPos(int[] values)
    {
        return values.Length == Axes ? new BlockPos(values[0], values[1], values[2]) : BlockPos.Zero;
    }
}
