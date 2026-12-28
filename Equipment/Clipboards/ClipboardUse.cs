using System;
using Arc.Api.Event.Player;
using ArcCreate.Equipment.Clipboards.Copying;
using ArcCreate.Notices;
using ArcCreate.Settings;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Equipment.Clipboards;

internal static class ClipboardUse
{
    private const string AddedKey = "create.clipboard.copied_from_clipboard";
    private const string CopiedKey = "create.clipboard.copied_from";
    private const string PastedKey = "create.clipboard.pasted_to";

    internal static Func<Player, BlockPos, bool> IsAttackHeld { get; set; }

    internal static void Register()
    {
        UseBlockCallback.Event.Register((player, level, hand, hit) =>
            Touch(player, level, hand, hit.AsBlockPos, hit.Direction, false));
        AttackBlockCallback.Event.Register(Attack);
    }

    private static InteractionResult Attack(Player player, Level level, InteractionHand hand, BlockPos pos,
        Direction side)
    {
        InteractionResult result = Touch(player, level, hand, pos, side, true);
        bool isRepeated = result == InteractionResult.Success && level.IsClientSide &&
                          IsAttackHeld?.Invoke(player, pos) == true;
        return isRepeated ? InteractionResult.Fail : result;
    }

    private static InteractionResult Touch(Player player, Level level, InteractionHand hand, BlockPos pos,
        Direction side, bool isPasting)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (held.GetItem() is not ClipboardItem || player.IsSneaking() || !SettingRights.MayChange(player) ||
            level.GetBlockEntity(pos) is not { } entity)
            return InteractionResult.Pass;
        if (entity is ClipboardBlockEntity other)
        {
            if (!level.IsClientSide)
                AddEntries(player, held, other);
            return InteractionResult.Success;
        }

        ClipboardContent content = ClipboardContent.Of(held);
        if (isPasting && content?.CopiedValues == null || !CopiedSettings.IsOn(entity, side))
            return InteractionResult.Pass;
        if (level.IsClientSide)
            return InteractionResult.Success;
        var subject = new ItemInstance(level.GetBlockState(pos).GetBlock());
        if (!isPasting)
        {
            Copy(held, content ?? new ClipboardContent(), CopiedSettings.Copy(entity, side));
            PlayerNotice.Tell(player, CopiedKey, subject);
        }
        else if (CopiedSettings.Paste(content.CopiedValues, entity, side, player))
            PlayerNotice.Tell(player, PastedKey, subject);

        return InteractionResult.Success;
    }

    private static void Copy(ItemInstance clipboard, ClipboardContent content, CompoundTag values)
    {
        content.Kind = ClipboardKind.Written;
        content.CopiedValues = values;
        ClipboardContent.Put(clipboard, content);
    }

    private static void AddEntries(Player player, ItemInstance clipboard, ClipboardBlockEntity source)
    {
        ClipboardContent content = ClipboardContent.Of(clipboard) ?? new ClipboardContent();
        if (source.Content != null)
            content.AddMissing(source.Content);
        ClipboardContent.Put(clipboard, content);
        PlayerNotice.Tell(player, AddedKey);
    }
}
