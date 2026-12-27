using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Schematics.Printing;

internal abstract class PrintedPart
{
    private const string KindTag = "Kind";
    private const string TargetTag = "Target";
    protected const string BlockKind = "Block";
    protected const string BeltKind = "Belt";
    protected const string EntityKind = "Entity";

    protected PrintedPart(BlockPos target)
    {
        Target = target;
    }

    internal BlockPos Target { get; }
    internal abstract BlockState Shown { get; }
    protected abstract string Kind { get; }

    internal static PrintedPart Load(CompoundTag tag)
    {
        BlockPos target = BlockPos.DecompressBlockPos(tag.GetLong(TargetTag));
        return tag.GetString(KindTag) switch
        {
            BlockKind => new PrintedBlock(target, tag),
            BeltKind => new PrintedBelt(target, tag),
            EntityKind => new PrintedEntity(target, tag),
            _ => null
        };
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        tag.PutString(KindTag, Kind);
        tag.PutLong(TargetTag, Target.CompressBlockPos());
        Write(tag);
        return tag;
    }

    internal abstract void Place(Level level);

    protected abstract void Write(CompoundTag tag);
}
