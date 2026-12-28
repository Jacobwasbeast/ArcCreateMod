using System.Collections.Generic;
using ArcCreate.Contraptions.Glue;
using ArcCreate.Rendering.Outlines;
using ConsolesForever.Client;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Util.Text;

namespace ArcCreate.Rendering.Contraptions;

internal sealed class GlueSelection
{
    private const string Prefix = "create.super_glue.";
    private const double ScanAcross = 32.0;
    private const double ScanUp = 16.0;
    private const double ExtraReach = 1.0;
    private const int AppliedTicks = 40;
    private const int RefreshTicks = 10;

    private readonly int _pad;
    private readonly List<SuperGlueEntity> _nearby = new();
    private Level _level;
    private BlockPos? _hovered;
    private HashSet<BlockPos> _group;
    private string _problem;
    private int _scannedAt = -1;
    private int _groupedAt;
    private int _appliedUntil;

    internal GlueSelection(int pad)
    {
        _pad = pad;
    }

    internal BlockPos? First { get; private set; }
    internal SuperGlueEntity Aimed { get; private set; }
    internal BlockPos AimedAt { get; private set; }
    internal ClusterOutline Area { get; private set; }
    internal ClusterOutline Group { get; private set; }
    internal bool IsApplied { get; private set; }
    internal IReadOnlyList<SuperGlueEntity> Nearby => _nearby;
    internal bool CanConfirm => First != null && _hovered != null && _problem == null;

    internal bool Follow(Player player, HitResult hit)
    {
        if (_level != player.Level)
            Clear();
        _level = player.Level;
        IsApplied = player.TickCount < _appliedUntil;
        if (!SuperGlueItem.IsHeldBy(player))
        {
            if (First != null)
                Discard();
            Aimed = null;
            return false;
        }

        FindAimed(player);
        BlockPos? hovered = hit is { Type: HitResultType.Block } ? hit.AsBlockPos : null;
        if (First is { } first)
            Spread(player, first, hovered);
        _hovered = hovered;
        return true;
    }

    internal void Start(BlockPos pos)
    {
        First = pos;
        _hovered = null;
        _group = null;
        _problem = null;
        _appliedUntil = 0;
        Tell("first_pos");
    }

    internal BlockPos? Confirm(Player player)
    {
        if (!CanConfirm)
            return null;
        BlockPos? end = _hovered;
        Clear();
        Group = new ClusterOutline(_group, end.Value);
        _appliedUntil = player.TickCount + AppliedTicks;
        Tell("success");
        return end;
    }

    internal void Discard()
    {
        Clear();
        Tell("abort");
    }

    internal void ForgetAimed()
    {
        _nearby.Remove(Aimed);
        Aimed = null;
        _appliedUntil = 0;
    }

    private void Clear()
    {
        First = null;
        _hovered = null;
        _problem = null;
        Area = null;
        Group = null;
        _appliedUntil = 0;
    }

    private void Spread(Player player, BlockPos first, BlockPos? hovered)
    {
        if (hovered is not { } end)
        {
            Area = null;
            Group = null;
            return;
        }

        if (hovered == _hovered && player.TickCount < _groupedAt + RefreshTicks)
            return;
        _groupedAt = player.TickCount;
        if (GluePackets.IsTooFar(first, end))
        {
            Report("too_far");
            Area = null;
            Group = null;
            return;
        }

        _group = GlueGroup.Find(player.Level, first, end, true);
        Area = ClusterOutline.Around(first, end);
        Group = _group == null ? null : new ClusterOutline(_group, first);
        if (_group == null || !_group.Contains(end))
            Report("cannot_reach");
        else
            Report(SuperGlueItem.HasEnough(player, 1) ? null : "not_enough");
    }

    private void FindAimed(Player player)
    {
        if (_scannedAt == player.TickCount)
            return;
        _scannedAt = player.TickCount;
        _nearby.Clear();
        foreach (Entity entity in player.Level.GetEntitiesOfClass(typeof(SuperGlueEntity),
                     player.BoundingBox.Grow(ScanAcross, ScanUp, ScanAcross)))
            if (!entity.Removed)
                _nearby.Add((SuperGlueEntity)entity);
        Aimed = null;
        double reach = Minecraft.GetInstance().GameMode.GetPickRange() + ExtraReach;
        Vec3 view = player.GetViewVector(1.0f);
        double eyeY = player.Y + player.GetEyeHeight();
        var eye = new Vec3(player.X, eyeY, player.Z);
        var end = new Vec3(player.X + view.X * reach, eyeY + view.Y * reach, player.Z + view.Z * reach);
        double nearest = double.MaxValue;
        foreach (SuperGlueEntity glue in _nearby)
        {
            if (glue.BoundingBox.Contains(eye) || glue.BoundingBox.Clip(eye, end) is not { } hit)
                continue;
            double distance = hit.Location.DistanceToSqr(eye);
            if (distance > nearest)
                continue;
            nearest = distance;
            Aimed = glue;
            AimedAt = new BlockPos(hit.Location.X, hit.Location.Y, hit.Location.Z);
        }
    }

    private void Report(string problem)
    {
        if (problem != null && problem != _problem)
            Tell(problem);
        _problem = problem;
    }

    private void Tell(string key)
    {
        Minecraft.GetInstance().Gui.AddMessage(L10N.GetString(Prefix + key), _pad, false, false, false, true);
    }
}
