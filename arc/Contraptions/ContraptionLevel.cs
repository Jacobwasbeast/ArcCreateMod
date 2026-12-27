using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Worlds;
using ConsolesForever.Levels.Biomes;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions;

internal sealed class ContraptionLevel : ImaginaryLevel
{
    private const int BlockLightShift = 4;

    private static readonly Dictionary<Level, ContraptionLevel> s_serverLevels = new();
    private static ContraptionLevel s_clientLevel;

    private Contraption _contraption;

    private ContraptionLevel(Level real) : base(real)
    {
    }

    internal bool IsRecording { get; set; }

    internal Dictionary<BlockPos, BlockEntity> ShownEntities { get; set; }

    internal static ContraptionLevel Of(Level real)
    {
        if (real.IsClientSide)
        {
            if (s_clientLevel?.Real != real)
                s_clientLevel = new ContraptionLevel(real);
            return s_clientLevel;
        }

        if (!s_serverLevels.TryGetValue(real, out ContraptionLevel level))
        {
            level = new ContraptionLevel(real);
            s_serverLevels.Add(real, level);
        }

        return level;
    }

    internal static void Forget(Level real) => s_serverLevels.Remove(real);

    internal static void ForgetClient() => s_clientLevel = null;

    internal void Show(Contraption contraption) => _contraption = contraption;

    protected override BlockState StateAt(BlockPos pos)
    {
        return _contraption.Blocks.TryGetValue(pos, out MovedBlock block)
            ? block.State
            : Blocks.Air.DefaultBlockState;
    }

    private BlockPos ToWorld(BlockPos pos)
    {
        return _contraption.Entity.ToWorld(Vector3d.CentreOf(pos), 1.0f).ToBlockPos();
    }

    public override BlockEntity GetBlockEntity(BlockPos pos)
    {
        return ShownEntities != null && ShownEntities.TryGetValue(pos, out BlockEntity entity) ? entity : null;
    }

    public override bool IsAllEmpty() => _contraption.Blocks.Count == 0;

    public override Biome GetBiome(BlockPos pos) => Real.GetBiome(ToWorld(pos));

    public override int GetLightColor(BlockPos pos, int lightValue, int cacheIndex)
    {
        return IsRecording
            ? lightValue << BlockLightShift
            : Real.GetLightColor(ToWorld(pos), lightValue, -1);
    }

    public override int GetBrightness(LightLayerVariety layer, BlockPos pos)
    {
        return IsRecording ? 0 : Real.GetBrightness(layer, ToWorld(pos));
    }

    public override float GetBrightness(BlockPos pos, int lightValue)
    {
        return IsRecording ? 1.0f : Real.GetBrightness(ToWorld(pos), lightValue);
    }

    public override float GetBrightness(BlockPos pos) => GetBrightness(pos, 0);

    public override bool SetBlock(BlockPos pos, BlockState state, int flags, bool forceUpdate) => false;
}
