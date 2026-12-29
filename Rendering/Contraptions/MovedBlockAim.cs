using Arc.Api.Client.Event.Player;
using Arc.Api.Client.Hints;
using Arc.Api.Client.Networking;
using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Contraptions.Interactions;
using ArcCreate.Contraptions.Mounted;
using ArcCreate.Trains.Carriages;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Entities.Vehicles;

namespace ArcCreate.Rendering.Contraptions;

internal static class MovedBlockAim
{
    private static ContraptionWorld s_world;

    internal static void Register(ContraptionWorld world)
    {
        s_world = world;
        ButtonPromptCallback.Event.Register(ShowPrompt);
        ClientPreUseCallback.Event.Register(player => !player.HandsBusy && Use(player));
    }

    private static bool Use(LocalPlayer player)
    {
        if (player.IsSpectator() || !Find(player, out ContraptionEntity entity, out MovedBlock block))
            return false;
        if (entity.FindInteraction(block, player) is not { } interaction ||
            !interaction.Use(entity, block, player, InteractionHand.MainHand))
            return true;
        ClientPlayNetworking.Send(player.PacketListener, InteractionPackets.Use,
            InteractionPackets.Write(entity, block.Pos, InteractionHand.MainHand));
        player.Swing(InteractionHand.MainHand);
        return true;
    }

    internal static bool IsAtLostTrain(LocalPlayer player)
    {
        return Find(player, out ContraptionEntity entity, out _) &&
               entity is CarriageEntity { Carriage.Train.IsDerailed: true };
    }

    private static void ShowPrompt(ButtonPrompts prompts)
    {
        if (prompts.GetPlayer() is not LocalPlayer player)
            return;
        if (!Find(player, out ContraptionEntity entity, out MovedBlock block))
        {
            if (player.Minecraft.HitResult is { Type: HitResultType.Entity, Entity: Minecart cart } &&
                CartPickup.Find(cart, player) is { } pickup)
                prompts.SetUse(pickup.GetPrompt(null, null, player));
            return;
        }

        if (entity.FindInteraction(block, player)?.GetPrompt(entity, block, player) is { } prompt)
            prompts.SetUse(prompt);
        else
            prompts.ClearUse();
    }

    private static bool Find(LocalPlayer player, out ContraptionEntity found, out MovedBlock block)
    {
        found = null;
        block = null;
        Vec3 eye = player.GetEyePosition(1.0f);
        var from = new Vector3d(eye.X, eye.Y, eye.Z);
        Vec3 view = player.GetViewVector(1.0f);
        double reach = player.GetBlockReach();
        if (player.Minecraft.HitResult is { Type: not HitResultType.Miss, Location: { } hit })
            reach = System.Math.Min(reach, (new Vector3d(hit.X, hit.Y, hit.Z) - from).Length);
        foreach (ContraptionEntity entity in s_world.GetLoaded(player.Level))
        {
            if (entity.Removed || entity.Contraption == null)
                continue;
            Vector3d to = from + new Vector3d(view.X, view.Y, view.Z) * reach;
            if (!entity.BoundingBox.Intersects(AABB.NewTemp(System.Math.Min(from.X, to.X),
                    System.Math.Min(from.Y, to.Y), System.Math.Min(from.Z, to.Z), System.Math.Max(from.X, to.X),
                    System.Math.Max(from.Y, to.Y), System.Math.Max(from.Z, to.Z))))
                continue;
            Vector3d start = entity.ToLocal(from, 1.0f);
            Vector3d end = entity.ToLocal(to, 1.0f);
            ContraptionLevel level = ContraptionLevel.Of(entity.Level);
            level.Show(entity.Contraption);
            HitResult aimed = level.Clip(Vec3.NewTemp(start.X, start.Y, start.Z), Vec3.NewTemp(end.X, end.Y, end.Z));
            if (aimed == null || !entity.Contraption.Blocks.TryGetValue(aimed.AsBlockPos, out MovedBlock moved))
                continue;
            found = entity;
            block = moved;
            reach = (new Vector3d(aimed.Location.X, aimed.Location.Y, aimed.Location.Z) - start).Length;
        }

        return found != null;
    }
}
