using System;
using Arc.Api.BlockEntities;
using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Settings;

internal static class BlockNumbers
{
    private const double Reach = 20.0;
    private const float ClickVolume = 0.25f;
    private const float ClickPitch = 2.0f;
    private const float ChimeVolume = 0.03f;
    private const float ChimePitch = 1.125f;
    private const float SoundRange = 16.0f;

    internal static Identifier Channel { get; } = new(CreateMod.Id, "number");

    internal static event Action<Player, BlockPos> Opening;

    internal static void Register()
    {
        ServerPlayNetworking.RegisterGlobalReceiver(Channel, (server, player, handler, buffer, sender) =>
            Change(player, buffer.ReadBlockPos(), buffer.ReadVarInt()));
    }

    internal static PacketByteBuf Write(BlockPos pos, int value)
    {
        return PacketByteBufs.Create().WriteBlockPos(pos).WriteVarInt(value);
    }

    internal static InteractionResult Use(Player player, Level level, InteractionHand hand, HitResult hit)
    {
        if (player.IsSneaking() || !MayChange(player) || Find(player, level, hit) == null)
            return InteractionResult.Pass;
        if (level.IsClientSide)
            Opening?.Invoke(player, hit.AsBlockPos);
        return InteractionResult.Success;
    }

    internal static INumbered Find(Player player, LevelSource level, HitResult hit)
    {
        if (hit is not { Type: HitResultType.Block } ||
            level.GetBlockEntity(hit.AsBlockPos) is not INumbered numbered ||
            numbered.NeedsWrench && player.GetMainHandItem().GetItem() is not WrenchItem ||
            numbered.FindNumberSlot(hit.Direction) is not { } slot)
            return null;
        BlockPos pos = hit.AsBlockPos;
        return slot.Contains((float)(hit.Location.X - pos.X), (float)(hit.Location.Y - pos.Y),
            (float)(hit.Location.Z - pos.Z))
            ? numbered
            : null;
    }

    private static void Change(Player player, BlockPos pos, int value)
    {
        Level level = player.Level;
        if (!MayChange(player) || pos.DistSqr(player.X, player.Y, player.Z) > Reach * Reach ||
            !level.HasChunkAt(pos) || level.GetBlockEntity(pos) is not INumbered numbered ||
            !numbered.Number.Set(value))
            return;
        numbered.OnNumberChanged();
        numbered.Sync();
        level.BlockEntityChanged(pos, (BlockEntity)numbered);
        level.PlaySound(null, pos, SoundEvents.ItemframeAddItem, SoundSource.Blocks, ClickVolume, ClickPitch,
            SoundRange);
        level.PlaySound(null, pos, SoundEvents.NoteIronXylophone, SoundSource.Blocks, ChimeVolume, ChimePitch,
            SoundRange);
    }

    private static bool MayChange(Player player) => player.Abilities.MayBuild && !player.IsSpectator();
}
