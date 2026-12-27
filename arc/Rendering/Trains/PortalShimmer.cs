using System;
using System.Collections.Generic;
using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Carriages;
using ArcCreate.Trains.Running;
using ConsolesForever.Client;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Rendering.Trains;

internal sealed class PortalShimmer
{
    private const double SlowShare = 4.0;
    private const double Speed = 0.325;
    private const double Spread = 0.25;
    private const double FullTurn = 360.0;

    private readonly List<BlockPos> _seam = new();
    private PortalCutoff _cutoff = PortalCutoff.None;

    internal void Tick(CarriagePresence presence, CarriageEntity body)
    {
        if (presence.GetPortalPlace() is not { } portal || body.Contraption is not CarriageContraption contraption)
            return;
        if (_cutoff != contraption.Cutoff)
            FindSeam(contraption);
        if (_seam.Count == 0)
            return;
        Random random = body.Level.Random;
        int chance = (int)(_seam.Count * Math.Clamp(SlowShare - body.Moved.Length * SlowShare, 0.0, SlowShare));
        bool isAlongX = Math.Abs((body.ToWorld(Vector3d.StepOf(contraption.Rear), 1.0f) -
                                  body.ToWorld(Vector3d.Zero, 1.0f)).X) > 0.5;
        Vector3d middle = Project(body, _seam[_seam.Count / 2], portal, isAlongX);
        foreach (BlockPos local in _seam)
        {
            if (chance > 1 && random.NextInt(chance) != 0)
                continue;
            Vector3d place = Project(body, local, portal, isAlongX);
            Vector3d away = ((place - middle).Normalize() * Speed)
                .Rotate(random.NextFloat() * FullTurn, isAlongX ? DirectionAxis.X : DirectionAxis.Z) +
                new Vector3d(Shake(random), Shake(random), Shake(random));
            Minecraft.GetInstance().ParticleEngine.Add(new PortalShardParticle(body.Level, place, away));
        }
    }

    private void FindSeam(CarriageContraption contraption)
    {
        _cutoff = contraption.Cutoff;
        _seam.Clear();
        foreach (BlockPos local in contraption.Blocks.Keys)
            if (contraption.GetView(local) == PortalView.Seam)
                _seam.Add(local);
    }

    private static Vector3d Project(CarriageEntity body, BlockPos local, Vector3d portal, bool isAlongX)
    {
        Vector3d place = body.ToWorld(Vector3d.CentreOf(local), 1.0f);
        return isAlongX ? new Vector3d(portal.X, place.Y, place.Z) : new Vector3d(place.X, place.Y, portal.Z);
    }

    private static double Shake(Random random) => (random.NextFloat() * 2.0 - 1.0) * Spread;
}
