using System.Collections.Generic;
using System.Diagnostics;
using Arc.Api.Client.Event.Lifecycle;
using ArcCreate.Rendering.Contraptions;
using ArcCreate.Schematics.Templates;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering.Schematics;

internal sealed class SchematicGhost
{
    private const int SectionSize = 8;
    private const int MostLists = 2048;
    private const int MostEntities = 256;
    private const int MostBlocksPerList = 64;
    private const long StepsPerSecond = 500;
    private const int GreaterTest = 4;
    private const int SourceAlpha = 4;
    private const int OneMinusSourceAlpha = 5;
    private const float LeastAlpha = 0.1f;
    private const float FullLight = 240.0f;
    private const float Behind = 1.0f;

    private readonly SchematicLevel _level;
    private readonly BlockRenderer _renderer;
    private readonly List<int> _solid = new();
    private readonly List<int> _translucent = new();
    private readonly List<BlockEntity> _entities = new();
    private readonly List<BlockPos> _waiting = new();
    private readonly BlockPos _sections;
    private int _loads = ModelLoads.Count;
    private int _section;
    private int _cell;

    internal SchematicGhost(Level real, SchematicTemplate template, Mirror mirror)
    {
        Template = template;
        Mirror = mirror;
        _level = new SchematicLevel(real, template, new SchematicPlacement(BlockPos.Zero, Rotation.None, mirror));
        _renderer = new BlockRenderer(_level);
        _sections = new BlockPos(CountSections(template.Size.X), CountSections(template.Size.Y),
            CountSections(template.Size.Z));
        BoundingBox bounds = _level.Bounds;
        Centre = new Vec3((bounds.X0 + bounds.X1 + 1) / 2.0, 0.0, (bounds.Z0 + bounds.Z1 + 1) / 2.0);
    }

    internal SchematicTemplate Template { get; }
    internal Mirror Mirror { get; }
    internal Vec3 Centre { get; }

    private bool IsBuilt => _section >= _sections.X * _sections.Y * _sections.Z ||
                            _solid.Count + _translucent.Count >= MostLists;

    internal void Dispose()
    {
        DeleteAll(_solid);
        DeleteAll(_translucent);
        foreach (BlockEntity entity in _entities)
            ClientBlockEntityEvents.BlockEntityUnload.Invoker()(entity, _level);
        _entities.Clear();
    }

    internal void Build()
    {
        if (_loads != ModelLoads.Count)
            Restart();
        long end = Stopwatch.GetTimestamp() + Stopwatch.Frequency / StepsPerSecond;
        while (!IsBuilt && Stopwatch.GetTimestamp() < end)
            BuildList();
    }

    internal void Draw(float partialTicks, bool isTranslucent)
    {
        Lighting.TurnOn();
        GlStateManager.EnableCull();
        GlStateManager.AlphaFunc(GreaterTest, LeastAlpha);
        GlStateManager.EnablePolygonOffset();
        GlStateManager.PolygonOffset(Behind, Behind);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        GlStateManager.MultiTexCoord2f(FullLight, FullLight);
        if (isTranslucent)
        {
            GlStateManager.EnableBlend();
            GlStateManager.BlendFunc(SourceAlpha, OneMinusSourceAlpha);
            GlStateManager.DepthMask(false);
        }

        Minecraft.GetInstance().Textures.BindTexture(Textures.BlocksLocation);
        foreach (int list in isTranslucent ? _translucent : _solid)
            GlStateManager.CallList(list);
        if (isTranslucent)
        {
            GlStateManager.DepthMask(true);
            GlStateManager.DisableBlend();
        }

        foreach (BlockEntity entity in _entities)
        {
            BlockPos pos = entity.GetBlockPos();
            GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
            BlockEntityRenderDispatcher.Instance.Render(entity, pos.X, pos.Y, pos.Z, partialTicks, isTranslucent, 1.0f,
                true);
        }

        GlStateManager.DisablePolygonOffset();
    }

    private void Restart()
    {
        _loads = ModelLoads.Count;
        Dispose();
        _waiting.Clear();
        _section = 0;
        _cell = 0;
    }

    private void BuildList()
    {
        FillWaiting();
        if (_waiting.Count == 0)
            return;
        Record(false, _solid);
        Record(true, _translucent);
        _waiting.Clear();
    }

    private void FillWaiting()
    {
        BlockPos size = Template.Size;
        BlockPos start = SchematicTemplate.GetPos(_section, _sections);
        const int Cells = SectionSize * SectionSize * SectionSize;
        var section = new BlockPos(SectionSize, SectionSize, SectionSize);
        for (; _cell < Cells && _waiting.Count < MostBlocksPerList; _cell++)
        {
            BlockPos inside = SchematicTemplate.GetPos(_cell, section);
            var local = new BlockPos(start.X * SectionSize + inside.X, start.Y * SectionSize + inside.Y,
                start.Z * SectionSize + inside.Z);
            if (local.X >= size.X || local.Y >= size.Y || local.Z >= size.Z || Template.GetIndex(local) == 0)
                continue;
            BlockPos pos = _level.Placement.Apply(local);
            if (IsHidden(pos))
                continue;
            _waiting.Add(pos);
            AddEntity(pos);
        }

        if (_cell < Cells)
            return;
        _cell = 0;
        _section++;
    }

    private bool IsHidden(BlockPos pos)
    {
        foreach (Direction side in Direction.Values)
            if (!_level.IsSolidRender(pos.Relative(side)))
                return false;
        return true;
    }

    private void AddEntity(BlockPos pos)
    {
        if (_entities.Count < MostEntities && _level.GetBlockState(pos).GetBlock() is IEntityBlock &&
            _level.GetBlockEntity(pos) is { } entity && BlockEntityRenderDispatcher.Instance.HasRenderer(entity))
            _entities.Add(entity);
    }

    private void Record(bool isTranslucent, List<int> lists)
    {
        bool isNeeded = false;
        foreach (BlockPos pos in _waiting)
            isNeeded |= IsTranslucent(pos) == isTranslucent;
        if (!isNeeded)
            return;
        int list = GlStateManager.GenLists(1);
        BufferBuilder builder = Tesselator.GetInstance().Builder;
        GlStateManager.NewList(list, 0);
        builder.Begin();
        bool drew = false;
        foreach (BlockPos pos in _waiting)
        {
            int first = builder.RawBufferIndex;
            if (IsTranslucent(pos) != isTranslucent ||
                !_renderer.TesselateInWorld(_level.GetBlockState(pos), pos, null, null))
                continue;
            drew = true;
            VertexShading.UseLighting(builder, first <= builder.RawBufferIndex ? first : 0);
        }

        builder.End();
        GlStateManager.EndList(list);
        if (drew)
            lists.Add(list);
        else
            GlStateManager.DeleteLists(list, 1);
    }

    private bool IsTranslucent(BlockPos pos) => _level.GetBlockState(pos).GetBlock().GetRenderLayer() != 0;

    private static int CountSections(int size) => (size + SectionSize - 1) / SectionSize;

    private static void DeleteAll(List<int> lists)
    {
        foreach (int list in lists)
            GlStateManager.DeleteLists(list, 1);
        lists.Clear();
    }
}
