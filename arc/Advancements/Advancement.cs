using Arc.Api.Achievements;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Server.Players;
using ConsolesForever.Stats;

namespace ArcCreate.Advancements;

internal sealed class Advancement
{
    private readonly Stat _stat;
    private readonly int _index;

    internal Advancement(Stat stat)
    {
        _stat = stat;
        _index = Count++;
    }

    internal static int Count { get; private set; }

    internal void AwardTo(Player player)
    {
        if (player is not ServerPlayer server || server.HasDisconnected())
            return;
        SentAwards sent = SentAwards.Of(server);
        if (sent.Contains(_index) || server.CanRecordStats(_stat, GenericStats.ParamNoArgs()) == 0)
            return;
        sent.Add(_index);
        ArcAchievements.Award(server, _stat);
    }

    internal void AwardTo(BlockEntity machine)
    {
        if (!machine.Level.IsClientSide)
            AwardTo(MachineBuilders.Find(machine));
    }

    internal void AwardTo(BlockEntity machine, double reach)
    {
        if (!machine.Level.IsClientSide && MachineBuilders.Find(machine) is { } builder &&
            builder.DistanceToSqr(machine.Pos.X + 0.5, machine.Pos.Y + 0.5, machine.Pos.Z + 0.5) < reach * reach)
            AwardTo(builder);
    }
}
