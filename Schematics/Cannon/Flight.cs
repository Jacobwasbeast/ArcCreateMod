using System;
using ArcCreate.Schematics.Printing;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Schematics.Cannon;

internal sealed class Flight
{
    private const int LeastTicks = 10;
    private const double TicksPerRoot = 4.0;
    private const string IdTag = "Id";
    private const string TargetTag = "Target";
    private const string TotalTag = "Total";
    private const string LeftTag = "Left";
    private const string StateTag = "State";
    private const string IconTag = "Icon";
    private const string PartTag = "Part";

    private readonly PrintedPart _part;

    internal Flight(int id, BlockPos from, PrintedPart part, ItemInstance icon)
    {
        Id = id;
        Target = part.Target;
        Shown = part.Shown;
        Icon = icon;
        TotalTicks = (int)Math.Max(LeastTicks, Math.Sqrt(Math.Sqrt(Target.DistSqr(from))) * TicksPerRoot);
        TicksLeft = TotalTicks;
        _part = part;
    }

    internal Flight(CompoundTag tag)
    {
        Id = tag.GetInt(IdTag);
        Target = BlockPos.DecompressBlockPos(tag.GetLong(TargetTag));
        TotalTicks = Math.Max(LeastTicks, tag.GetInt(TotalTag));
        TicksLeft = tag.GetInt(LeftTag);
        if (tag.Contains(StateTag))
            Shown = NbtUtils.ReadNamedBlockState(tag.GetCompound(StateTag));
        Icon = tag.Contains(IconTag) ? new ItemInstance(tag.GetCompound(IconTag)) : ItemInstance.Empty;
        if (tag.Contains(PartTag))
            _part = PrintedPart.Load(tag.GetCompound(PartTag));
    }

    internal int Id { get; }
    internal BlockPos Target { get; }
    internal BlockState Shown { get; }
    internal ItemInstance Icon { get; }
    internal int TotalTicks { get; }
    internal int TicksLeft { get; private set; }

    internal bool Advance() => --TicksLeft <= 0;

    internal void Land(Level level)
    {
        if (_part != null)
            PrintJobs.Land(level, _part);
    }

    internal CompoundTag Save(bool isWhole)
    {
        var tag = new CompoundTag();
        tag.PutInt(IdTag, Id);
        tag.PutLong(TargetTag, Target.CompressBlockPos());
        tag.PutInt(TotalTag, TotalTicks);
        tag.PutInt(LeftTag, TicksLeft);
        if (Shown != null)
            tag.Put(StateTag, NbtUtils.WriteBlockState(Shown));
        if (!Icon.IsEmpty())
            tag.Put(IconTag, Icon.Save(new CompoundTag()));
        if (isWhole && _part != null)
            tag.Put(PartTag, _part.Save());
        return tag;
    }
}
