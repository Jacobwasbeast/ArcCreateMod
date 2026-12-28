using ArcCreate.Carts;
using ArcCreate.Carts.Couplings;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Vehicles;

namespace ArcCreate.Contraptions.Mounted;

internal sealed class CartLanding
{
    private readonly CartContraptionEntity _entity;
    private readonly Minecart _cart;
    private readonly Minecart _farCart;
    private readonly BlockPos _pos;
    private readonly BlockPos _farPos;

    private CartLanding(CartContraptionEntity entity, Minecart cart, Minecart farCart)
    {
        _entity = entity;
        _cart = cart;
        _farCart = farCart;
        _pos = GetCell(cart);
        _farPos = farCart == null ? _pos : GetCell(farCart);
    }

    internal static CartLanding Find(Minecart passing)
    {
        if (CartContraptionEntity.FindMoving(passing) is not { } entity || entity.GetVehicle() is not Minecart cart ||
            !IsUnloading(cart))
            return null;
        if (entity.FarCartId == null)
            return new CartLanding(entity, cart, null);
        return entity.FindFarCart() is { } farCart && IsUnloading(farCart)
            ? new CartLanding(entity, cart, farCart)
            : null;
    }

    internal void Finish()
    {
        if (_entity.Removed || _entity.GetVehicle() != _cart)
            return;
        Centre(_cart, _pos);
        Centre(_entity, _pos);
        if (_farCart == null)
        {
            BlockState state = _cart.Level.GetBlockState(_pos);
            if (state.GetBlock() is CartAssemblerBlock)
                _entity.Face(CartAssemblerBlock.GetPush(state).ToYRot());
            _cart.EjectPassengers();
        }
        else
        {
            Centre(_farCart, _farPos);
            _entity.Face((float)CartHeading.GetAngle(CartHeading.PositionOf(_farCart) -
                                                     CartHeading.PositionOf(_cart)));
            CartCoupler.Separate(_cart, _farCart);
        }
    }

    internal static void Centre(Entity entity, BlockPos pos) => entity.SetPos(pos.X + 0.5, pos.Y, pos.Z + 0.5);

    private static BlockPos GetCell(Minecart cart) => CartHeading.PositionOf(cart).ToBlockPos();

    private static bool IsUnloading(Minecart cart)
    {
        BlockState state = cart.Level.GetBlockState(GetCell(cart));
        return state.GetBlock() is CartAssemblerBlock &&
               CartAssemblerBlock.GetAction(state, cart).HasFlag(CartAction.Disassemble);
    }
}
