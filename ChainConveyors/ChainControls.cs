using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Event.Player;
using Arc.Api.Client.Hints;
using Arc.Api.Client.Networking;
using Arc.Api.Event;
using Arc.Api.Event.Player;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.ChainConveyors;

internal static class ChainControls
{
    private const int ParticlesPerBlock = 8;

    internal static void Register()
    {
        ConveyorIndex.Register();
        ClientTickEvents.EndClientTick.Register(ChainHands.Tick);
        ClientPreUseCallback.Event.Register(player =>
            !player.HandsBusy && player is MultiplayerLocalPlayer { UserIndex: >= 0 } user &&
            ChainHands.Of(user).TakeBox(user));
        ButtonPromptCallback.Event.Register(ShowPrompt);
        ClientPlayNetworking.RegisterGlobalReceiver(ChainPackets.Break, (client, handler, buffer, sender) =>
            ShowBreak(handler.Level, buffer.ReadBlockPos(), buffer.ReadBlockPos()));
        var phase = new Identifier(CreateMod.Id, "chains");
        UseBlockCallback.Event.AddPhaseOrdering(phase, Event.DefaultPhase);
        UseBlockCallback.Event.Register(phase, (player, level, hand, hit) =>
            Use(player, hand, hit.AsBlockPos) ? InteractionResult.Fail : InteractionResult.Pass);
        UseItemCallback.Event.AddPhaseOrdering(phase, Event.DefaultPhase);
        UseItemCallback.Event.Register(phase, (player, level, hand) => Use(player, hand, null)
            ? new InteractionResultHolder(InteractionResult.Fail, player.GetItemInHand(hand))
            : null);
    }

    private static bool Use(Player player, InteractionHand hand, BlockPos? clicked)
    {
        return player is MultiplayerLocalPlayer local && !player.IsSpectator() &&
               ChainHands.Of(local).Use(local, hand, clicked);
    }

    private static void ShowPrompt(ButtonPrompts prompts)
    {
        if (prompts.GetPlayer() is MultiplayerLocalPlayer player)
            ChainHands.Of(player).ShowPrompt(player, prompts);
    }

    private static void ShowBreak(Level level, BlockPos conveyor, BlockPos offset)
    {
        var link = new ChainLink(conveyor, offset, false);
        int[] chain = { Block.GetStateId(Blocks.Chain.DefaultBlockState) };
        int count = (int)(ChainLink.GetSpan(offset) * ParticlesPerBlock);
        foreach (Vec3 point in link.GetPointsAlongBoth(conveyor, count))
            level.AddParticle(ParticleType.ParticleBlockCrack, point.X, point.Y, point.Z, 0.0, 0.0, 0.0, chain);
    }
}
