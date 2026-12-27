using System;
using System.Collections.Generic;
using ArcCreate.Schematics.Printing;
using ArcCreate.Worlds;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Biomes;
using ConsolesForever.Nbt;

namespace ArcCreate.Schematics.Templates;

internal sealed class SchematicLevel : ImaginaryLevel
{
    private const int LightShift = 4;
    private const int FullLight = 15;

    private readonly BlockState[] _palette;
    private readonly Dictionary<BlockPos, BlockEntity> _entities = new();

    internal SchematicLevel(Level real, SchematicTemplate template, SchematicPlacement placement) : base(real)
    {
        Template = template;
        Placement = placement;
        Bounds = placement.GetBounds(template.Size);
        _palette = Array.ConvertAll(template.Palette, placement.Apply);
    }

    internal SchematicTemplate Template { get; }
    internal SchematicPlacement Placement { get; }
    internal BoundingBox Bounds { get; }
    internal BlockState[] Palette => _palette;

    internal int GetIndex(BlockPos pos) => Template.GetIndex(Placement.Unapply(pos));

    internal CompoundTag FindData(BlockPos pos)
    {
        BlockPos local = Placement.Unapply(pos);
        return Template.Data.TryGetValue(local, out CompoundTag saved)
            ? BlockData.Take(Template.Palette[Template.GetIndex(local)].GetBlock(), saved, Placement)
            : null;
    }

    protected override BlockState StateAt(BlockPos pos) => _palette[GetIndex(pos)];

    public override BlockEntity GetBlockEntity(BlockPos pos)
    {
        if (_entities.TryGetValue(pos, out BlockEntity entity))
            return entity;
        entity = MakeBlockEntity(StateAt(pos), pos);
        if (entity != null && FindData(pos) is { } data)
            SchematicPlacer.Load(entity, data, pos);
        _entities.Add(pos, entity);
        return entity;
    }

    public override bool IsAllEmpty() => Template.CellCount == 0;

    public override Biome GetBiome(BlockPos pos) => Real.GetBiome(pos);

    public override int GetLightColor(BlockPos pos, int lightValue, int cacheIndex) => FullLight << LightShift;

    public override int GetBrightness(LightLayerVariety layer, BlockPos pos) => FullLight;

    public override float GetBrightness(BlockPos pos, int lightValue) => 1.0f;

    public override float GetBrightness(BlockPos pos) => 1.0f;

    public override bool SetBlock(BlockPos pos, BlockState state, int flags, bool forceUpdate) => false;
}
