using System;
using System.Collections.Generic;
using ArcCreate.Belts;
using ArcCreate.Contraptions.Movement;
using ArcCreate.Schematics.Requirements;
using ArcCreate.Schematics.Templates;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Schematics.Printing;

internal sealed class SchematicPrinter
{
    private const string StageTag = "Stage";
    private const string IndexTag = "Index";

    private static readonly HashSet<Block> s_deferred = new();

    private readonly SchematicLevel _level;
    private readonly BlockState[] _printed;
    private readonly bool[] _isDeferred;
    private readonly BlockPos _size;
    private int _index = -1;

    internal SchematicPrinter(SchematicLevel level)
    {
        _level = level;
        BoundingBox bounds = level.Bounds;
        _size = new BlockPos(bounds.GetXSpan(), bounds.GetYSpan(), bounds.GetZSpan());
        _printed = Array.ConvertAll(level.Palette, BlockReset.Of);
        _isDeferred = Array.ConvertAll(level.Palette, IsDeferred);
    }

    internal PrintStage Stage { get; private set; }
    internal BlockPos Target { get; private set; }

    internal SchematicLevel Level => _level;
    private bool IsEntity => Stage == PrintStage.Entities;
    internal int CellCount => _size.X * _size.Y * _size.Z;

    internal static void Defer(Block block) => s_deferred.Add(block);

    internal bool Advance(ref int budget)
    {
        while (Stage < PrintStage.Entities && budget-- > 0)
        {
            if (++_index >= CellCount)
            {
                _index = -1;
                Stage++;
                continue;
            }

            Target = GetPos(_index);
            if (_isDeferred[_level.GetIndex(Target)] == (Stage == PrintStage.Deferred))
                return true;
        }

        while (IsEntity && budget-- > 0)
        {
            if (++_index >= _level.Template.Entities.Count)
            {
                Stage = PrintStage.Done;
                break;
            }

            Target = _level.Template.Entities[_index].GetBlock(_level.Placement);
            if (_level.Bounds.IsInside(Target))
                return true;
        }

        return false;
    }

    internal BlockState GetPrinted(BlockPos pos) => _printed[_level.GetIndex(pos)];

    internal BlockPos GetPos(int index)
    {
        return new BlockPos(_level.Bounds.X0 + index % _size.X, _level.Bounds.Y0 + index / _size.X / _size.Z,
            _level.Bounds.Z0 + index / _size.X % _size.Z);
    }

    internal bool ShouldPlace(Level world, IPrintRule rule) => IsEntity || ShouldPlace(world, Target, rule);

    internal bool ShouldPlace(Level world, BlockPos pos, IPrintRule rule)
    {
        BlockState state = GetPrinted(pos);
        if (!world.HasChunkAt(pos) || world.IsOutsideBuildHeight(pos) || !world.WorldBorder.IsWithinBounds(pos))
            return false;
        BlockState replaced = world.GetBlockState(pos);
        if (replaced == state && world.GetBlockEntity(pos) is not IMergedBlockEntity)
            return false;
        BlockState partner = SchematicPlacer.FindPartner(pos, state) is { } other
            ? world.GetBlockState(other.Pos)
            : null;
        if (replaced.GetBlock().IsIndestructible() || partner != null && partner.GetBlock().IsIndestructible())
            return false;
        return rule.Allows(pos, state, replaced, partner);
    }

    internal ItemRequirement GetCost(Level world)
    {
        if (!IsEntity)
            return BlockCosts.Of(_level, Target, GetPrinted(Target));
        return MakeEntity(world) is { } entity ? EntityCosts.Of(entity) : ItemRequirement.Invalid;
    }

    internal PrintedPart MakePart(Level world)
    {
        if (IsEntity)
            return MakeEntity(world) is { } entity ? new PrintedEntity(Target, entity) : null;
        BlockState state = GetPrinted(Target);
        if (state.GetBlock() is DoorBlock)
            state = state.FillVirtualBlockStateProperties(_level, Target);
        return BeltBlock.IsBelt(state)
            ? PrintedBelt.Make(_level, Target, state)
            : new PrintedBlock(Target, state, _level.FindData(Target));
    }

    internal void Load(CompoundTag tag)
    {
        Stage = (PrintStage)tag.GetByte(StageTag);
        _index = tag.GetInt(IndexTag);
        if (_index < 0 || Stage == PrintStage.Done)
            return;
        if (!IsEntity)
            Target = GetPos(_index);
        else if (_index < _level.Template.Entities.Count)
            Target = _level.Template.Entities[_index].GetBlock(_level.Placement);
        else
            Stage = PrintStage.Done;
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        tag.PutByte(StageTag, (byte)Stage);
        tag.PutInt(IndexTag, _index);
        return tag;
    }

    private Entity MakeEntity(Level world) => _level.Template.Entities[_index].Make(world, _level.Placement);

    private static bool IsDeferred(BlockState state)
    {
        Block block = state.GetBlock();
        return s_deferred.Contains(block) || BlockMovement.Of(state).IsBrittle(state);
    }
}
