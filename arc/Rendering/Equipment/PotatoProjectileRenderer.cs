using System;
using System.Runtime.CompilerServices;
using Arc.Api.Client.Rendering;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Equipment.Cannons;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcCreate.Rendering.Equipment;

internal sealed class PotatoProjectileRenderer : EntityRenderer
{
    private const float Degrees = 180.0f / MathF.PI;
    private const float Drop = 1.0f / 8.0f;
    private const float FlightSpin = 20.0f;
    private const int RandomFactor = 31;
    private const int RollRange = 16;
    private const int PitchRange = 32;
    private const int YawRange = 360;

    private readonly ItemRenderer _items;

    private PotatoProjectileRenderer(EntityRenderDispatcher dispatcher, ItemRenderer items) : base(dispatcher)
    {
        _items = items;
    }

    internal static void Register()
    {
        EntityRendererRegistry.Instance.Register(CreateCannons.ProjectileEntity,
            (dispatcher, context) => new PotatoProjectileRenderer(dispatcher, context.GetItemRenderer()));
    }

    public override void Render(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
        var projectile = (PotatoProjectileEntity)entity;
        ItemInstance ammo = projectile.Ammo;
        if (ammo.IsEmpty())
            return;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y + entity.BbHeight / 2.0f - Drop, (float)z);
        GlStateManager.EnableRescaleNormal();
        Turn(projectile, new Vector3d(x, y + entity.BbHeight / 2.0f, z), entity.TickCount + partialTick);
        BindTexture(Textures.BlocksLocation);
        _items.RenderStatic(ammo, null, TransformType.Ground, 1.0f, false, null);
        GlStateManager.DisableRescaleNormal();
        GlStateManager.PopMatrix();
    }

    private static void Turn(PotatoProjectileEntity projectile, Vector3d seen, float age)
    {
        if (projectile.IsStuck)
        {
            GlStateManager.Rotatef(Yaw(projectile.StuckAt), 0.0f, 1.0f, 0.0f);
            return;
        }

        if (projectile.Kind.Flight is { } flight)
        {
            var motion = new Vector3d(projectile.Xd, projectile.Yd, projectile.Zd);
            GlStateManager.Rotatef(Yaw(motion), 0.0f, 1.0f, 0.0f);
            GlStateManager.Rotatef(270.0f + MathF.Atan2((float)motion.Y, -Flat(motion)) * Degrees, 1.0f, 0.0f, 0.0f);
            GlStateManager.Rotatef(age * FlightSpin * flight.Spin + Pick(projectile, YawRange), 0.0f, 1.0f, 0.0f);
            GlStateManager.Rotatef(-flight.SpriteAngle, 0.0f, 0.0f, 1.0f);
            return;
        }

        GlStateManager.Rotatef(Yaw(seen) + 180.0f, 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(MathF.Atan2((float)seen.Y, Flat(seen)) * Degrees, 1.0f, 0.0f, 0.0f);
        GlStateManager.Rotatef(age * 2.0f * Pick(projectile, RollRange), 0.0f, 0.0f, 1.0f);
        GlStateManager.Rotatef(age * Pick(projectile, PitchRange), 1.0f, 0.0f, 0.0f);
    }

    private static float Yaw(Vector3d towards) => MathF.Atan2((float)towards.X, (float)towards.Z) * Degrees;

    private static float Flat(Vector3d vector) => MathF.Sqrt((float)(vector.X * vector.X + vector.Z * vector.Z));

    private static int Pick(Entity entity, int range) => RuntimeHelpers.GetHashCode(entity) * RandomFactor % range;
}
