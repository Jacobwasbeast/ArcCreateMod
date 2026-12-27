using System;
using Arc.Api.BlockEntities;
using Arc.Api.Util;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;

namespace ArcCreate.Redstone.Controllers;

public sealed class LecternControllerBlockEntity : BlockEntity, ITickable, IBlockEntityClientSerializable
{
    private const string ControllerTag = "Controller";
    private const string UserTag = "User";
    private const double ReachShare = 0.4;
    private const double SurvivalReach = 4.5;
    private const double CreativeReach = 5.0;
    private const float SoundRange = 16.0f;

    private bool _isJustLeft;

    internal static event Action<LecternControllerBlockEntity> UserChanged;

    internal ItemInstance Controller { get; private set; } = new(CreateControllers.Controller);
    internal string User { get; private set; } = "";
    internal bool HasUser => User.Length != 0;

    public override ulong GetType() => CreateControllers.LecternType.GetGameType();

    internal static bool IsInRange(Player player, BlockPos pos)
    {
        double reach = ReachShare * (player.Abilities.Instabuild ? CreativeReach : SurvivalReach);
        return pos.DistSqr(player.X - 0.5, player.Y + player.GetEyeHeight() - 0.5, player.Z - 0.5) < reach * reach;
    }

    internal bool IsUsedBy(Player player) => HasUser && User == player.GetUUID();

    internal void StartUsing(Player player)
    {
        if (_isJustLeft || HasUser || LecternUsers.IsUsing(player.GetUUID(), this) || !IsInRange(player, Pos))
            return;
        User = player.GetUUID();
        LecternUsers.Set(User, this);
        this.Sync();
    }

    internal void StopUsing()
    {
        if (!HasUser)
            return;
        LecternUsers.Remove(User, this);
        User = "";
        _isJustLeft = true;
        this.Sync();
    }

    internal void Put(ItemInstance controller)
    {
        Controller = controller;
        Level.PlaySound(null, Pos, SoundEvents.BookPut, SoundSource.Blocks, 1.0f, 1.0f, SoundRange);
        Level.BlockEntityChanged(Pos, this);
        this.Sync();
    }

    internal void Swap(Player player, InteractionHand hand)
    {
        StopUsing();
        ItemInstance taken = Controller;
        Put(player.GetItemInHand(hand));
        player.SetItemInHand(hand, taken);
    }

    internal void DropController(BlockState state)
    {
        StopUsing();
        Direction facing = state.GetValue(LecternBlock.Facing());
        var dropped = new ItemEntity(Level, Pos.X + 0.5 + 0.25 * facing.StepX, Pos.Y + 1,
            Pos.Z + 0.5 + 0.25 * facing.StepZ, Controller.Copy());
        dropped.SetDefaultPickUpDelay();
        Level.AddEntity(dropped);
    }

    public override void Tick()
    {
        if (Level.IsClientSide)
            return;
        _isJustLeft = false;
        if (HasUser && (Level.GetPlayerByUUID(User) is not { } player || !player.IsAlive() || !IsInRange(player, Pos)))
            StopUsing();
    }

    public override void SetRemoved()
    {
        Unload();
        base.SetRemoved();
    }

    internal void Unload()
    {
        if (HasUser && !Level.IsClientSide)
            LecternUsers.Remove(User, this);
    }

    public override BlockEntity Clone()
    {
        var copy = new LecternControllerBlockEntity { Controller = Controller.Copy() };
        Clone(copy);
        return copy;
    }

    public void FromClientTag(CompoundTag tag)
    {
        Controller = new ItemInstance(tag.GetCompound(ControllerTag));
        string user = tag.GetString(UserTag);
        if (User == user)
            return;
        User = user;
        UserChanged?.Invoke(this);
    }

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        tag.Put(ControllerTag, Controller.Save(new CompoundTag()));
        tag.PutString(UserTag, User);
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Controller = new ItemInstance(tag.GetCompound(ControllerTag));
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        tag.Put(ControllerTag, Controller.Save(new CompoundTag()));
        return base.Save(tag);
    }
}
