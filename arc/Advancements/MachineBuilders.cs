using System.Collections.Generic;
using Arc.Api.Attachments;
using Arc.Api.BlockEntities;
using Arc.Api.Event.Player;
using Arc.Api.Util;
using ArcCreate.Deployers;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Advancements;

internal static class MachineBuilders
{
    private const string OwnerTag = "Owner";

    private static readonly HashSet<ulong> s_remembering = new();
    private static AttachmentType<string> s_owner;

    internal static void Register()
    {
        s_owner = AttachmentRegistry.Create<string>(new Identifier(CreateMod.Id, "builder"))
            .Persistent((tag, owner) => tag.PutString(OwnerTag, owner), tag => tag.GetString(OwnerTag)).Register();
        PlayerBlockPlaceEvents.After.Register(Remember);
    }

    internal static void Add(params BlockEntityTypeBase[] machines)
    {
        foreach (BlockEntityTypeBase machine in machines)
            s_remembering.Add(machine.GetGameType());
    }

    internal static Player Find(BlockEntity machine)
    {
        string owner = machine.Attachments().Get(s_owner);
        return owner == null ? null : machine.Level.GetPlayerByUUID(owner);
    }

    internal static void Remember(Level level, Player player, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide && player is not DeployerPlayer && level.GetBlockEntity(pos) is { } machine &&
            s_remembering.Contains(machine.GetType()))
            machine.Attachments().Set(s_owner, player.GetUUID());
    }
}
