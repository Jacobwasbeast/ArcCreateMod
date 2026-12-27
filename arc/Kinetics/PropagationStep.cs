using System.Collections.Generic;

namespace ArcCreate.Kinetics;

internal sealed class PropagationStep
{
    private readonly List<KineticBlockEntity> _neighbours;
    private int _next;

    internal PropagationStep(KineticBlockEntity entity)
    {
        Entity = entity;
        _neighbours = RotationPropagator.FindConnected(entity);
    }

    internal KineticBlockEntity Entity { get; }

    internal KineticBlockEntity Next()
    {
        while (_next < _neighbours.Count)
        {
            KineticBlockEntity neighbour = _neighbours[_next++];
            if (!neighbour.IsRemoved())
                return neighbour;
        }

        return null;
    }
}
