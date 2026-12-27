using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.ChainConveyors.Packages;

internal sealed class ChainLane
{
    private const string TargetTag = "Target";
    private const string BoxesTag = "Packages";

    internal ChainLane(BlockPos? link)
    {
        Link = link;
    }

    internal BlockPos? Link { get; }
    internal List<ChainBox> Boxes { get; } = new();

    internal static ChainLane Load(CompoundTag tag)
    {
        var lane = new ChainLane(NbtUtils.ReadBlockPos(tag.GetCompound(TargetTag)));
        lane.Load(tag, BoxesTag);
        return lane;
    }

    internal void Load(CompoundTag tag, string name)
    {
        Boxes.Clear();
        ListTag boxes = tag.GetList(name, Tag.TagCompound);
        for (int i = 0; i < boxes.Size(); i++)
            Boxes.Add(ChainBox.Load(boxes.GetCompound(i)));
    }

    internal ListTag SaveBoxes(bool isForClient)
    {
        var boxes = new ListTag();
        foreach (ChainBox box in Boxes)
            boxes.Add(box.Save(isForClient));
        return boxes;
    }

    internal CompoundTag Save(bool isForClient)
    {
        var tag = new CompoundTag();
        if (Link is { } link)
            tag.Put(TargetTag, NbtUtils.WriteBlockPos(link));
        tag.Put(BoxesTag, SaveBoxes(isForClient));
        return tag;
    }
}
