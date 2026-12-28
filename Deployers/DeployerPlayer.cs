using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Attributes;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Entities.Mobs.Animals;
using ConsolesForever.Entities.Mobs.Villagers;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Network.Connection;
using ConsolesForever.Server.Levels;
using ConsolesForever.Server.Network;
using ConsolesForever.Server.Players;
using ConsolesForever.Stats;

namespace ArcCreate.Deployers;

internal sealed class DeployerPlayer : ServerPlayer
{
    private const string DefaultName = "Deployer";
    private const float Upwards = -90.0f;
    private const int Rested = 1 << 20;
    private static readonly Dictionary<Level, DeployerPlayer> s_players = new();
    private Dictionary<AttributeId, AttributeModifier> _modifiers;

    private DeployerPlayer(ServerLevel level) : base(level.Server, level, DefaultName,
        new ServerPlayerGameMode(level, null))
    {
        GameMode.GameType = GameType.Survival;
        var connection = (Connection)RuntimeHelpers.GetUninitializedObject(typeof(Connection));
        connection.Quitting = true;
        var listener =
            (ServerGamePacketListenerImpl)RuntimeHelpers.GetUninitializedObject(typeof(ServerGamePacketListenerImpl));
        listener.Player = this;
        listener.Server = level.Server;
        listener.Connection = connection;
        Connection = listener;
    }

    internal static DeployerPlayer For(Level level)
    {
        if (s_players.TryGetValue(level, out DeployerPlayer player))
            return player;
        player = new DeployerPlayer((ServerLevel)level);
        s_players.Add(level, player);
        return player;
    }

    internal static void Forget(Level level) => s_players.Remove(level);

    internal static void Clear() => s_players.Clear();

    internal void Take(DeployerHand hand, Vec3 at, Direction facing, Direction front)
    {
        SetUUID(hand.Owner.Length == 0 ? DefaultName : hand.Owner);
        XRot = facing.StepY * Upwards;
        YRot = front.ToYRot();
        SetPos(at.X, at.Y, at.Z);
        AttackStrengthTicker = Rested;
        SetItemInHand(InteractionHand.MainHand, hand.Held);
        hand.Held = ItemInstance.Empty;
        _modifiers = GetMainHandItem().GetAttributeModifiers(EquipmentSlot.Mainhand);
        Attributes.AddAttributeModifiers(_modifiers);
    }

    internal void Return(DeployerHand hand)
    {
        Attributes.RemoveAttributeModifiers(_modifiers);
        ItemInstance held = GetMainHandItem();
        hand.Held = held.IsEmpty() ? ItemInstance.Empty : held;
        SetItemInHand(InteractionHand.MainHand, ItemInstance.Empty);
        for (uint slot = 0; slot < Inventory.GetContainerSize(); slot++)
        {
            ItemInstance stack = Inventory.GetItem(slot);
            if (stack.IsEmpty())
                continue;
            hand.Extra.Add(stack);
            Inventory.SetItem(slot, ItemInstance.Empty);
        }
    }

    internal void UseTool(ItemInstance tool, HitResult hit)
    {
        SetUUID(DefaultName);
        SetItemInHand(InteractionHand.MainHand, tool);
        BlockPos pos = hit.AsBlockPos;
        tool.UseOn(this, Level, pos, InteractionHand.MainHand, hit.Direction, (float)(hit.Location.X - pos.X),
            (float)(hit.Location.Y - pos.Y), (float)(hit.Location.Z - pos.Z), false);
        SetItemInHand(InteractionHand.MainHand, ItemInstance.Empty);
    }

    internal void Keep(List<ItemInstance> stacks)
    {
        foreach (ItemInstance stack in stacks)
            Inventory.PlaceItemBackInInventory(Level, stack);
    }

    public override float GetEyeHeight() => 0.0f;

    public override bool Hurt(DamageSource source, float damage) => false;

    public override void AddEffect(MobEffectInstance effectInstance, Entity source)
    {
    }

    public override bool StartRiding(Entity vehicle) => false;

    public override uint StartSleepInBed(BlockPos position, bool testOnly) => 1;

    public override Entity ChangeDimension(int dimension) => null;

    public override void TeleportTo(double x, double y, double z)
    {
    }

    public override void AwardStat(Stat stat, byte[] parameters)
    {
    }

    public override void DisplayClientMessage(string message, bool force)
    {
    }

    public override int OpenContainer(IContainer container) => 0;

    public override int OpenTrading(IMerchant merchant, string name, int entityId) => 0;

    public override int OpenHorseInventory(AbstractHorse horse, IContainer container) => 0;

    public override int StartBlockInteraction(IInteractionObject interaction) => 0;

    public override void OpenTextEdit(SignBlockEntity sign)
    {
    }

    public override void OpenItemInstanceGui(ItemInstance item, InteractionHand hand)
    {
    }
}
