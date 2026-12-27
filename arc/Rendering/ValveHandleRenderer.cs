using System.Collections.Generic;
using Arc.Api.Client.Models;
using ArcCreate.Generators.Valves;
using ArcCreate.Kinetics;
using ArcCreate.Relays;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class ValveHandleRenderer : KineticRenderer
{
    private static readonly Dictionary<Block, SpinningPart> s_parts = new();

    internal static void Request(ModelLoadingContext context)
    {
        foreach (ValveHandleBlock handle in CreateRotation.ValveHandles)
        {
            s_parts.TryAdd(handle, new SpinningPart("block/" + handle.Name, Direction.UP));
            s_parts[handle].Request(context);
        }
    }

    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        var handle = (ValveHandleBlockEntity)entity;
        Direction facing = FacingKineticBlock.FacingOf(state);
        float angle = handle.TurnsWithNetwork
            ? Turned(entity.Speed, partialTicks) + GetOffset(facing.Axis, entity.Pos)
            : handle.GetAngle(partialTicks);
        s_parts[block].Draw(x, y, z, facing, facing.Axis, angle);
        NumberPainter.Draw(Dispatcher, handle, x, y, z);
    }
}
