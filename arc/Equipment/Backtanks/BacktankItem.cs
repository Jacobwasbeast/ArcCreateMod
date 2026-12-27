using System;
using ArcCreate.Assemblies;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Combat;
using ConsolesForever.Levels;

namespace ArcCreate.Equipment.Backtanks;

public sealed class BacktankItem : WornItem, IBarredItem
{
    internal const int BarColour = 0xEFEFEF;
    private readonly BlockItem _placer;

    public BacktankItem(ArmorMaterial material, Func<Item> repairedWith, BacktankBlock block)
        : base(material, EquipmentSlot.Chest, repairedWith)
    {
        Block = block;
        _placer = new BlockItem(block);
        block.Worn = this;
        SetMaxDamage(0);
    }

    internal BacktankBlock Block { get; }

    public override bool IsEnchantable(ItemInstance itemInstance) => true;

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        return _placer.UseOn(player, level, pos, hand, direction, hitX, hitY, hitZ, simulate);
    }

    bool IBarredItem.HasBar(ItemInstance stack) => true;

    float IBarredItem.GetBarFill(ItemInstance stack) => AirTank.GetFill(stack);

    int IBarredItem.GetBarColour(ItemInstance stack) => BarColour;
}
