using Arc.Api.Client.Networking;
using ConsolesForever.Blocks;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.ChainConveyors;

internal sealed class ChainSelection
{
    private const float PlacePitch = 0.8f;
    private const float DenyVolume = 1.0f;
    private const float DenyPitch = 0.5f;
    private const float SoundRange = 16.0f;

    private Level _level;

    internal BlockPos? First { get; private set; }
    internal BlockPos? Second { get; private set; }
    internal bool Fits { get; private set; }
    internal int Cost { get; private set; }

    internal void Update(MultiplayerLocalPlayer player, BlockPos? aimed)
    {
        Second = null;
        Fits = false;
        Cost = 0;
        if (First is not { } first)
            return;
        if (_level != player.Level || _level.GetBlockEntity(first) is not ChainConveyorBlockEntity)
        {
            Clear(player);
            return;
        }

        if (aimed is not { } second || second == first)
            return;
        Second = second;
        string problem = ChainRules.FindProblem(_level, player, first, second);
        Fits = problem == null;
        if (problem is null or ChainRules.NotEnoughKey)
            Cost = ChainLink.GetCost(second - first);
    }

    internal void Clear(MultiplayerLocalPlayer player)
    {
        First = null;
        player.DisplayClientMessage(ChainRules.ClearedKey, true);
    }

    internal void Click(MultiplayerLocalPlayer player, ChainConveyorBlockEntity conveyor)
    {
        if (First is not { } first)
        {
            Start(player, conveyor);
            return;
        }

        First = null;
        if (first == conveyor.Pos)
        {
            Deny(player, ChainRules.ClearedKey);
            return;
        }

        string problem = ChainRules.FindProblem(player.Level, player, first, conveyor.Pos);
        if (problem != null)
        {
            Deny(player, problem);
            return;
        }

        ClientPlayNetworking.Send(player.PacketListener, ChainPackets.Link,
            ChainPackets.WriteLink(first, conveyor.Pos, true));
        SoundType sounds = SoundType.Chain;
        player.Level.PlaySound(player, conveyor.Pos, sounds.PlaceSound, SoundSource.Blocks,
            (sounds.Volume + 1.0f) / 2.0f, sounds.Pitch * PlacePitch, SoundRange);
    }

    private void Start(MultiplayerLocalPlayer player, ChainConveyorBlockEntity conveyor)
    {
        if (conveyor.IsFull)
        {
            Deny(player, ChainRules.FullKey);
            return;
        }

        First = conveyor.Pos;
        _level = player.Level;
        player.DisplayClientMessage(ChainRules.SelectSecondKey, true);
    }

    private static void Deny(MultiplayerLocalPlayer player, string key)
    {
        player.DisplayClientMessage(key, true);
        player.Level.PlaySound(player, new BlockPos(player), SoundEvents.NoteBass, SoundSource.Players, DenyVolume,
            DenyPitch, SoundRange);
    }
}
