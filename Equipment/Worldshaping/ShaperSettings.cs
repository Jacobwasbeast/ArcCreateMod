using System;
using Arc.Api.Networking;
using ArcCreate.Equipment.Worldshaping.Brushes;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Equipment.Worldshaping;

internal sealed record ShaperSettings(Brush Brush, BlockPos Size, ShaperTool Tool, ShaperPlacement Placement,
    ShaperPattern Pattern)
{
    private const string SettingsTag = "Shaper";
    private const string BrushTag = "Brush";
    private const string SizeTag = "BrushParams";
    private const string ToolTag = "Tool";
    private const string PlacementTag = "Placement";
    private const string PatternTag = "Pattern";

    internal static ShaperSettings Start { get; } =
        new(Brush.All[0], new BlockPos(1, 1, 1), ShaperTool.Fill, ShaperPlacement.Merged, ShaperPattern.Solid);

    internal static bool IsSet(ItemInstance shaper) => shaper.Tag != null && shaper.Tag.Contains(SettingsTag);

    internal static ShaperSettings Of(ItemInstance shaper)
    {
        if (!IsSet(shaper))
            return null;
        CompoundTag tag = shaper.Tag.GetCompound(SettingsTag);
        return Find(tag.GetString(BrushTag), NbtUtils.ReadBlockPos(tag.GetCompound(SizeTag)), tag.GetString(ToolTag),
            tag.GetString(PlacementTag), tag.GetString(PatternTag));
    }

    internal static ShaperSettings Read(PacketByteBuf buffer)
    {
        return Find(buffer.ReadString(), buffer.ReadBlockPos(), buffer.ReadString(), buffer.ReadString(),
            buffer.ReadString());
    }

    internal void Write(PacketByteBuf buffer)
    {
        buffer.WriteString(Brush.Id).WriteBlockPos(Size).WriteString(Tool.Id).WriteString(Placement.Id)
            .WriteString(Pattern.Id);
    }

    internal void Save(ItemInstance shaper)
    {
        var tag = new CompoundTag();
        tag.PutString(BrushTag, Brush.Id);
        tag.Put(SizeTag, NbtUtils.WriteBlockPos(Size));
        tag.PutString(ToolTag, Tool.Id);
        tag.PutString(PlacementTag, Placement.Id);
        tag.PutString(PatternTag, Pattern.Id);
        if (shaper.Tag == null)
            shaper.SetTag(new CompoundTag());
        shaper.Tag.Put(SettingsTag, tag);
    }

    private static ShaperSettings Find(string brushId, BlockPos size, string tool, string placement, string pattern)
    {
        Brush brush = Brush.Find(brushId) ?? Start.Brush;
        ShaperTool found = ShaperTool.Find(tool);
        return new ShaperSettings(brush, brush.Limit(size),
            Array.IndexOf(brush.Tools, found) < 0 ? brush.Tools[0] : found,
            ShaperPlacement.Find(placement) ?? Start.Placement, ShaperPattern.Find(pattern) ?? Start.Pattern);
    }
}
