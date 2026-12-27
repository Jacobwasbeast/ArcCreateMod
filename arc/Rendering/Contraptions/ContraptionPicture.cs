using System.Collections.Generic;
using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Decoration.Doors;
using ArcCreate.Rendering.Contraptions.Actors;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Rendering.Contraptions;

internal sealed class ContraptionPicture : IContraptionPicture
{
    private const int CellBits = 2;

    private readonly List<RecordedCell> _cells = new();
    private readonly Contraption _contraption;

    internal ContraptionPicture(ContraptionLevel level, Contraption contraption, ContraptionPicture before)
    {
        _contraption = contraption;
        Version = contraption.Version;
        AddActors();
        AddEntities(level, before);
        level.ShownEntities = Entities;
        Record(level);
    }

    internal int Version { get; }
    internal Dictionary<BlockPos, BlockEntity> Entities { get; } = new();
    internal IReadOnlyList<RecordedCell> Cells => _cells;
    internal List<PaintedActor> Actors { get; } = new();

    public BlockEntity Find(BlockPos local)
    {
        return Entities.TryGetValue(local, out BlockEntity entity) ? entity : null;
    }

    public void Reload(MovedBlock block)
    {
        if (Find(block.Pos) is { } entity)
            Load(entity, block);
    }

    public void Dispose()
    {
        foreach (RecordedCell cell in _cells)
            GlStateManager.DeleteLists(cell.List, 1);
        _cells.Clear();
    }

    private void AddActors()
    {
        foreach (ActorContext actor in _contraption.Actors)
            if (_contraption.GetView(actor.Block.Pos) == PortalView.Shown &&
                ActorPainter.Of(actor.State) is { } painter)
                Actors.Add(new PaintedActor(actor, painter));
    }

    private void AddEntities(ContraptionLevel level, ContraptionPicture before)
    {
        foreach (MovedBlock block in _contraption.Blocks.Values)
        {
            Block kind = block.State.GetBlock();
            if (_contraption.GetView(block.Pos) != PortalView.Shown || ActorPainter.Of(block.State) != null ||
                kind is not IEntityBlock holder ||
                holder.NewBlockEntity(level, kind.ConvertBlockStateToLegacyData(block.State)) is not { } entity)
                continue;
            entity.SetLevel(level);
            entity.SetPosition(block.Pos);
            if (!BlockEntityRenderDispatcher.Instance.HasRenderer(entity))
                continue;
            if (block.ClientData != null)
                Load(entity, block);
            if (entity is SlidingDoorBlockEntity door && before?.Find(block.Pos) is SlidingDoorBlockEntity last)
                door.Continue(last);
            Entities[block.Pos] = entity;
        }
    }

    private static void Load(BlockEntity entity, MovedBlock block)
    {
        CompoundTag tag = block.ClientData.Copy();
        tag.PutInt("x", block.Pos.X);
        tag.PutInt("y", block.Pos.Y);
        tag.PutInt("z", block.Pos.Z);
        if (entity is Arc.Api.BlockEntities.IBlockEntityClientSerializable synced)
            synced.FromClientTag(tag);
        else
            entity.Load(tag);
    }

    private void Record(ContraptionLevel level)
    {
        var groups = new Dictionary<(BlockPos Cell, int Layer, int Glow), List<MovedBlock>>();
        foreach (MovedBlock block in _contraption.Blocks.Values)
        {
            PortalView view = _contraption.GetView(block.Pos);
            if (view == PortalView.Hidden || ActorBehaviour.Of(block.State) is { DrawsItself: true })
                continue;
            MovedBlock shown = view == PortalView.Seam ? MakeSeam(block) : block;
            Block kind = shown.State.GetBlock();
            var cell = new BlockPos(block.Pos.X >> CellBits, block.Pos.Y >> CellBits, block.Pos.Z >> CellBits);
            var key = (cell, kind.GetRenderLayer(), kind.GetLightEmission(shown.State));
            if (!groups.TryGetValue(key, out List<MovedBlock> group))
            {
                group = new List<MovedBlock>();
                groups.Add(key, group);
            }

            group.Add(shown);
        }

        level.IsRecording = true;
        foreach (((BlockPos cell, int layer, int glow), List<MovedBlock> group) in groups)
            if (Record(level, group) is int list)
                _cells.Add(new RecordedCell(list, FindCentre(cell), layer != 0, glow));
        level.IsRecording = false;
    }

    private static MovedBlock MakeSeam(MovedBlock block)
    {
        return new MovedBlock(block.Pos, Blocks.PurpleStainedGlass.DefaultBlockState, null, null);
    }

    private static Vector3d FindCentre(BlockPos cell)
    {
        const double Size = 1 << CellBits;
        return new Vector3d((cell.X + 0.5) * Size, (cell.Y + 0.5) * Size,
            (cell.Z + 0.5) * Size);
    }

    private static int? Record(ContraptionLevel level, List<MovedBlock> blocks)
    {
        int list = GlStateManager.GenLists(1);
        BufferBuilder builder = Tesselator.GetInstance().Builder;
        GlStateManager.NewList(list, 0);
        builder.Begin();
        bool drew = false;
        var renderer = new BlockRenderer(level);
        foreach (MovedBlock block in blocks)
        {
            int first = builder.RawBufferIndex;
            if (!renderer.TesselateInWorld(block.State, block.Pos, null, null))
                continue;
            drew = true;
            VertexShading.UseLighting(builder, first <= builder.RawBufferIndex ? first : 0);
        }

        builder.End();
        GlStateManager.EndList(list);
        if (drew)
            return list;
        GlStateManager.DeleteLists(list, 1);
        return null;
    }
}
