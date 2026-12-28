using System.Collections.Generic;
using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Rendering;
using ArcCreate.Equipment.Worldshaping;
using ArcCreate.Rendering.Outlines;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Rendering.Equipment;

internal sealed class ShaperOutline
{
    private const int Pads = 4;
    private const int RefreshTicks = 5;
    private const int Color = 0xBFBFBF;
    private const float Width = 1.0f / 32.0f;

    private static readonly StandaloneTexture s_face = new("special/checkerboard");
    private static readonly ShaperOutline[] s_all = { new(), new(), new(), new() };

    private readonly List<BlockPos> _next = new();
    private List<BlockPos> _shown = new();
    private ShaperSettings _settings;
    private ClusterOutline _outline;
    private BlockPos _target;
    private Direction _face;
    private bool _isShown;
    private int _refreshIn;

    internal static void Register()
    {
        ClientTickEvents.EndClientTick.Register(Tick);
        WorldRenderEvents.AfterEntities.Register(context =>
        {
            if (context.CameraEntity is LocalPlayer player)
                s_all[player.UserIndex].Draw(context);
        });
    }

    private static void Tick(Minecraft game)
    {
        for (int pad = 0; pad < Pads; pad++)
            s_all[pad].Follow(game.LocalPlayers[pad]);
    }

    private void Follow(Player player)
    {
        _isShown = false;
        if (player?.Level == null || WorldshaperItem.FindActive(player) is not { } shaper ||
            ShaperSettings.Of(shaper) is not { } settings || WorldshaperItem.FindTarget(player) is not { } hit)
            return;
        BlockPos target = hit.AsBlockPos.Offset(settings.Brush.GetOffset(settings.Size, hit.Direction,
            settings.Placement));
        bool isSame = settings.Equals(_settings) && _outline != null;
        if (settings.Brush.DependsOnWorld)
            isSame &= target == _target && hit.Direction == _face && --_refreshIn > 0;
        _isShown = true;
        _settings = settings;
        _target = target;
        _face = hit.Direction;
        if (!isSame)
            Measure(player);
    }

    private void Measure(Player player)
    {
        _refreshIn = RefreshTicks;
        _next.Clear();
        _settings.Brush.AddPositions(player.Level, _target, _face, _settings.Size, _settings.Tool, _next);
        for (int i = 0; i < _next.Count; i++)
            _next[i] -= _target;
        if (_outline != null && IsUnchanged())
            return;
        _shown = new List<BlockPos>(_next);
        _outline = new ClusterOutline(_shown, BlockPos.Zero);
    }

    private bool IsUnchanged()
    {
        if (_next.Count != _shown.Count)
            return false;
        for (int i = 0; i < _next.Count; i++)
            if (_next[i] != _shown[i])
                return false;
        return true;
    }

    private void Draw(WorldRenderContext context)
    {
        if (_isShown)
            _outline.DrawAt(context, _target, Color, Width, s_face);
    }
}
