using System.Collections.Generic;
using ArcCreate.Belts;
using ArcCreate.Kinetics;
using ArcCreate.Schematics.Templates;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Schematics.Printing;

internal sealed class PrintedBelt : PrintedPart
{
    private const string AxisTag = "Axis";
    private const string StartTag = "Start";
    private const string EndTag = "End";
    private const string CasingsTag = "Casings";

    private static readonly BeltCasing[] s_casings = { BeltCasing.None, BeltCasing.Andesite, BeltCasing.Brass };

    private readonly DirectionAxis _axis;
    private readonly BlockPos _start;
    private readonly BlockPos _end;
    private readonly byte[] _casings;

    private PrintedBelt(BlockPos target, BlockState last, List<BlockState> segments, BlockPos start) : base(target)
    {
        _axis = GetAxis(last);
        _start = start;
        _end = start + new BeltPath(last).Step.Multiply(segments.Count - 1);
        _casings = new byte[segments.Count];
        for (int i = 0; i < _casings.Length; i++)
            _casings[i] = (byte)System.Array.IndexOf(s_casings, BeltBlock.CasingOf(segments[i]));
    }

    internal PrintedBelt(BlockPos target, CompoundTag tag) : base(target)
    {
        _axis = DirectionAxis.Values[tag.GetByte(AxisTag)];
        _start = BlockPos.DecompressBlockPos(tag.GetLong(StartTag));
        _end = BlockPos.DecompressBlockPos(tag.GetLong(EndTag));
        _casings = tag.GetByteArray(CasingsTag);
    }

    internal override BlockState Shown => GetShaft(_axis);
    protected override string Kind => BeltKind;

    internal static PrintedPart Make(SchematicLevel level, BlockPos pos, BlockState state)
    {
        BeltPart part = BeltBlock.PartOf(state);
        if (part == BeltPart.Middle)
            return null;
        if (!IsLast(state, part))
            return new PrintedBlock(pos, GetShaft(GetAxis(state)), null);
        var path = new BeltPath(state);
        BlockPos start = pos;
        for (int i = 0; i < KineticSettings.LongestBelt.Value && !IsPart(level, start, BeltPart.Start); i++)
            start -= path.Step;
        var segments = new List<BlockState>();
        for (BlockPos at = start; segments.Count < KineticSettings.LongestBelt.Value; at += path.Step)
        {
            BlockState segment = level.GetBlockState(at);
            if (!BeltBlock.IsBelt(segment))
                break;
            segments.Add(segment);
            if (BeltBlock.PartOf(segment) == BeltPart.End)
                return new PrintedBelt(pos, state, segments, start);
        }

        return new PrintedBlock(pos, GetShaft(GetAxis(state)), null);
    }

    internal override void Place(Level level)
    {
        SchematicPlacer.Place(level, Target, Shown, null);
        if (_casings.Length == 0 || !BeltChain.CanBuild(level, _start, _end))
            return;
        BeltChain.Build(level, _start, _end);
        BlockPos step = new BeltPath(level.GetBlockState(_start)).Step;
        for (int i = 0; i < _casings.Length; i++)
            if (_casings[i] > 0 && _casings[i] < s_casings.Length)
                BeltBlock.Encase(level, _start + step.Multiply(i), s_casings[_casings[i]]);
    }

    protected override void Write(CompoundTag tag)
    {
        tag.PutByte(AxisTag, (byte)_axis.Id);
        tag.PutLong(StartTag, _start.CompressBlockPos());
        tag.PutLong(EndTag, _end.CompressBlockPos());
        tag.PutByteArray(CasingsTag, _casings);
    }

    private static bool IsLast(BlockState state, BeltPart part)
    {
        BeltSlope slope = BeltBlock.SlopeOf(state);
        if (slope == BeltSlope.Downward)
            return part == BeltPart.Start;
        if (slope == BeltSlope.Upward)
            return part == BeltPart.End;
        return part == (AxisMath.IsPositive(HorizontalKineticBlock.FacingOf(state)) ? BeltPart.End : BeltPart.Start);
    }

    private static bool IsPart(Level level, BlockPos pos, BeltPart part)
    {
        BlockState state = level.GetBlockState(pos);
        return BeltBlock.IsBelt(state) && BeltBlock.PartOf(state) == part;
    }

    private static DirectionAxis GetAxis(BlockState belt) => CreateMod.Belt.GetRotationAxis(belt);

    private static BlockState GetShaft(DirectionAxis axis) => CreateMod.Shaft.GetState(axis);
}
