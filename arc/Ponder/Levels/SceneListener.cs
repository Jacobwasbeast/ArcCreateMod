using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Ponder.Levels;

internal sealed class SceneListener : LevelListener
{
    private readonly SceneWorld _world;

    internal SceneListener(SceneWorld world)
    {
        _world = world;
    }

    public override void BlockChanged(Level level, BlockPos pos, BlockState oldState, BlockState newState, int flags,
        bool immediate)
    {
        _world.MarkChanged(pos);
    }

    public override void BlockLightChanged(BlockPos pos)
    {
    }

    public override void SetBlocksDirty(int minX, int minY, int minZ, int maxX, int maxY, int maxZ, Level level)
    {
        for (int x = minX; x <= maxX; x++)
            for (int y = minY; y <= maxY; y++)
                for (int z = minZ; z <= maxZ; z++)
                    _world.MarkChanged(new BlockPos(x, y, z));
    }

    public override void AllChanged()
    {
    }

    public override void PlayStreamingMusic(SoundEvent sound, BlockPos pos, bool playing)
    {
    }

    public override void PlaySound(Player player, SoundEvent sound, SoundSource source, double x, double y, double z,
        float volume, float pitch, float range)
    {
    }

    public override void AddParticle(Level level, ParticleTypeId type, bool overrideLimiter, double x, double y,
        double z, double xa, double ya, double za, int[] @params)
    {
        _world.Particles.Add(type, x, y, z, xa, ya, za, @params);
    }

    public override void AddParticle(Level level, ParticleTypeId type, bool overrideLimiter, bool force, double x,
        double y, double z, double xa, double ya, double za, int[] @params)
    {
        _world.Particles.Add(type, x, y, z, xa, ya, za, @params);
    }

    public override void EntityAdded(Entity entity)
    {
    }

    public override void EntityRemoved(Entity entity)
    {
    }

    public override void PlayerRemoved(Entity player)
    {
    }

    public override void GlobalLevelEvent(int type, BlockPos pos, int data)
    {
    }

    public override void LevelEvent(Player player, int type, BlockPos pos, int data)
    {
        if (type == ConsolesForever.Levels.LevelEvent.ParticlesDestroyBlock)
            _world.Particles.Break(pos, ConsolesForever.Blocks.Block.StateById(data));
    }

    public override void DestroyBlockProgress(int breakerId, BlockPos pos, int progress)
    {
    }
}
