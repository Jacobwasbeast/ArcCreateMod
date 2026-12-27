using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Sounds;

namespace ArcCreate.Packages.Ports;

internal static class FrogportEffects
{
    private const float OpenVolume = 0.5f;
    private const float OpenPitch = 1.6f;
    private const float ClosePitch = 1.25f;
    private const float CloseSpread = 0.25f;
    private const float TouchVolume = 0.25f;
    private const float TouchPitch = 1.2f;
    private const float Range = 16.0f;
    private const int Crumbs = 5;
    private const float CrumbDrop = 0.25f;

    internal static void PlayOpen(PortBlockEntity port)
    {
        Play(port, Vector3d.CentreOf(port.Pos), SoundEvents.SmallSlimeSquish, OpenVolume, OpenPitch);
    }

    internal static void PlayClose(PortBlockEntity port)
    {
        Play(port, Vector3d.CentreOf(port.Pos), CreatePorts.CloseSound, 1.0f,
            ClosePitch + port.Level.Random.NextFloat() * CloseSpread);
    }

    internal static void PlayTouch(PortBlockEntity port)
    {
        if (port.Target?.FindPoint(port) is { } point)
            Play(port, point, SoundType.Chain.StepSound, TouchVolume, TouchPitch);
    }

    internal static void ShowStart(PortBlockEntity port, bool isSending)
    {
        PlayOpen(port);
        Play(port, Vector3d.CentreOf(port.Pos), isSending ? SoundEvents.SlimeAttack : CreatePorts.CatchSound, 1.0f,
            1.0f);
        if (isSending || port.Target?.FindPoint(port) is not { } point)
            return;
        int[] chain = { Block.GetStateId(Blocks.Chain.DefaultBlockState) };
        for (int i = 0; i < Crumbs; i++)
            port.Level.AddParticle(ParticleType.ParticleBlockCrack, point.X,
                point.Y - port.Level.Random.NextFloat() * CrumbDrop, point.Z, 0.0, 0.0, 0.0, chain);
    }

    private static void Play(PortBlockEntity port, Vector3d point, SoundEvent sound, float volume, float pitch)
    {
        port.Level.PlayLocalSound(point.X, point.Y, point.Z, sound, SoundSource.Blocks, volume, pitch, false, Range);
    }
}
