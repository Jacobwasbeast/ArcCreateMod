using ArcCreate.Schematics.Printing;
using ArcCreate.Schematics.Templates;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Ponder.Levels;

internal static class SceneBlockData
{
    private const string SpeedTag = "Speed";

    private static readonly SchematicPlacement s_unturned = new(BlockPos.Zero, Rotation.None, Mirror.None);

    internal static CompoundTag Convert(Block block, CompoundTag saved)
    {
        if (!BlockData.IsOwn(block))
            return saved;
        CompoundTag data = BlockData.Take(block, saved, s_unturned) ?? new CompoundTag();
        if (saved.Contains(SpeedTag))
            data.PutFloat(SpeedTag, saved.GetFloat(SpeedTag));
        return data;
    }
}
