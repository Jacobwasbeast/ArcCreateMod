using System;
using System.Globalization;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Items.Enchantments;
using ConsolesForever.Levels;
using GameItems = ConsolesForever.Items.Items;

namespace ArcCreate.Redstone.DisplayLinks.Sources;

internal sealed class EnchantingSource : LineSource
{
    private const int LastSlot = 2;
    private const int ShelfDistance = 2;
    private const int ShelfHeight = 2;

    internal EnchantingSource() : base("max_enchant_level")
    {
    }

    protected override string ReadLine(DisplayContext context, DisplaySpace space)
    {
        int shelves = CountShelves(context.Level, context.SourcePos);
        return EnchantmentHelper.GetEnchantmentCost(context.Level.Random, LastSlot, shelves,
            new ItemInstance(GameItems.DiamondPickaxe)).ToString(CultureInfo.InvariantCulture);
    }

    protected override LineStyle GetStyle(DisplayContext context, string line) => LineStyle.Number;

    private static int CountShelves(Level level, BlockPos table)
    {
        int count = 0;
        for (int x = -ShelfDistance; x <= ShelfDistance; x++)
            for (int z = -ShelfDistance; z <= ShelfDistance; z++)
            {
                BlockPos between = table.Offset(Math.Sign(x), 0, Math.Sign(z));
                if (Math.Max(Math.Abs(x), Math.Abs(z)) < ShelfDistance || !level.IsEmptyBlock(between) ||
                    !level.IsEmptyBlock(between.Above()))
                    continue;
                for (int y = 0; y < ShelfHeight; y++)
                    if (level.GetBlockState(table.Offset(x, y, z)).GetBlock() == Blocks.Bookshelf)
                        count++;
            }

        return count;
    }
}
