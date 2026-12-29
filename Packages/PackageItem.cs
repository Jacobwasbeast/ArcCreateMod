using System;
using System.Collections.Generic;
using ArcCreate.Machines;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Packs;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcCreate.Packages;

public sealed class PackageItem : Item
{
    private const int LongestDraw = 72000;
    private const float DrawTime = 20.0f;
    private const float WeakestThrow = 0.1f;
    private const float ThrowSpeed = 2.0f;
    private const float ThrowVolume = 0.5f;
    private const float ThrowPitch = 0.5f;
    private const float SoundRange = 16.0f;
    private const double CeilingGap = 0.25;
    private const int NamedContents = 3;

    private readonly string _nameKey;

    internal PackageItem(PackageStyle style)
    {
        Style = style;
        _nameKey = "item.create." + (style.IsRare ? "rare_package" : "package");
        SetMaxStackSize(1);
    }

    internal PackageStyle Style { get; }

    internal static bool IsPackage(ItemInstance stack) => stack.GetItem() is PackageItem;

    public override string GetDescriptionId(ItemInstance itemInstance) => _nameKey;

    public override string GetDescriptionId(int data) => _nameKey;

    public override int GetUseDuration(ItemInstance itemInstance) => LongestDraw;

    public override int GetUseAnimation(ItemInstance itemInstance) => (int)UseAnim.Bow;

    public override bool TestUse(Level level, Player player, InteractionHand hand) => true;

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData)
    {
        if (tooltipData.Player.IsSneaking())
            return StringId.TooltipsOpen;
        return tooltipData.Player.IsUsingItem() ? StringId.TooltipsReleaseBow : StringId.TooltipsThrow;
    }

    public override bool CanFitInsideContainerItems() => false;

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance box = player.GetItemInHand(hand);
        if (player.IsSneaking())
        {
            Unwrap(level, player, hand);
            return new InteractionResultHolder(InteractionResult.Success, player.GetItemInHand(hand));
        }

        player.StartUsingItem(hand);
        return new InteractionResultHolder(InteractionResult.Success, box);
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        if (simulate)
            return InteractionResult.Success;
        if (player.IsSneaking())
        {
            Unwrap(level, player, hand);
            return InteractionResult.Success;
        }

        double radius = Style.Width / 2.0;
        double x = pos.X + hitX;
        double y = pos.Y + hitY - (direction == Direction.Down ? Style.Height + CeilingGap : 0.0);
        double z = pos.Z + hitZ;
        if (direction.Axis != DirectionAxis.Y)
        {
            x += direction.StepX * radius;
            z += direction.StepZ * radius;
        }

        AABB room = AABB.NewTemp(x - radius, y, z - radius, x + radius, y + Style.Height, z + radius);
        if (level.GetEntitiesOfClass(typeof(PackageEntity), room).Count > 0)
            return InteractionResult.Pass;
        ItemInstance box = player.GetItemInHand(hand);
        if (!level.IsClientSide)
            level.AddEntity(new PackageEntity(level, x, y, z, box));
        box.Shrink(1);
        return InteractionResult.Success;
    }

    public override void ReleaseUsing(ItemInstance itemInstance, Level level, LivingEntity entity, int timeLeft)
    {
        if (entity is not Player player)
            return;
        float speed = GetThrow(LongestDraw - timeLeft);
        if (speed < WeakestThrow || level.IsClientSide)
            return;
        level.PlaySound(null, player.X, player.Y, player.Z, SoundEvents.SnowballThrow, SoundSource.Neutral, ThrowVolume,
            ThrowPitch, SoundRange);
        Vec3 look = player.GetLookAngle();
        double motionX = look.X * speed * ThrowSpeed;
        double motionY = look.Y * speed * ThrowSpeed;
        double motionZ = look.Z * speed * ThrowSpeed;
        level.AddEntity(new PackageEntity(level, player.X + motionX, player.Y + player.BbHeight / 2.0 + motionY,
            player.Z + motionZ, itemInstance)
        {
            Xd = motionX,
            Yd = motionY,
            Zd = motionZ,
            ThrownBy = player
        });
        if (!player.Abilities.Instabuild)
            itemInstance.Shrink(1);
    }

    public override void AppendHoverText(ItemInstance itemInstance, Player player, List<HtmlString> lines,
        bool advanced)
    {
        string address = PackageAddress.Read(itemInstance);
        if (address.Length > 0)
            lines.Add(new HtmlString("\u2192 " + address, MinecraftColour.HTMLColor6, false, false, 0));
        int named = 0;
        int skipped = 0;
        foreach (ItemInstance stack in PackageContents.Read(itemInstance))
        {
            if (stack.GetItem() is SpawnEggItem)
                continue;
            if (named == NamedContents)
            {
                skipped++;
                continue;
            }

            named++;
            lines.Add(new HtmlString(stack.GetHoverName() + " x" + stack.GetCount(), MinecraftColour.HTMLColor7, false,
                false, 0));
        }

        if (skipped > 0)
        {
            string more = L10N.GetString("container.shulkerBox.more")
                .Replace("%s", skipped.ToString(), StringComparison.Ordinal);
            lines.Add(new HtmlString(more, MinecraftColour.HTMLColor7, true, false, 0));
        }
    }

    private static float GetThrow(int ticks)
    {
        float drawn = ticks / DrawTime;
        return MathF.Min((drawn * drawn + drawn * 2.0f) / 3.0f, 1.0f);
    }

    private static void Unwrap(Level level, Player player, InteractionHand hand)
    {
        if (level.IsClientSide)
            return;
        ItemInstance box = player.GetItemInHand(hand).Copy();
        ItemInstance left = box.Copy();
        left.Shrink(1);
        player.SetItemInHand(hand, left.IsEmpty() ? ItemInstance.Empty : left);
        Vec3 look = player.GetLookAngle();
        double length = Math.Max(Math.Sqrt(look.X * look.X + look.Z * look.Z), double.Epsilon);
        PackageOpening.Open(level, box, Vec3.NewTemp(player.X + look.X / length, player.Y, player.Z + look.Z / length),
            stack => MachineItems.Give(player, level, stack));
        PackageOpening.PlayPop(level, new BlockPos(player));
        PackageOpening.Scatter(level, box, Vec3.NewTemp(player.X + look.X * 0.5, player.Y + 0.5 + look.Y * 0.5,
            player.Z + look.Z * 0.5));
    }
}
