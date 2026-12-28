using ArcCreate.Equipment.Cannons.Hits;
using ConsolesForever.Items;

namespace ArcCreate.Equipment.Cannons;

internal sealed class ProjectileType
{
    public int ReloadTicks { get; init; } = 10;
    public int Damage { get; init; } = 1;
    public int Split { get; init; } = 1;
    public float Knockback { get; init; } = 1.0f;
    public float Drag { get; init; } = 0.99f;
    public float Velocity { get; init; } = 1.0f;
    public float Gravity { get; init; } = 1.0f;
    public float SoundPitch { get; init; } = 1.0f;
    public bool IsSticky { get; init; }
    public Item Dropped { get; init; }
    public ProjectileFlight Flight { get; init; }
    public IEntityHit BeforeHit { get; init; }
    public IEntityHit OnHit { get; init; }
    public IBlockHit OnBlock { get; init; }
}
