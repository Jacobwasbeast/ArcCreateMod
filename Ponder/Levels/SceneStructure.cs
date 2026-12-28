using System.Collections.Generic;
using ArcCreate.Schematics.Templates;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Ponder.Levels;

internal sealed class SceneStructure
{
    internal SceneStructure(SchematicTemplate template)
    {
        Size = template.Size;
        for (int cell = 0; cell < template.CellCount; cell++)
        {
            BlockState state = template.Palette[template.GetIndex(cell)];
            if (state.GetBlock() == ConsolesForever.Blocks.Blocks.Air)
                continue;
            BlockPos pos = template.GetPos(cell);
            Blocks.Add(pos, state);
            if (template.Data.TryGetValue(pos, out CompoundTag saved) &&
                SceneBlockData.Convert(state.GetBlock(), saved) is { } data)
                Data.Add(pos, data);
        }
    }

    internal BlockPos Size { get; }
    internal Dictionary<BlockPos, BlockState> Blocks { get; } = new();
    internal Dictionary<BlockPos, CompoundTag> Data { get; } = new();
}
