using System;
using Arc.Api.Util;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Sounds;

namespace ArcCreate.Decoration.Doors;

public sealed class SlidingDoorBlockEntity : BlockEntity, ITickable
{
    private const float Pace = 0.15f;
    private const int BridgeTicks = 2;
    private const float CloseVolume = 0.5f;
    private const float SoundRange = 16.0f;

    private bool _isStarted;
    private float _slide;
    private float _lastSlide;
    private int _bridge;

    internal BlockState State => Level.GetBlockState(Pos);

    public override ulong GetType() => CreateDoors.SlidingDoorType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new SlidingDoorBlockEntity();
        Clone(copy);
        return copy;
    }

    public override void Tick()
    {
        BlockState state = State;
        if (state.GetBlock() is not SlidingDoorBlock door)
            return;
        bool open = state.GetValue(DoorBlock.Open);
        bool isShown = state.GetValue(SlidingDoorBlock.Shown);
        Slide(open);
        if (Level.IsClientSide)
        {
            if (open)
                _bridge = Math.Min(_bridge + 1, BridgeTicks);
            else if (isShown)
                _bridge = Math.Max(_bridge - 1, 0);
        }
        else if (!open && !isShown && _slide == 0.0f)
        {
            door.Show(Level, Pos, state);
            Level.PlaySound(null, Pos, SoundEvents.IronDoorClose, SoundSource.Blocks, CloseVolume, 1.0f, SoundRange);
        }
    }

    internal bool Slide(bool open)
    {
        float target = open ? 1.0f : 0.0f;
        if (!_isStarted)
        {
            _isStarted = true;
            _slide = target;
        }

        _lastSlide = _slide;
        _slide = Math.Clamp(target, _slide - Pace, _slide + Pace);
        return _slide == target && _lastSlide != target;
    }

    internal void Continue(SlidingDoorBlockEntity before)
    {
        _isStarted = before._isStarted;
        _slide = before._slide;
        _lastSlide = before._lastSlide;
    }

    internal bool IsMoving(BlockState state) => !state.GetValue(SlidingDoorBlock.Shown) || _bridge != 0;

    internal float GetSlide(float partialTicks) => _lastSlide + (_slide - _lastSlide) * partialTicks;
}
