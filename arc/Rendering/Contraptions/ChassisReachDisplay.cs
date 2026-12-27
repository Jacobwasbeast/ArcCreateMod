using System.Collections.Generic;
using Arc.Api.Client.Rendering;
using ArcCreate.Contraptions.Chassis;
using ArcCreate.Rendering.Outlines;
using ArcCreate.Settings;
using ArcCreate.Wrenches;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering.Contraptions;

internal sealed class ChassisReachDisplay
{
    private const int Pads = 4;
    private const int ShownTicks = 200;
    private const int FadingTicks = 20;
    private const int RefreshTicks = 10;
    private const int Color = 0xFFFFFF;
    private const float Width = 1.0f / 16.0f;

    private static readonly StandaloneTexture s_face = new("special/highlighted_checkerboard");
    private static readonly ChassisReachDisplay[] s_all = MakeAll();

    private Level _level;
    private BlockPos _pos;
    private ClusterOutline _outline;
    private bool _showsGroup;
    private int _shownUntil;
    private int _refreshAt;

    internal static void Register()
    {
        WorldRenderEvents.AfterEntities.Register(context =>
        {
            if (context.CameraEntity is LocalPlayer player)
                s_all[player.UserIndex].Draw(context, player, Minecraft.GetInstance().HitResult);
        });
    }

    private static ChassisReachDisplay[] MakeAll()
    {
        var all = new ChassisReachDisplay[Pads];
        for (int i = 0; i < all.Length; i++)
            all[i] = new ChassisReachDisplay();
        return all;
    }

    private void Draw(WorldRenderContext context, Player player, HitResult hit)
    {
        Follow(player, hit);
        if (_level != player.Level || player.TickCount >= _shownUntil)
        {
            _outline = null;
            return;
        }

        if (player.TickCount >= _refreshAt)
        {
            _refreshAt = player.TickCount + RefreshTicks;
            _outline = Measure();
        }

        _outline?.Draw(context, Color, Width, s_face);
    }

    private void Follow(Player player, HitResult hit)
    {
        if (player.GetMainHandItem().GetItem() is not WrenchItem)
        {
            _shownUntil = System.Math.Min(_shownUntil, player.TickCount + FadingTicks);
            return;
        }

        if (hit is not { Type: HitResultType.Block } ||
            player.Level.GetBlockEntity(hit.AsBlockPos) is not ChassisBlockEntity)
            return;
        if (_level != player.Level || _pos != hit.AsBlockPos || _showsGroup != player.IsSneaking() ||
            _outline == null)
            _refreshAt = player.TickCount;
        _level = player.Level;
        _pos = hit.AsBlockPos;
        _showsGroup = player.IsSneaking();
        _shownUntil = player.TickCount + ShownTicks;
    }

    private ClusterOutline Measure()
    {
        if (!_level.HasChunkAt(_pos) || _level.GetBlockEntity(_pos) is not ChassisBlockEntity aimed)
            return null;
        var shown = new List<INumbered>();
        if (_showsGroup)
            ((INumberedGroup)aimed).CollectGroup(shown);
        else
            shown.Add(aimed);
        var held = new List<BlockPos>();
        foreach (INumbered member in shown)
            if (member is ChassisBlockEntity chassis)
                chassis.AddHeld(_level.GetBlockState(chassis.GetBlockPos()), null, held);
        return new ClusterOutline(new HashSet<BlockPos>(held), _pos);
    }
}
