using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Elevators;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Redstone.Contacts;

internal sealed class ContactActor : ActorBehaviour
{
    private const string LastTag = "lastContact";
    private const double Reach = 0.65;

    private readonly ContactBlock _contact;

    internal ContactActor(ContactBlock contact)
    {
        _contact = contact;
    }

    public override Vector3d GetReach(ActorContext context)
    {
        return Vector3d.StepOf(TurnableBlock.FacingOf(context.State)) * Reach;
    }

    public override void Visit(ActorContext context, BlockPos pos)
    {
        Level level = context.Level;
        if (level.IsClientSide || context.IsFirstMovement)
            return;
        Release(context);
        BlockState state = level.GetBlockState(pos);
        if (state.GetBlock() is not (ContactBlock or ElevatorContactBlock) ||
            TurnableBlock.FacingOf(state) != GetWorldFacing(context).GetOpposite())
            return;
        if (state.GetBlock() == _contact)
            level.SetBlockAndUpdate(pos, ContactBlock.SetPowered(state, true));
        else
            (context.Contraption as ElevatorContraption)?.AnnounceFloor(level, pos);
        context.Data.PutLong(LastTag, pos.CompressBlockPos());
    }

    public override void Stop(ActorContext context) => Release(context);

    private static Direction GetWorldFacing(ActorContext context)
    {
        Vector3d towards = context.Turn(Vector3d.StepOf(TurnableBlock.FacingOf(context.State)));
        return Direction.FromVec3(Vec3.NewTemp(towards.X, towards.Y, towards.Z));
    }

    private void Release(ActorContext context)
    {
        if (!context.Data.Contains(LastTag))
            return;
        BlockPos last = BlockPos.DecompressBlockPos(context.Data.GetLong(LastTag));
        context.Data.Remove(LastTag);
        if (context.Level.GetBlockState(last).GetBlock() == _contact)
            context.Level.AddToTickNextTick(last, _contact, 1);
    }
}
