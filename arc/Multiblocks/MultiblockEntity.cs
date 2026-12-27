using System;
using System.Collections.Generic;
using ArcCreate.Contraptions;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Multiblocks;

public abstract class MultiblockEntity : BlockEntity, IMovedBlockEntity
{
    internal const int MaxWidth = 3;

    private const string LooseTag = "Loose";
    private const string OffsetXTag = "OffsetX";
    private const string OffsetYTag = "OffsetY";
    private const string OffsetZTag = "OffsetZ";
    private const string WidthTag = "Width";
    private const string LengthTag = "Height";

    private BlockPos _offset = BlockPos.Zero;
    private bool _isLoose = true;
    private bool _isChecked;

    internal int Width { get; private set; } = 1;
    internal int Length { get; private set; } = 1;
    internal int Size => Width * Width * Length;
    internal bool IsController => _offset.Equals(BlockPos.Zero);
    internal BlockPos ControllerPos => Pos.Offset(_offset);
    internal abstract DirectionAxis MainAxis { get; }
    internal virtual bool HasContent => false;
    internal virtual BlockState LooseState => Level.GetBlockState(Pos).GetBlock().DefaultBlockState;

    internal static BlockPos Locate(BlockPos origin, DirectionAxis axis, int along, int first, int second)
    {
        if (axis == DirectionAxis.X)
            return origin.Offset(along, first, second);
        return axis == DirectionAxis.Y
            ? origin.Offset(first, along, second)
            : origin.Offset(first, second, along);
    }

    internal static int? ReadControllerSize(CompoundTag tag)
    {
        if (tag.GetInt(OffsetXTag) != 0 || tag.GetInt(OffsetYTag) != 0 || tag.GetInt(OffsetZTag) != 0)
            return null;
        int width = Math.Clamp(tag.GetInt(WidthTag), 1, MaxWidth);
        return width * width * Math.Max(1, tag.GetInt(LengthTag));
    }

    internal static void WriteShape(CompoundTag tag, BlockPos offset, int width, int length)
    {
        tag.PutInt(OffsetXTag, offset.X);
        tag.PutInt(OffsetYTag, offset.Y);
        tag.PutInt(OffsetZTag, offset.Z);
        tag.PutInt(WidthTag, width);
        tag.PutInt(LengthTag, length);
    }

    internal abstract int GetMaxLength(int width);

    internal abstract void Arrange();

    internal virtual bool CanJoin(MultiblockEntity other) => true;

    internal MultiblockEntity FindController()
    {
        if (IsController)
            return this;
        return PartAt(ControllerPos) is { IsController: true } controller ? controller : null;
    }

    internal MultiblockEntity PartAt(BlockPos pos)
    {
        return Level.HasChunkAt(pos) && Level.GetBlockEntity(pos) is MultiblockEntity part && !part.IsRemoved() &&
               part.GetType() == GetType()
            ? part
            : null;
    }

    internal void Detach()
    {
        _offset = BlockPos.Zero;
        Reshape(1, 1);
        _isLoose = true;
    }

    internal void Attach(MultiblockEntity controller)
    {
        BlockPos to = controller.Pos;
        _offset = new BlockPos(to.X - Pos.X, to.Y - Pos.Y, to.Z - Pos.Z);
        Reshape(1, 1);
        MoveContentTo(controller);
        _isLoose = false;
    }

    internal void Settle() => _isLoose = false;

    internal void Reshape(int width, int length)
    {
        Width = width;
        Length = length;
        OnReshaped();
    }

    internal virtual void Disband(List<MultiblockEntity> parts)
    {
        foreach (MultiblockEntity part in parts)
            part.Detach();
    }

    protected abstract void OnReshaped();

    protected virtual void MoveContentTo(MultiblockEntity controller)
    {
    }

    protected void Assemble()
    {
        if (!_isChecked)
            CheckShape();

        if (!_isLoose)
            return;
        _isLoose = false;
        new MultiblockAssembly(this).Join();
    }

    void IMovedBlockEntity.OnPlacedByContraption(StructureTransform transform)
    {
        _offset = transform.ApplyOffset(_offset);
    }

    private void CheckShape()
    {
        _isChecked = true;
        if (IsController)
            _isChecked = Size == 1 || new MultiblockRepair(this).Run();
        else if (Level.HasChunkAt(ControllerPos) && FindController() == null)
            Detach();
    }

    internal void HandOver(List<MultiblockEntity> parts, MultiblockEntity next)
    {
        int width = Width;
        int length = Length;
        next._offset = BlockPos.Zero;
        next.Reshape(width, length);
        CopySettings(next);
        MoveContentTo(next);
        foreach (MultiblockEntity part in parts)
            if (part != next)
                part.Attach(next);
        next._isChecked = true;
        next.Settle();
        next.Arrange();
    }

    protected virtual void CopySettings(MultiblockEntity next)
    {
    }

    protected void UpdateSignals()
    {
        DirectionAxis axis = MainAxis;
        for (int along = 0; along < Length; along++)
            for (int first = 0; first < Width; first++)
                for (int second = 0; second < Width; second++)
                {
                    BlockPos pos = Locate(Pos, axis, along, first, second);
                    Level.UpdateNeighbourForOutputSignal(pos, Level.GetBlockState(pos).GetBlock());
                }
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        ReadShape(tag);
        _isLoose = tag.GetBoolean(LooseTag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        WriteShape(tag);
        tag.PutBoolean(LooseTag, _isLoose);
        return tag;
    }

    protected void ReadShape(CompoundTag tag)
    {
        _offset = new BlockPos(tag.GetInt(OffsetXTag), tag.GetInt(OffsetYTag), tag.GetInt(OffsetZTag));
        int width = Math.Clamp(tag.GetInt(WidthTag), 1, MaxWidth);
        Reshape(width, Math.Clamp(tag.GetInt(LengthTag), 1, GetMaxLength(width)));
    }

    protected void WriteShape(CompoundTag tag) => WriteShape(tag, _offset, Width, Length);
}
