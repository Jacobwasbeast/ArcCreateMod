using System.Collections.Generic;
using ArcCreate.Notices;
using ArcCreate.Stock.Networks;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Packs;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcCreate.Stock.Links;

public class LinkedItem : BlockItem
{
    internal const string ProtectedKey = KeyPrefix + "protected";
    internal const string ConnectedKey = KeyPrefix + "connected";
    private const string KeyPrefix = "create.logistically_linked.";
    private const float ClearVolume = 0.75f;
    private const float SoundRange = 16.0f;

    public LinkedItem(Block block) : base(block)
    {
    }

    internal static bool IsTuned(ItemInstance stack) => NetworkTag.Read(stack) != NetworkTag.None;

    public override bool IsFoil(ItemInstance itemInstance) => IsTuned(itemInstance);

    public override bool MayPlace(Level level, BlockPos pos, Direction direction, Player player,
        ItemInstance itemInstance)
    {
        return level.GetBlockEntity(pos) is IStockNode || base.MayPlace(level, pos, direction, player, itemInstance);
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (!player.IsSneaking() && FindNetwork(level, pos, direction, hitX, hitY, hitZ) is { } network)
        {
            if (!simulate && !level.IsClientSide)
                Tune(player, held, network);
            return InteractionResult.Success;
        }

        bool wasTuned = IsTuned(held);
        InteractionResult result = base.UseOn(player, level, pos, hand, direction, hitX, hitY, hitZ, simulate);
        if (result == InteractionResult.Success && !simulate)
            PlayerNotice.Tell(player, wasTuned ? ConnectedKey : KeyPrefix + "new_network_started");
        return result;
    }

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (!IsTuned(held))
            return base.Use(level, player, hand);
        if (level.IsClientSide)
        {
            level.PlayLocalSound(player.X, player.Y, player.Z, SoundEvents.ItemframeRemoveItem, SoundSource.Blocks,
                ClearVolume, 1.0f, false, SoundRange);
        }
        else
        {
            Clear(held);
            PlayerNotice.Tell(player, KeyPrefix + "cleared");
        }

        return new InteractionResultHolder(InteractionResult.Success, held);
    }

    public override void AppendHoverText(ItemInstance itemInstance, Player player, List<HtmlString> lines,
        bool advanced)
    {
        base.AppendHoverText(itemInstance, player, lines, advanced);
        if (!IsTuned(itemInstance))
            return;
        lines.Add(new HtmlString(L10N.GetString(KeyPrefix + "tooltip"), MinecraftColour.HTMLColor6, false, false, 0));
        AppendContents(itemInstance, lines);
        lines.Add(new HtmlString(L10N.GetString(KeyPrefix + "tooltip_clear"), MinecraftColour.HTMLColor7, false, false,
            0));
    }

    protected virtual void Clear(ItemInstance stack) => NetworkTag.Clear(stack);

    protected virtual void AppendContents(ItemInstance stack, List<HtmlString> lines)
    {
    }

    private protected virtual long? FindNetwork(Level level, BlockPos pos, Direction side, float hitX, float hitY,
        float hitZ)
    {
        return (level.GetBlockEntity(pos) as IStockNode)?.FindNetwork(hitX, hitY, hitZ);
    }

    private static void Tune(Player player, ItemInstance held, long network)
    {
        if (!StockNetworks.MayUse(network, player))
        {
            PlayerNotice.Tell(player, ProtectedKey);
            return;
        }

        NetworkTag.Write(held, network);
        PlayerNotice.Tell(player, KeyPrefix + "tuned");
    }
}
