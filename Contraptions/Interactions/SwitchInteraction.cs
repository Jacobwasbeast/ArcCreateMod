using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Sounds;

namespace ArcCreate.Contraptions.Interactions;

internal class SwitchInteraction : MovedInteraction
{
    private const float Volume = 0.3f;
    private const float Range = 16.0f;
    private const float LowestPitch = 0.9f;
    private const float PitchSpread = 0.1f;

    private readonly AbstractProperty<bool> _property;

    internal SwitchInteraction(AbstractProperty<bool> property)
    {
        _property = property;
    }

    internal SoundEvent OnSound { get; init; }
    internal SoundEvent OffSound { get; init; }
    internal float? OnPitch { get; init; }
    internal float? OffPitch { get; init; }

    public sealed override bool Use(ContraptionEntity entity, MovedBlock block, Player player, InteractionHand hand)
    {
        if (!entity.Level.IsClientSide)
            Switch(entity, block, player);
        return true;
    }

    protected virtual void Switch(ContraptionEntity entity, MovedBlock block, Player player)
    {
        bool isOn = !block.State.GetValue(_property);
        entity.ChangeBlock(block.Pos, block.State.SetValue(_property, isOn));
        Play(player, isOn);
    }

    protected void Play(Player player, bool isOn)
    {
        float? pitch = isOn ? OnPitch : OffPitch;
        if ((isOn ? OnSound : OffSound) is { } sound)
            player.Level.PlaySound(null, new BlockPos(player), sound, SoundSource.Blocks, Volume,
                pitch ?? LowestPitch + player.Level.Random.NextFloat() * PitchSpread, Range);
    }
}
