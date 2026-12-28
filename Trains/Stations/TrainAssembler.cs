using System.Collections.Generic;
using System.Globalization;
using ArcCreate.Contraptions;
using ArcCreate.Trains.Bogeys;
using ArcCreate.Trains.Carriages;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Travel;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Trains.Stations;

internal sealed class TrainAssembler
{
    private const string Messages = "create.train_assembly.";
    private const int LeastGap = 3;

    private readonly Level _level;
    private readonly AssemblyArea _area;
    private readonly TrackSpot _spot;
    private readonly List<CarriageContraption> _contraptions = new();
    private readonly List<Carriage> _carriages = new();
    private readonly List<int> _spacings = new();

    internal TrainAssembler(Level level, AssemblyArea area, TrackSpot spot)
    {
        _level = level;
        _area = area;
        _spot = spot;
    }

    internal int? Failing { get; private set; }

    internal Train Assemble(string owner)
    {
        CheckBogeys();
        for (int i = 0; i < _area.Bogeys.Count; i += _carriages[^1].HasTwoBogeys ? 2 : 1)
        {
            if (i > 0)
                _spacings.Add(_area.Bogeys[i] - _area.Bogeys[i - 1]);
            Failing = _carriages.Count + 1;
            AddCarriage(i);
            Failing = null;
        }
        if (!_contraptions.Exists(contraption => contraption.HasFrontControls))
            throw new AssemblyException(Messages + "no_controls");
        foreach (CarriageContraption contraption in _contraptions)
            StructureMover.Take(_level, contraption);
        Railway railway = Railway.Server;
        return new Train(railway, railway.TakeId(), owner, _carriages, _spacings.ToArray(),
            _contraptions.Exists(contraption => contraption.HasBackControls))
        {
            Graph = _spot.Graph
        };
    }

    private static string Count(int number) => number.ToString(CultureInfo.InvariantCulture);

    private void CheckBogeys()
    {
        IReadOnlyList<int> bogeys = _area.Bogeys;
        if (bogeys.Count == 0)
            throw new AssemblyException(Messages + "no_bogeys");
        if (bogeys[0] != 0)
            throw new AssemblyException(Messages + "frontmost_bogey_at_station");
        for (int i = 1; i < bogeys.Count; i++)
            if (bogeys[i] - bogeys[i - 1] < LeastGap)
                throw new AssemblyException(Messages + "bogeys_too_close", Count(i), Count(i + 1));
    }

    private void AddCarriage(int index)
    {
        CarriageContraption contraption =
            CarriageContraption.Assemble(_level, _area.GetBogey(_area.Bogeys[index]), _area.Rear) ??
            throw new AssemblyException(Messages + "nothing_attached", Count(index + 1));
        TrainBogey second = null;
        int spacing = 0;
        if (contraption.SecondBogey is { } other)
        {
            if (index + 1 == _area.Bogeys.Count || other != _area.GetBogey(_area.Bogeys[index + 1]))
                throw new AssemblyException(Messages + "not_connected_in_order");
            second = MakeBogey(index + 1);
            spacing = _area.Bogeys[index + 1] - _area.Bogeys[index];
        }
        _contraptions.Add(contraption);
        _carriages.Add(new Carriage(MakeBogey(index), second, spacing) { Contraption = contraption });
    }

    private TrainBogey MakeBogey(int index)
    {
        int offset = _area.Bogeys[index];
        BlockPos pos = _area.GetBogey(offset);
        bool isLarge = _level.GetBlockState(pos).GetBlock() is BogeyBlock { IsLarge: true };
        return new TrainBogey(isLarge, MakeWheel(offset), MakeWheel(offset + TrainBogey.WheelSpacing));
    }

    private TravellingPoint MakeWheel(double distance)
    {
        var wheel = new TravellingPoint(_spot.Edge, _spot.Position);
        wheel.Travel(-distance, StraightGuide.Instance);
        if (wheel.IsBlocked)
            throw new AssemblyException(Messages + "no_bogeys");
        return wheel;
    }
}
