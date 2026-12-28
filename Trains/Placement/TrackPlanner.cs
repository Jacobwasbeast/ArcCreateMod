using System;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Settings.Server;
using ArcCreate.Trains.Curves;
using ConsolesForever.Core;

namespace ArcCreate.Trains.Placement;

internal sealed class TrackPlanner
{
    private const double DegreesPerRadian = 180.0 / Math.PI;
    private const double SlopeTurn = 2.0;
    private const double ShortestShift = 3.0;
    private const double ShortestClimb = 6.0;
    private const double LowClimb = 4.0;
    private const double SharpestAngle = 60.0;
    private const double TurnLeeway = 0.1;
    private const double RightTurn = 7.0;
    private const double DiagonalTurn = 3.25;

    private static readonly Vector3d s_up = new(0.0, 1.0, 0.0);

    private readonly TrackRun _first;
    private readonly TrackRun _second;
    private readonly bool _isWidest;

    private bool _isStraight;
    private bool _isUnclear;

    private TrackPlanner(TrackRun first, TrackRun second, bool isWidest)
    {
        _first = first;
        _second = second;
        _isWidest = isWidest;
    }

    private double Climb => _second.End.Y - _first.End.Y;

    internal static TrackPlan Plan(TrackRun first, TrackRun second, bool isSecondTilted, bool hasGirder, bool isWidest)
    {
        var planner = new TrackPlanner(first, second, isWidest);
        string problem = planner.FindProblem(isSecondTilted) ?? planner.Fit();
        Curve curve = null;
        if (problem != null)
        {
            first.Extent = 0;
            second.Extent = 0;
        }

        if (!planner._isUnclear && (problem != null || !planner._isStraight))
            curve = new Curve(first.GetCurveEnd(), second.GetCurveEnd(), true, hasGirder);
        return new TrackPlan(first, second, curve, problem);
    }

    private string FindProblem(bool isSecondTilted)
    {
        _isUnclear = true;
        if (_first.Pos == _second.Pos)
            return "second_point";
        if (GetSpan() > TrainSettings.LongestTurn.Value)
            return "too_far";
        if (_first.Shape == null)
            return "original_missing";
        return isSecondTilted ? "turn_start" : null;
    }

    private string Fit()
    {
        if (_first.Axis.Dot(_second.End - _first.End) < 0.0)
            _first.Reverse();
        var crossing = Cross(DirectionAxis.Y);
        bool isParallel = crossing == null;
        if (isParallel
                ? _first.Along.Dot(_second.Along) > 0.0
                : crossing.Value.First < 0.0 || crossing.Value.Second < 0.0)
            _second.Reverse();
        _isUnclear = false;
        string problem = isParallel ? FitParallel() : null;
        if (problem == null && _first.Normal != _second.Normal)
            problem = FitSlope();
        if (problem == null && _isStraight && !CurveMath.IsZero(Climb))
            problem = FitClimb();
        if (problem == null && !isParallel)
            problem = FitTurn();
        return problem;
    }

    private string FitParallel()
    {
        if (CurveMath.Intersect(_first.End, _second.End, _first.Along, _second.Along.Cross(s_up),
                DirectionAxis.Y) is not { } shift)
            return null;
        double ahead = Math.Abs(shift.First);
        double aside = Math.Abs(shift.Second);
        _isStraight = CurveMath.IsZero(aside);
        if (_isStraight)
        {
            _first.Extent = Round((GetSpan() + 1.0) / _first.Axis.Length);
            return null;
        }

        if (shift.First < 0.0)
            return Refuse("perpendicular");
        if (!CurveMath.IsZero(Climb) || _first.Axis.Y != 0.0)
            return "ascending_s_curve";
        double needed = aside <= 1.0 ? ShortestShift : aside * 2.0;
        if (ahead < needed)
            return "too_sharp";
        Share((int)((ahead - needed) / _first.Axis.Length));
        return null;
    }

