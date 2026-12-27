using System;
using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Inputs;
using ArcCreate.Settings.Server;
using ArcCreate.Trains.Carriages;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Stations;
using ArcCreate.Trains.Travel;
using ConsolesForever.Core;
using ConsolesForever.Server.Players;

namespace ArcCreate.Trains.Driving;

internal sealed class TrainDriver
{
    private const int Timeout = 30;
    private const double Reach = 8.0;
    private const double ShownDelay = 10.0;
    private const double BackingShare = 0.25;
    private const double Reversing = 1.5;

    private readonly BlockPos _controls;
    private int _buttons;
    private int _remaining = Timeout;
    private int _untilStatus;
    private double _tripLength;
    private DrivePrompt _prompt;
    private string _station = string.Empty;
    private float _progress;
    private DrivePrompt _shownPrompt;

    internal TrainDriver(ServerPlayer player, CarriageEntity body, BlockPos controls)
    {
        Player = player;
        Body = body;
        _controls = controls;
    }

    internal ServerPlayer Player { get; }
    internal CarriageEntity Body { get; }
    internal bool IsBacking { get; private set; }

    internal void Hold(int buttons)
    {
        _buttons = buttons;
        _remaining = Timeout;
    }

    internal bool Drive()
    {
        IsBacking = false;
        if (_remaining-- <= 0 || !CanDrive() || IsDown(MoveButtons.Sneak))
            return false;
        Prompt(DrivePrompt.None, null);
        Steer(Body.Carriage.Train);
        SendStatus(Body.Carriage.Train);
        return true;
    }

    private bool CanDrive()
    {
        if (Body.Removed || !Player.IsAlive() || Player.IsSpectator() || Player.Level != Body.Level ||
            Body.Carriage is not { Train.IsDerailed: false })
            return false;
        Vector3d centre = Body.ToWorld(Vector3d.CentreOf(_controls), 1.0f);
        double reach = Reach + Math.Abs(Body.Carriage.Train.Engine.Speed) * ShownDelay;
        return Player.DistanceToSqr(centre.X, centre.Y, centre.Z) <= reach * reach;
    }

    private void Steer(Train train)
    {
        bool isInverted = IsInverted();
        int speed = GetAxis(MoveButtons.Forward, MoveButtons.Back) * (isInverted ? -1 : 1);
        int turn = GetAxis(MoveButtons.Left, MoveButtons.Right) * (isInverted ? -1 : 1);
        if (speed != 0)
            train.Engine.Burn(train.Carriages);
        if (train.Station is { } station && IsDown(MoveButtons.Jump))
        {
            Prompt(DrivePrompt.Arrived, station);
            return;
        }

        if (speed != 0 && train.Engine.SpeedBeforeStall is { } before && Math.Sign(before) != speed)
            train.Unstall();
        if (train.Station != null)
        {
            if (speed != 0)
                Prompt(DrivePrompt.Departing, train.Station);
        }
        else if (Approach(train, speed, isInverted))
        {
            return;
        }

        train.Steering = turn < 0 ? SteerDirection.Right : turn > 0 ? SteerDirection.Left : SteerDirection.None;
        SetSpeed(train, speed, isInverted ^ speed < 0);
    }

    private bool Approach(Train train, int speed, bool isInverted)
    {
        Navigation navigation = train.Navigation;
        bool isHeld = IsDown(MoveButtons.Jump);
        if (navigation.Destination != null)
        {
            if (isHeld)
            {
                Prompt(DrivePrompt.Approaching, navigation.Destination);
                _progress = MeasureProgress(navigation.Distance);
                train.IsDriven = true;
                return true;
            }

            navigation.Cancel();
        }

        double heading = speed != 0 ? speed : train.Engine.Speed;
        bool isForward = !train.IsDoubleEnded || (heading == 0.0 ? !isInverted : heading > 0.0);
        if (navigation.FindNearest(isForward) is not { } ahead)
            return false;
        Prompt(DrivePrompt.StationAhead, ahead);
        if (!isHeld)
            return false;
        train.IsDriven = true;
        navigation.Start(navigation.FindRoute(new[] { ahead }, null));
        _tripLength = navigation.Distance;
        return true;
    }

    private float MeasureProgress(double left)
    {
        double covered = _tripLength <= 0.0 ? 1.0 : Math.Clamp(1.0 - left / _tripLength, 0.0, 1.0);
        return (float)(covered * covered);
    }

    private void SetSpeed(Train train, int speed, bool isBacking)
    {
        TrainEngine engine = train.Engine;
        double driven = engine.TopSpeed * TrainSettings.DrivenShare.Value;
        double top = IsTurning() ? engine.TopTurnSpeed : driven;
        if (isBacking)
            top *= BackingShare;
        engine.TargetSpeed = Math.Min(top, driven * engine.Throttle) * speed;
        train.IsDriven = true;
        bool isReversing = Math.Abs(speed - Math.Sign(engine.Speed)) > Reversing;
        IsBacking = isBacking && !isReversing;
        train.Approach(isReversing ? 2.0 : 1.0);
    }

    private bool IsTurning()
    {
        return Body.Carriage.LeadingPoint.Edge?.Curve != null || Body.Carriage.TrailingPoint.Edge?.Curve != null;
    }

    private bool IsInverted()
    {
        return Body.Contraption is CarriageContraption contraption &&
               contraption.Blocks.TryGetValue(_controls, out MovedBlock block) &&
               block.State.GetBlock() is TrainControlsBlock &&
               TrainControlsBlock.GetFacing(block.State) != contraption.Rear;
    }

    private void SendStatus(Train train)
    {
        if (_untilStatus-- > 0 && _prompt == _shownPrompt)
            return;
        _untilStatus = DrivePackets.Interval;
        _shownPrompt = _prompt;
        double speed = train.Engine.SpeedBeforeStall ?? train.Engine.Speed;
        double top = train.Engine.TopSpeed * TrainSettings.DrivenShare.Value;
        DrivePackets.SendStatus(Player, new DriveStatus((float)(Math.Abs(speed) / top),
            (float)train.Engine.Throttle, _prompt, _station, _progress));
    }

    private void Prompt(DrivePrompt prompt, StationPoint station)
    {
        _prompt = prompt;
        _station = station?.Name ?? string.Empty;
        _progress = 0.0f;
    }

    private int GetAxis(int positive, int negative) => (IsDown(positive) ? 1 : 0) - (IsDown(negative) ? 1 : 0);

    private bool IsDown(int button) => MoveButtons.IsDown(_buttons, button);
}
