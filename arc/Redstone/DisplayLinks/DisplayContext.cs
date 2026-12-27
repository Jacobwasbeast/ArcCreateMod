using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Redstone.DisplayLinks;

internal readonly record struct DisplayContext(DisplayLinkBlockEntity Link)
{
    internal Level Level => Link.Level;
    internal CompoundTag Config => Link.Config;
    internal BlockPos SourcePos => Link.SourcePos;
    internal BlockPos TargetPos => Link.TargetPos;
    internal BlockEntity SourceEntity => Level.GetBlockEntity(SourcePos);
    internal BlockEntity TargetEntity => Level.GetBlockEntity(TargetPos);
}
