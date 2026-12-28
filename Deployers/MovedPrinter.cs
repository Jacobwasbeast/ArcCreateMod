using ArcCreate.Belts;
using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Logistics.Crates;
using ArcCreate.Logistics.Filters;
using ArcCreate.Schematics.Blueprints;
using ArcCreate.Schematics.Files;
using ArcCreate.Schematics.Printing;
using ArcCreate.Schematics.Requirements;
using ArcCreate.Schematics.Templates;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Deployers;

internal sealed class MovedPrinter
{
    private readonly Blueprint _blueprint;
    private readonly MaterialStore _store = new();
    private SchematicLoad _load;
    private SchematicLevel _schematic;

    internal MovedPrinter(Blueprint blueprint)
    {
        _blueprint = blueprint;
    }

    internal BlockPos? Waiting { get; private set; }

    internal bool Print(ActorContext context, BlockPos pos, string owner)
    {
        Waiting = null;
        if (!_blueprint.Placement.GetBounds(_blueprint.Size).IsInside(pos))
            return true;
        if (_load == null)
            Start(context.Contraption);
        if (!_load.IsDone)
        {
            Waiting = pos;
            return false;
        }

        if (_load.Template == null)
            return true;
        _schematic ??= new SchematicLevel(context.Level, _load.Template, _blueprint.Placement);
        if (Place(context.Level, pos))
            LaidTracks.AwardOwner(context, owner, _schematic.GetBlockState(pos).GetBlock());
        return true;
    }

    private void Start(Contraption contraption)
    {
        _load = ServerSchematics.Find(_blueprint.Key);
        _store.Storages.Add(contraption.Storage.AllItems);
        foreach (MovedBlock block in contraption.Blocks.Values)
            _store.IsEndless |= IsOpenCrate(block);
    }

    private bool Place(Level level, BlockPos pos)
    {
        if (!level.GetBlockState(pos).GetMaterial().IsReplaceable())
            return false;
        BlockState state = BlockReset.Of(_schematic.GetBlockState(pos));
        if (BeltBlock.IsBelt(state))
            return false;
        ItemRequirement cost = BlockCosts.Of(_schematic, pos, state);
        if (cost.IsInvalid || cost.IsEmpty || _store.Take(cost) != null)
            return false;
        SchematicPlacer.Place(level, pos, state, _schematic.FindData(pos));
        return true;
    }

    private static bool IsOpenCrate(MovedBlock block)
    {
        if (block.State.GetBlock() is not CreativeCrateBlock || block.Data == null)
            return false;
        var filter = new ItemFilter(CreativeCrateBlockEntity.FilterTag);
        filter.Load(block.Data);
        return filter.Item.IsEmpty();
    }
}
