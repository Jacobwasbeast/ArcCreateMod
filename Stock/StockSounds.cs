using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Stock;

internal static class StockSounds
{
    private const float SoundRange = 16.0f;
    private const float ConfirmVolume = 0.5f;
    private const float ConfirmPitch = 0.8f;
    private const float DenyPitch = 0.5f;

    internal static SoundEvent Request { get; private set; }
    internal static SoundEvent Trade { get; private set; }

    internal static void Register()
    {
        Request = CreateRegistry.AddSound("stock_ticker_request");
        Trade = CreateRegistry.AddSound("stock_ticker_trade");
    }

    internal static void Confirm(Level level, BlockPos pos, float volume = 1.0f, float pitch = 1.0f)
    {
        Play(level, pos, SoundEvents.NoteBell, ConfirmVolume * volume, ConfirmPitch * pitch);
    }

    internal static void Deny(Level level, BlockPos pos, float volume = 1.0f)
    {
        Play(level, pos, SoundEvents.NoteBass, volume, DenyPitch);
    }

    internal static void Play(Level level, BlockPos pos, SoundEvent sound, float volume = 1.0f, float pitch = 1.0f)
    {
        level.PlaySound(null, pos, sound, SoundSource.Blocks, volume, pitch, SoundRange);
    }
}