    private string FitSlope()
    {
        if (!_isStraight)
            return "slope_turn";
        if (CurveMath.IsZero(_first.Normal.Dot(_second.Normal)))
            return "opposing_slopes";
        if ((_first.Axis.Y < 0.0 || _second.Axis.Y > 0.0) && Climb > 0.0)
            return "leave_slope_ascending";
        if ((_first.Axis.Y > 0.0 || _second.Axis.Y < 0.0) && Climb < 0.0)
            return "leave_slope_descending";
        _isStraight = false;
        _first.Extent = 0;
        _second.Extent = 0;
        if (Cross(CurveMath.IsZero(_first.Axis.X) ? DirectionAxis.X : DirectionAxis.Z) is not { } crossing ||
            crossing.First < 0.0 || crossing.Second < 0.0)
            return Refuse("too_sharp");
        double first = crossing.First / _first.Axis.Length;
        double second = crossing.Second / _second.Axis.Length;
        double size = Math.Min(first, second);
        if (size < SlopeTurn)
            return "too_sharp";
        int spare = _isWidest ? 0 : (int)(size - SlopeTurn);
        _first.Extent = Math.Max(0, Round(first - second)) + spare;
        _second.Extent = Math.Max(0, Round(second - first)) + spare;
        return null;
    }

    private string FitClimb()
    {
        double climb = Math.Abs(Climb);
        int run = _first.Extent;
        if (_first.Axis.Y != 0.0 && CurveMath.IsZero(climb + 1.0 - GetSpan() / _first.Axis.Length))
            return null;
        if (_first.Axis.Y != 0.0 && _first.Axis.Y == -_second.Axis.Y)
            return "ascending_s_curve";
        _first.Extent = 0;
        double needed = Math.Max(climb < LowClimb ? climb * 4.0 : climb * 3.0, ShortestClimb) / _first.Axis.Length;
        if (run < needed)
            return "too_steep";
        Share((int)(run - needed));
        _isStraight = false;
        return null;
    }

    private string FitTurn()
    {
        double angle = Math.Abs(Math.Atan2(_second.Along.Z, _second.Along.X) -
                                Math.Atan2(_first.Along.Z, _first.Along.X)) * DegreesPerRadian;
        if (angle < SharpestAngle || angle > 360.0 - SharpestAngle)
            return Refuse("turn_90");
        if (Cross(DirectionAxis.Y) is not { } crossing || crossing.First < 0.0 || crossing.Second < 0.0)
            return Refuse("too_sharp");
        double size = Math.Min(crossing.First, crossing.Second) - TurnLeeway;
        bool isRight = (angle + 0.25) % 90.0 < 1.0;
        double climb = Math.Abs(Climb);
        double least = isRight ? RightTurn : DiagonalTurn;
        double needed = least + (isRight ? Math.Max(0.0, climb - 3.0) * 2.0 : Math.Max(0.0, climb - 1.5) * 1.5);
        if (size < least)
            return "too_sharp";
        if (size < needed)
            return "too_steep";
        double spare = _isWidest ? 0.0 : size - needed;
        double difference = crossing.First - crossing.Second;
        _first.Extent = (int)((float)((Math.Max(0.0, difference) + spare) / _first.Axis.Length));
        _second.Extent = (int)((float)((Math.Max(0.0, -difference) + spare) / _second.Axis.Length));
        return null;
    }

    private void Share(int spare)
    {
        _first.Extent = _isWidest ? 0 : spare / 2 + spare % 2;
        _second.Extent = _isWidest ? 0 : spare / 2;
    }

    private string Refuse(string problem)
    {
        _isUnclear = true;
        return problem;
    }

    private double GetSpan() => (Vector3d.CornerOf(_first.Pos) - Vector3d.CornerOf(_second.Pos)).Length;

    private (double First, double Second)? Cross(DirectionAxis plane)
    {
        return CurveMath.Intersect(_first.End, _second.End, _first.Along, _second.Along, plane);
    }

    private static int Round(double value) => (int)Math.Floor(value + 0.5);
}
