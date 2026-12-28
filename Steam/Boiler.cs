using System;
using System.Collections.Generic;
using Arc.Api.Transfer;
using ArcCreate.Advancements;
using ArcCreate.Fluids.Tanks;
using ArcCreate.Steam.Whistles;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Steam;

internal sealed class Boiler
{
    internal const float PassiveEfficiency = 1.0f / 8.0f;
    internal const int WaterPerLevel = 10;
    internal const int HighestLevel = 18;

    private const string SupplyTag = "Supply";
    private const string ActiveHeatTag = "ActiveHeat";
    private const string PassiveHeatTag = "PassiveHeat";
    private const string EnginesTag = "Engines";
    private const string WhistlesTag = "Whistles";
    private const string UpdateTag = "Update";
    private const int SampleRate = 5;
    private const int Samples = 10;
    private const int BlocksPerLevel = 4;
    private const int OrganPitches = 12;
    private const float EndlessWater = WaterPerLevel * 20.0f;

    private readonly TankBlockEntity _tank;
    private readonly BoilerSupply _supply = new();
    private readonly float[] _samples = new float[Samples];
    private int _untilSample;
    private int _sample;
    private float _water;
    private bool _isPassive;
    private int _activeHeat;
    private int _whistles;
    private bool _heatChanged;

    internal Boiler(TankBlockEntity tank)
    {
        _tank = tank;
        Gauges = new BoilerGauges(tank);
        Sounds = new BoilerSounds(this);
    }

    internal BoilerGauges Gauges { get; }
    internal BoilerSounds Sounds { get; }
    internal IStorage<FluidVariant> Supply => _supply;
    internal int Engines { get; private set; }
    internal bool IsActive => Engines > 0 || _whistles > 0;
    internal bool IsHeated => _isPassive || _activeHeat > 0;

    internal float Efficiency
    {
        get
        {
            if (Engines == 0)
                return 0.0f;
            if (RunsPassively)
                return PassiveEfficiency / Engines;
            return Math.Min(1.0f, (float)PowerLevel / Engines);
        }
    }

    internal float WaterSupply => _water;
    internal int SizeLevel => Math.Min(HighestLevel, _tank.Size / BlocksPerLevel);
    internal int WaterLevel => Math.Min(HighestLevel, (int)MathF.Ceiling(_water) / WaterPerLevel);
    internal int HeatLevel => _isPassive ? 1 : _activeHeat;
    internal int PowerLevel => Math.Min(_activeHeat, Math.Min(WaterLevel, SizeLevel));
    internal bool RunsPassively => _isPassive && SizeLevel > 0 && WaterLevel > 0;

    internal bool TickServer()
    {
        if (!IsActive)
            return false;
        bool isChanged = _heatChanged && MeasureHeat();
        if (--_untilSample > 0)
            return isChanged;
        _untilSample = SampleRate;
        float before = _water;
        _samples[_sample] = _supply.Take() / SampleRate;
        _water = Math.Max(_water, _samples[_sample]);
        _sample = (_sample + 1) % Samples;
        if (_sample == 0)
        {
            _water = 0.0f;
            foreach (float sample in _samples)
                _water = Math.Max(_water, sample);
        }

        if (_tank.IsCreative)
            _water = EndlessWater;
        if (PowerLevel == HighestLevel)
            CopperAdvancements.StrongestBoiler.AwardTo(_tank);
        return isChanged || _water != before;
    }

    internal void TickClient()
    {
        if (!IsActive)
            return;
        Sounds.Tick(_tank.Level);
        Gauges.Tick();
    }

    internal void MarkHeatChanged() => _heatChanged = true;

    internal bool CountParts()
    {
        int enginesBefore = Engines;
        int whistlesBefore = _whistles;
        Engines = 0;
        _whistles = 0;
        for (int y = 0; y < _tank.Height; y++)
            for (int x = 0; x < _tank.Width; x++)
                for (int z = 0; z < _tank.Width; z++)
                    CountPartsAround(_tank.Pos.Offset(x, y, z));
        _heatChanged = true;
        return enginesBefore != Engines || whistlesBefore != _whistles;
    }

    internal void CheckOrgan()
    {
        var pitches = new HashSet<float>();
        for (int y = 0; y < _tank.Height; y++)
            for (int x = 0; x < _tank.Width; x++)
                for (int z = 0; z < _tank.Width; z++)
                    foreach (Direction side in Direction.Values)
                        if (_tank.Level.GetBlockEntity(_tank.Pos.Offset(x, y, z).Relative(side)) is
                            WhistleBlockEntity whistle)
                            pitches.Add(whistle.Pitch);
        if (pitches.Count >= OrganPitches)
            CopperAdvancements.PipeOrgan.AwardTo(_tank);
    }

    private void CountPartsAround(BlockPos pos)
    {
        foreach (Direction side in Direction.Values)
        {
            BlockState state = _tank.Level.GetBlockState(pos.Relative(side));
            if (state.GetBlock() is not IBoilerPart part || part.GetTankSide(state) != side.GetOpposite())
                continue;
            if (part.IsEngine)
                Engines++;
            else
                _whistles++;
        }
    }

    private bool MeasureHeat()
    {
        _heatChanged = false;
        bool wasPassive = _isPassive;
        int activeBefore = _activeHeat;
        bool hasPassive = false;
        _activeHeat = 0;
        for (int x = 0; x < _tank.Width; x++)
            for (int z = 0; z < _tank.Width; z++)
            {
                int heat = BoilerHeat.Of(_tank.Level.GetBlockState(_tank.Pos.Offset(x, -1, z)));
                hasPassive |= heat == BoilerHeat.Passive;
                _activeHeat += Math.Max(0, heat);
            }

        _isPassive = hasPassive && _activeHeat == 0;
        return wasPassive != _isPassive || activeBefore != _activeHeat;
    }

    internal void Clear()
    {
        _water = 0.0f;
        _activeHeat = 0;
        _isPassive = false;
        Engines = 0;
        _whistles = 0;
        Array.Clear(_samples);
    }

    internal void Load(CompoundTag tag)
    {
        _water = tag.GetFloat(SupplyTag);
        _activeHeat = tag.GetInt(ActiveHeatTag);
        _isPassive = tag.GetBoolean(PassiveHeatTag);
        Engines = tag.GetInt(EnginesTag);
        _whistles = tag.GetInt(WhistlesTag);
        _heatChanged = tag.GetBoolean(UpdateTag);
        Array.Fill(_samples, (int)_water);
        Gauges.Aim(RunsPassively ? PassiveEfficiency : SizeLevel == 0 ? 0.0f : (float)PowerLevel / SizeLevel);
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        tag.PutFloat(SupplyTag, _water);
        tag.PutInt(ActiveHeatTag, _activeHeat);
        tag.PutBoolean(PassiveHeatTag, _isPassive);
        tag.PutInt(EnginesTag, Engines);
        tag.PutInt(WhistlesTag, _whistles);
        tag.PutBoolean(UpdateTag, _heatChanged);
        return tag;
    }
}
