using System;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Materials;

public sealed class ExperienceNuggetItem : Item
{
    private const int ValuePerNugget = 3;
    private const int MaxOrbs = 5;
    private const double Reach = 0.5;
    private const double SideReach = 0.75;
    private const double Push = 0.2;
    private const double Spread = 0.1;

    public override bool IsFoil(ItemInstance itemInstance) => true;

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (level.IsClientSide)
            return new InteractionResultHolder(InteractionResult.Success, held);
        int used = player.IsSneaking() ? 1 : held.GetCount();
        int total = ValuePerNugget * used;
        int orbs = used == 1 ? 1 : MaxOrbs;
        int each = 1 + total / orbs;
        for (int left = total; left > 0; left -= each)
            Throw(level, player, Math.Min(each, left));
        held.Shrink(used);
        return new InteractionResultHolder(InteractionResult.Success, held);
    }

    private static void Throw(Level level, Player player, int value)
    {
        Vec3 look = player.GetViewVector(1.0f);
        float turn = player.YRot * MathF.PI / 180.0f;
        double x = level.Random.NextFloat() * 2.0 - 1.0;
        double y = level.Random.NextFloat() * 2.0 - 1.0;
        double z = level.Random.NextFloat() * 2.0 - 1.0;
        double length = Math.Max(Math.Sqrt(x * x + y * y + z * z), Spread);
        double sideX = -MathF.Cos(turn) * SideReach;
        double sideZ = -MathF.Sin(turn) * SideReach;
        level.AddEntity(new ExperienceOrb(level, player.X + look.X * Reach + sideX,
            player.Y + player.GetEyeHeight() + look.Y * Reach, player.Z + look.Z * Reach + sideZ, value)
        {
            Xd = look.X * Push + x / length * Spread,
            Yd = look.Y * Push + Push + y / length * Spread,
            Zd = look.Z * Push + z / length * Spread
        });
    }
}
