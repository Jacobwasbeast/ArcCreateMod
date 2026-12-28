using System;
using Arc.Api.Client.Event.Lifecycle;
using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Fluids;
using ArcCreate.Settings.Client;
using ArcCreate.Trains.Carriages;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Contraptions;

internal sealed class RidingView
{
    private const float QuarterTurn = 90.0f;
    private const float FacingBack = 60.0f;
    private const float FacingAhead = 120.0f;
    private const float SteepestLook = 90.0f;
    private const float ZoomEase = 0.075f;

    private static readonly RidingView[] s_all = { new(), new(), new(), new() };

    private readonly EasedLevel _distance = new(ZoomEase);
    private ContraptionEntity _ridden;
    private float _turn;
    private float _pitch;

    internal static void Register() => ClientTickEvents.EndClientTick.Register(TickAll);

    internal static float GetDistance(LocalPlayer player, float partialTicks)
    {
        return player.UserIndex >= 0 ? s_all[player.UserIndex]._distance.Get(partialTicks) : 1.0f;
    }

    private static void TickAll(Minecraft game)
    {
        if (game.AppPaused)
            return;
        for (int pad = 0; pad < s_all.Length; pad++)
            s_all[pad].Tick(game.LocalPlayers[pad]);
    }

    private void Tick(LocalPlayer player)
    {
        var ridden = player?.GetVehicle() as ContraptionEntity;
        _distance.Aim(ridden is CarriageEntity ? ClientOptions.TrainCameraDistance : 1.0f);
        _distance.Tick();
        if (ridden == null)
        {
            _ridden = null;
            return;
        }

        float turn = ridden.GetTurnAround(DirectionAxis.Y, 1.0f);
        var carriage = ridden as CarriageEntity;
        float pitch = carriage?.GetPitch(1.0f) ?? 0.0f;
        if (ridden == _ridden && ClientOptions.TurnsWithSeat)
            Follow(player, carriage, Angles.Shortest(turn, _turn), Angles.Shortest(pitch, _pitch));
        _ridden = ridden;
        _turn = turn;
        _pitch = pitch;
    }

    private static void Follow(LocalPlayer player, CarriageEntity carriage, float turned, float tilted)
    {
        player.YRot += turned;
        if (carriage == null || tilted == 0.0f)
            return;
        float away = Math.Abs(Angles.Shortest(player.YRot, carriage.Yaw - QuarterTurn));
        if (away > FacingAhead)
            tilted = -tilted;
        else if (away > FacingBack)
            return;
        player.XRot = Math.Clamp(player.XRot + tilted, -SteepestLook, SteepestLook);
    }
}
