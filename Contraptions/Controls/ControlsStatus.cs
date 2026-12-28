using Arc.Api.Networking;
using Arc.Api.Util;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Server.Players;
using ConsolesForever.Sounds;

namespace ArcCreate.Contraptions.Controls;

internal static class ControlsStatus
{
    private const float Volume = 0.35f;
    private const float OnPitch = 1.5f;
    private const float OffPitch = 0.8f;
    private const float SoundRange = 16.0f;

    internal static Identifier Channel { get; } = new(CreateMod.Id, "contraption_controls_status");

    internal static void Report(Player player, BlockPos pos, ItemInstance filter, bool isOn)
    {
        player.Level.PlaySound(null, pos, SoundEvents.ItemframeAddItem, SoundSource.Blocks, Volume,
            isOn ? OnPitch : OffPitch, SoundRange);
        if (player is ServerPlayer { Connection: not null } receiver)
            ServerPlayNetworking.Send(receiver, Channel,
                PacketByteBufs.Create().WriteItemStack(filter).WriteBoolean(isOn));
    }
}
