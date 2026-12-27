using Arc.Api.BlockEntities;
using Arc.Api.Util;
using ArcCreate.Advancements;
using ArcCreate.Carts;
using ArcCreate.Carts.Couplings;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Logistics.Filters;
using ArcCreate.Rails;
using ArcCreate.Settings;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Vehicles;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Mounted;

public sealed class CartAssemblerBlockEntity : BlockEntity, IAssembler, ITickable, INumbered
{
    private const int Cooldown = 8;
    private const int IconRow = 1;
    private const float SlotHeight = 7.0f;
    private const float SlotDepth = 17.5f;
    private const double SlowestAccelerated = 1.0 / 128.0;

    private static readonly NumberRange s_turnings = new("create.contraptions.cart_movement_mode",
        new NumberOption("create.contraptions.cart_movement_mode.rotate", 12, IconRow),
        new NumberOption("create.contraptions.cart_movement_mode.rotate_paused", 13, IconRow),
        new NumberOption("create.contraptions.cart_movement_mode.rotation_locked", 14, IconRow));

    private readonly NumberSetting _turning = new(s_turnings, 0);
    private int _untilReady;
    private Minecart _queued;
    private CartLanding _landing;

    internal AssemblyException Error { get; private set; }
    AssemblyException IAssembler.Error => Error;

    NumberSetting INumbered.Number => _turning;

    bool INumbered.NeedsWrench => false;

    public override ulong GetType() => CreateMounted.AssemblerType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new CartAssemblerBlockEntity();
        Clone(copy);
        copy._turning.Set(_turning.Value);
        return copy;
    }

    internal void Queue(Minecart cart)
    {
        _queued ??= cart;
        _landing ??= CartLanding.Find(cart);
    }

    public override void Tick()
    {
        if (_untilReady > 0)
            _untilReady--;
        Minecart cart = _queued;
        CartLanding landing = _landing;
        _queued = null;
        _landing = null;
        BlockState state = Level.GetBlockState(Pos);
        if (cart == null || cart.Removed || _untilReady > 0 || state.GetBlock() is not CartAssemblerBlock)
            return;
        _untilReady = Cooldown;
        CartAction action = CartAssemblerBlock.GetAction(state, cart);
        if (action.HasFlag(CartAction.Assemble))
            Assemble(state, cart);
        if (action.HasFlag(CartAction.Disassemble))
            Disassemble(cart, landing);
        if (action.HasFlag(CartAction.Accelerate))
            Accelerate(state, cart);
        if (action.HasFlag(CartAction.Push))
            Push(cart, CartAssemblerBlock.GetPush(state));
        if (action.HasFlag(CartAction.Brake))
            StraightRails.Brake(Pos, cart);
    }

    private void Assemble(BlockState state, Minecart cart)
    {
        if (cart.IsVehicle())
            return;
        CartContraption contraption;
        try
        {
            contraption = CartContraption.Assemble(Level, Pos, (CartTurning)_turning.Value);
        }
        catch (AssemblyException error)
        {
            Error = error;
            this.Sync();
            return;
        }

        if (contraption == null)
            return;
        Error = null;
        this.Sync();
        Minecart farCart = contraption.FarCart;
        if (farCart != null && !Join(cart, farCart))
            return;
        StructureMover.Take(Level, contraption);
        var entity = new CartContraptionEntity(Level, contraption,
            farCart == null ? CartAssemblerBlock.GetPush(state) : GetSpan(cart, farCart));
        if (farCart != null)
            entity.SpanTo(farCart);
        entity.SetPos(Pos.X + 0.5, Pos.Y, Pos.Z + 0.5);
        Level.AddEntity(entity);
        entity.StartRiding(cart, true);
        SetPush(cart, 0.0, 0.0);
        if (contraption.BreaksBlocks)
            AndesiteAdvancements.ContraptionActors.AwardTo(this);
    }

    private bool Join(Minecart cart, Minecart farCart)
    {
        CartLanding.Centre(cart, Pos);
        CartLanding.Centre(farCart, CartHeading.PositionOf(farCart).ToBlockPos());
        return CartCoupler.Couple(null, cart, farCart, true);
    }

    private static Direction GetSpan(Minecart cart, Minecart farCart)
    {
        Vector3d span = CartHeading.PositionOf(farCart) - CartHeading.PositionOf(cart);
        return Direction.FromYRot(CartHeading.GetAngle(span));
    }

    private void Disassemble(Minecart cart, CartLanding landing)
    {
        if (landing != null)
        {
            landing.Finish();
            SetPush(cart, cart.Xd, cart.Zd);
        }
        else if (CartContraptionEntity.FindMoving(cart) != null)
        {
            _untilReady = 0;
        }
    }

    private void Accelerate(BlockState state, Minecart cart)
    {
        if (new Vector3d(cart.Xd, cart.Yd, cart.Zd).Length <= SlowestAccelerated)
            return;
        Direction towards = cart.GetMotionDirection();
        foreach (Direction side in Direction.Values)
            if (side.Axis == CartAssemblerBlock.GetAxis(state) &&
                Level.GetBlockState(Pos.Relative(side)).IsSolidBlockingCubeAndNotSignalSource())
                towards = side.GetOpposite();
        Push(cart, towards);
    }

    private static void Push(Minecart cart, Direction towards)
    {
        double speed = cart.GetMaxSpeed();
        cart.Xd = towards.StepX * speed;
        cart.Yd = 0.0;
        cart.Zd = towards.StepZ * speed;
    }

    private static void SetPush(Minecart cart, double x, double z)
    {
        if (cart is not MinecartFurnace furnace)
            return;
        furnace.PushX = x;
        furnace.PushZ = z;
    }

    FilterSlot? INumbered.FindNumberSlot(Direction side)
    {
        BlockState state = GetLevel().GetBlockState(Pos);
        if (side.Axis == DirectionAxis.Y || state.GetBlock() is not CartAssemblerBlock ||
            side.Axis == CartAssemblerBlock.GetAxis(state))
            return null;
        return new FilterSlot(side, SlotHeight, SlotDepth, 0.0f);
    }

    void INumbered.OnNumberChanged()
    {
    }

    public void FromClientTag(CompoundTag tag) => LoadState(tag);

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        SaveState(tag);
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        LoadState(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        SaveState(tag);
        return base.Save(tag);
    }

    private void LoadState(CompoundTag tag)
    {
        _turning.Load(tag);
        Error = AssemblyException.Load(tag);
    }

    private void SaveState(CompoundTag tag)
    {
        _turning.Save(tag);
        AssemblyException.Save(tag, Error);
    }
}
