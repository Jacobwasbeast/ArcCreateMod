using System;
using Arc.Api.Util;
using ArcCreate.Contraptions.Glue;
using ArcCreate.Contraptions.Movement;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Sounds;

namespace ArcCreate.Contraptions.Stickers;

public sealed class StickerBlockEntity : BlockEntity, ITickable
{
    private const float Step = 0.4f;
    private const float Volume = 0.35f;
    private const float AttachPitch = 0.75f;
    private const float DetachPitch = 0.2f;
    private const float SoundRange = 16.0f;

    private bool _isStarted;
    private bool _wasExtended;
    private float _last;
    private float _reach;

    public override ulong GetType() => CreateContraptions.StickerType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new StickerBlockEntity();
        Clone(copy);
        return copy;
    }

    internal float GetReach(BlockState state, float partialTicks)
    {
        if (!_isStarted)
            return StickerBlock.IsExtended(state) ? 1.0f : 0.0f;
        return _last + (_reach - _last) * partialTicks;
    }

    public override void Tick()
    {
        if (!Level.IsClientSide)
            return;
        BlockState state = Level.GetBlockState(Pos);
        if (state.GetBlock() is not StickerBlock)
            return;
        bool isExtended = StickerBlock.IsExtended(state);
        float target = isExtended ? 1.0f : 0.0f;
        if (!_isStarted)
        {
            _isStarted = true;
            _wasExtended = isExtended;
            _reach = target;
        }

        _last = _reach;
        _reach += Math.Clamp(target - _reach, -Step, Step);
        Direction facing = StickerBlock.FacingOf(state);
        if (_wasExtended && !isExtended && IsAttached(facing))
            PlaySound(DetachPitch);
        _wasExtended = isExtended;
        if (_reach == _last || _reach < 1.0f || !IsAttached(facing))
            return;
        GlueEffects.CoverFace(Level, Pos, facing, true);
        PlaySound(AttachPitch);
    }

    private bool IsAttached(Direction facing)
    {
        BlockPos front = Pos.Relative(facing);
        BlockState state = Level.GetBlockState(front);
        return BlockMovement.Of(state).CanGlue(Level, front, state, facing.GetOpposite());
    }

    private void PlaySound(float pitch)
    {
        Level.PlayLocalSound(Pos.X + 0.5, Pos.Y + 0.5, Pos.Z + 0.5, SoundEvents.SlimePlace, SoundSource.Blocks,
            Volume, pitch, false, SoundRange);
    }
}
