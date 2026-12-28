using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Schematics.Printing;

internal sealed class PrintedEntity : PrintedPart
{
    private const string DataTag = "Data";

    private readonly CompoundTag _data;

    internal PrintedEntity(BlockPos target, Entity entity) : base(target)
    {
        _data = new CompoundTag();
        entity.Save(_data);
    }

    internal PrintedEntity(BlockPos target, CompoundTag tag) : base(target)
    {
        _data = tag.GetCompound(DataTag);
    }

    internal override BlockState Shown => null;
    protected override string Kind => EntityKind;

    internal override void Place(Level level)
    {
        if (EntityIO.NewEntity(_data.Copy(), level) is { } entity)
            level.AddEntity(entity);
    }

    protected override void Write(CompoundTag tag) => tag.Put(DataTag, _data);
}
