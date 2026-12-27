using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Packages.Ports;

internal sealed class PortSelection
{
    private static readonly PortSelection[] s_selections = { new(), new(), new(), new() };

    private Level _level;

    internal PortChoice Choice { get; set; }
    internal BlockPos? Place { get; private set; }
    internal string Problem { get; private set; }

    internal static PortSelection Of(LocalPlayer player) => s_selections[player.UserIndex];

    internal void Update(LocalPlayer player)
    {
        if (_level != player.Level)
        {
            _level = player.Level;
            Choice = null;
        }

        string old = Problem;
        Place = Choice != null && FitsHand(player.GetMainHandItem()) ? FindPlace(player) : null;
        Problem = Place is { } place ? PortRules.FindProblem(Choice, place) : null;
        if (Problem != null && Problem != old)
            player.DisplayClientMessage(Problem, true);
    }

    internal void Clear() => Choice = null;

    internal bool FitsHand(ItemInstance held)
    {
        return Choice.ReachesDown ? PortHands.IsPostbox(held) : PortHands.IsFrogport(held);
    }

    private static BlockPos? FindPlace(LocalPlayer player)
    {
        HitResult hit = player.Pick(Minecraft.GetInstance().GameModes[player.UserIndex].GetPickRange(), 1.0f);
        if (hit is not { Type: HitResultType.Block })
            return null;
        BlockPos pos = hit.AsBlockPos;
        return player.Level.GetBlockState(pos).GetBlock().MayReplaceWithPlace(player.Level, pos)
            ? pos
            : pos.Relative(hit.Direction);
    }
}
