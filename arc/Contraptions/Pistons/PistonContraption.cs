using System.Collections.Generic;
using ArcCreate.Contraptions.Linear;
using ArcCreate.Contraptions.Movement;
using ArcCreate.Kinetics;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Pistons;

internal sealed class PistonContraption : TranslatingContraption
{
    internal const string Id = "piston";
    private const string StartTag = "InitialLength";
    private const string LengthTag = "ExtensionLength";
    private const string FacingTag = "Orientation";
    private const int MostPushed = 16;

    internal int Length { get; private set; }
    internal int StartExtension { get; private set; }
    internal Direction Facing { get; private set; }
    internal override string TypeId => Id;
    internal override BlockPos Origin => Anchor.Relative(Facing, StartExtension);
    private BlockPos Piston => Anchor.Relative(Facing.GetOpposite());

    internal static PistonContraption Assemble(Level level, BlockPos piston, Direction facing, bool retracts)
    {
        var contraption = new PistonContraption { Facing = facing, Anchor = piston.Relative(facing) };
        BlockState state = level.GetBlockState(piston);
        if (state.GetBlock() is not MechanicalPistonBlock block)
            return null;
        contraption.CollectPoles(level, piston, state, block.IsSticky);
        contraption.Search(level, retracts ? facing.GetOpposite() : facing,
            contraption.FindPushed(level, retracts, block.IsSticky));
        return contraption;
    }

    internal override bool IsAnchor(BlockPos pos)
    {
        BlockPos offset = pos - Anchor;
        int behind = -(offset.X * Facing.StepX + offset.Y * Facing.StepY + offset.Z * Facing.StepZ);
        return behind >= 1 && behind <= Length + 1 && AxisMath.Distance(offset) == behind;
    }

    internal override bool KeepsInWorld(Level level, BlockPos pos, BlockState state)
    {
        if (pos != Piston || state.GetBlock() is not MechanicalPistonBlock)
            return false;
        level.SetBlock(pos, state.SetValue(MechanicalPistonBlock.State, PistonState.Moving), Block.UpdateClients,
            false);
        return true;
    }

    internal override bool MergesIntoWorld(Level level, BlockPos pos, BlockState state)
    {
        if (pos != Piston)
            return false;
        BlockState piston = level.GetBlockState(pos);
        if (state.GetBlock() is PistonHeadBlock && piston.GetBlock() is MechanicalPistonBlock)
            level.SetBlock(pos, piston.SetValue(MechanicalPistonBlock.State, PistonState.Retracted), Block.UpdateAll,
                false);
        return true;
    }

    private void CollectPoles(Level level, BlockPos piston, BlockState state, bool isSticky)
    {
        int inFront = 0;
        if (state.GetValue(MechanicalPistonBlock.State) == PistonState.Extended)
            inFront = CollectInFront(level, piston);
        BlockState atPiston = inFront == 0
            ? CreateContraptions.PistonHead.GetState(Facing, isSticky)
            : CreateContraptions.PistonPole.DefaultBlockState.SetValue(PistonPoleBlock.Facing, Facing);
        AddPart(piston, atPiston, inFront);
        Direction back = Facing.GetOpposite();
        int behind = 0;
        BlockPos pos = piston.Relative(back);
        for (BlockState next = level.GetBlockState(pos);
             PistonLine.IsPole(next, Facing.Axis);
             next = level.GetBlockState(pos))
        {
            AddPart(pos, next.SetValue(PistonPoleBlock.Facing, Facing), inFront);
            pos = pos.Relative(back);
            CheckLength(++behind + inFront);
        }

        Length = behind + inFront;
        StartExtension = inFront;
        if (Length == 0)
            throw new AssemblyException("noPistonPoles");
        BlockPos near = BlockPos.Zero.Relative(back);
        BlockPos far = BlockPos.Zero.Relative(back, Length + 1);
        Bounds = AABB.NewPermanent(CellOf(near).Minmax(CellOf(far)));
    }

    private int CollectInFront(Level level, BlockPos piston)
    {
        var parts = new List<(BlockPos Pos, BlockState State)>();
        BlockPos pos = piston.Relative(Facing);
        BlockState next = level.GetBlockState(pos);
        while (PistonLine.IsPole(next, Facing.Axis) || PistonLine.IsHead(next, Facing))
        {
            parts.Add((pos, next.SetValue(PistonPoleBlock.Facing, Facing)));
            if (next.GetBlock() is PistonHeadBlock)
                break;
            CheckLength(parts.Count);
            pos = pos.Relative(Facing);
            next = level.GetBlockState(pos);
        }

        foreach ((BlockPos at, BlockState state) in parts)
            AddPart(at, state, parts.Count);
        return parts.Count;
    }

    private void AddPart(BlockPos pos, BlockState state, int inFront)
    {
        Add(new MovedBlock(pos.Relative(Facing.GetOpposite(), inFront) - Anchor, state, null, null));
    }

    private static void CheckLength(int poles)
    {
        if (poles > ContraptionSettings.MostPoles.Value)
            throw new AssemblyException("tooManyPistonPoles", ContraptionSettings.MostPoles.Value.ToString());
    }

    private static AABB CellOf(BlockPos pos) => new(pos.X, pos.Y, pos.Z, pos.X + 1.0, pos.Y + 1.0, pos.Z + 1.0);

    private List<BlockPos> FindPushed(Level level, bool retracts, bool isSticky)
    {
        var pushed = new List<BlockPos>();
        if (retracts && !isSticky)
            return pushed;
        int most = retracts ? 1 : MostPushed + 1;
        for (int i = 0; i < most; i++)
        {
            BlockPos pos = Origin.Relative(Facing, i);
            if (level.IsOutsideBuildHeight(pos))
                break;
            if (!level.HasChunkAt(pos))
                throw AssemblyException.Unloaded(pos);
            BlockState state = level.GetBlockState(pos);
            BlockMovement movement = BlockMovement.Of(state);
            if (!movement.IsNecessary(level, pos, state) ||
                movement.IsBrittle(state) && state.GetBlock() is not WoolCarpetBlock ||
                PistonLine.IsHead(state, retracts ? Facing : Facing.GetOpposite()))
                break;
            if (!movement.IsAllowed(level, pos, state))
            {
                if (retracts)
                    break;
                throw AssemblyException.Unmovable(pos, state.GetBlock());
            }

            if (retracts && state.GetBlock().GetPistonPushReaction(state) == PistonPushReaction.PushOnly)
                break;
            pushed.Add(pos);
            if (movement.IsNotSupportive(state, Facing))
                break;
        }

        return pushed;
    }

    internal override void SaveDetails(CompoundTag tag)
    {
        tag.PutInt(StartTag, StartExtension);
        tag.PutInt(LengthTag, Length);
        tag.PutByte(FacingTag, (byte)Facing.Data3D);
    }

    internal override void LoadDetails(CompoundTag tag)
    {
        StartExtension = tag.GetInt(StartTag);
        Length = tag.GetInt(LengthTag);
        Facing = Direction.From3DDataValue(tag.GetByte(FacingTag));
    }
}
