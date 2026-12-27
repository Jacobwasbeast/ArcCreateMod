using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Client.Particles;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Ponder.Levels;

internal sealed class SceneParticles
{
    private readonly Level _level;
    private ParticleEngine _engine;

    internal SceneParticles(Level level)
    {
        _level = level;
    }

    internal bool IsMuted { get; set; }

    internal void Clear() => _engine = null;

    internal void Add(ParticleTypeId type, double x, double y, double z, double speedX, double speedY, double speedZ,
        int[] arguments = null)
    {
        if (!IsMuted)
            GetEngine().CreateParticle(type, x, y, z, speedX, speedY, speedZ, arguments, _level);
    }

    internal void Break(BlockPos pos, BlockState state)
    {
        if (!IsMuted && state != null && state.GetBlock() != Blocks.Air)
            GetEngine().Destroy(pos, state);
    }

    internal void Tick() => _engine?.Tick();

    internal void Render(Entity eye, float partialTicks)
    {
        _engine?.Render(eye, partialTicks, 1);
        _engine?.Render(eye, partialTicks, 0);
    }

    private ParticleEngine GetEngine()
    {
        if (_engine != null)
            return _engine;
        ParticleEngine shared = Minecraft.GetInstance().ParticleEngine;
        _engine = new ParticleEngine(_level, shared.Textures);
        foreach (KeyValuePair<ParticleTypeId, ParticleProvider> provider in shared.Providers)
            _engine.Providers[provider.Key] = provider.Value;
        return _engine;
    }
}
