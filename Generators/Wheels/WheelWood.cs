using System;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcCreate.Generators.Wheels;

internal sealed class WheelWood
{
    private const string LogSuffix = "_log";
    private const string StemSuffix = "_stem";

    private WheelWood(int index, Block planks, string name, string logSuffix)
    {
        Index = index;
        Planks = planks;
        PlanksTexture = "minecraft:block/" + name + "_planks";
        LogTexture = "minecraft:block/" + name + logSuffix;
        LogTopTexture = LogTexture + "_top";
    }

    internal static WheelWood[] All { get; } =
    {
        new(0, GameBlocks.OakPlanks, "oak", LogSuffix), new(1, GameBlocks.SprucePlanks, "spruce", LogSuffix),
        new(2, GameBlocks.BirchPlanks, "birch", LogSuffix), new(3, GameBlocks.JunglePlanks, "jungle", LogSuffix),
        new(4, GameBlocks.AcaciaPlanks, "acacia", LogSuffix),
        new(5, GameBlocks.DarkOakPlanks, "dark_oak", LogSuffix),
        new(6, GameBlocks.CrimsonPlanks, "crimson", StemSuffix),
        new(7, GameBlocks.WarpedPlanks, "warped", StemSuffix)
    };

    internal static WheelWood Oak => All[0];
    internal static WheelWood Spruce => All[1];
    internal int Index { get; }
    internal Block Planks { get; }
    internal string PlanksTexture { get; }
    internal string LogTexture { get; }
    internal string LogTopTexture { get; }

    internal static WheelWood Find(Block planks) => Array.Find(All, wood => wood.Planks == planks);

    internal static bool TryApply(Level level, BlockPos pos, Player player, InteractionHand hand)
    {
        return player.Abilities.MayBuild && player.GetItemInHand(hand).GetItem() is BlockItem item &&
               Find(item.Block) is { } wood && level.GetBlockEntity(pos) is WaterWheelBlockEntity wheel &&
               wheel.TryCover(wood);
    }
}
