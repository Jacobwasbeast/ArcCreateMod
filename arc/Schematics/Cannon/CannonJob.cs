using ArcCreate.Schematics.Blueprints;
using ArcCreate.Schematics.Printing;
using ArcCreate.Schematics.Requirements;
using ArcCreate.Schematics.Templates;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Schematics.Cannon;

internal sealed class CannonJob
{
    private const int CellsPerTick = 4096;
    private const int TriesPerTick = 64;
    private const string PendingTag = "Pending";

    private readonly Level _level;
    private readonly IPrintRule _rule;
    private SchematicLevel _schematic;
    private SchematicPrinter _printer;
    private MaterialCount _count;
    private WaterWake _wake;
    private bool _isPending;

    internal CannonJob(Level level, Blueprint blueprint, IPrintRule rule)
    {
        _level = level;
        _rule = rule;
        Blueprint = blueprint;
    }

    internal Blueprint Blueprint { get; }
    internal bool IsStarted => _printer != null;
    internal bool IsCounting => _count != null;
    internal MaterialList Materials { get; private set; }
    internal int PartsLeft { get; private set; }
    internal PrintedPart Part { get; private set; }
    internal ItemInstance Icon { get; private set; } = ItemInstance.Empty;

    internal void Start(SchematicTemplate template, CompoundTag progress)
    {
        _schematic = new SchematicLevel(_level, template, Blueprint.Placement);
        _printer = new SchematicPrinter(_schematic);
        if (progress == null)
            return;
        _printer.Load(progress);
        _isPending = progress.GetBoolean(PendingTag);
    }

    internal void Count() => _count = new MaterialCount(_level, new SchematicPrinter(_schematic), _rule);

    internal bool AdvanceCount(CannonSupply supply)
    {
        if (_count == null || !_count.Advance())
            return false;
        supply.CountInto(_count.List);
        Materials = _count.List;
        PartsLeft = _count.Parts;
        _count = null;
        return true;
    }

    internal CannonStep Advance(CannonSupply supply, bool skipsMissing, bool clears)
    {
        int cells = CellsPerTick;
        CannonStep step = CannonStep.Searching;
        for (int tries = 0; tries < TriesPerTick;)
        {
            if (!_isPending && !_printer.Advance(ref cells))
                return _printer.Stage != PrintStage.Done ? step :
                    clears && !WakeWater() ? CannonStep.Searching : CannonStep.Finished;
            _isPending = true;
            if (!_level.HasChunkAt(_printer.Target))
                return CannonStep.NotLoaded;
            _isPending = false;
            if (!_printer.ShouldPlace(_level, _rule))
                continue;
            tries++;
            ItemRequirement cost = _printer.GetCost(_level);
            if (cost.IsInvalid || _printer.MakePart(_level) is not { } part)
                continue;
            StackRequirement missing = supply.Take(cost);
            Icon = missing?.Stack ?? (cost.IsEmpty ? ItemInstance.Empty : cost.Stacks[0].Stack);
            if (missing == null)
            {
                Part = part;
                return CannonStep.Shot;
            }

            step = CannonStep.Skipping;
            if (skipsMissing)
                continue;
            _isPending = true;
            return CannonStep.Missing;
        }

        return step;
    }

    internal CompoundTag Save()
    {
        CompoundTag tag = _printer.Save();
        tag.PutBoolean(PendingTag, _isPending);
        return tag;
    }

    private bool WakeWater()
    {
        _wake ??= new WaterWake(_level, _schematic.Bounds);
        return _wake.Advance();
    }
}
