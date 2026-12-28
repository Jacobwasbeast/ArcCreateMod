using System;
using ArcCreate.ChainConveyors;
using ArcCreate.Decoration;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Packages.Ports;

public sealed class FrogportBlock : PortBlock
{
    private const float YawStep = 11.25f;

    private static readonly BoxSet s_boxes = new((0.0, 0.0, 0.0, 16.0, 4.0, 16.0), (2.0, 2.0, 2.0, 14.0, 14.0, 14.0));

    public FrogportBlock() : base(ConsolesForever.Blocks.Material.Metal)
    {
    }

    public override BlockEntity NewBlockEntity(Level level, int data) => CreatePorts.FrogportType.Instantiate();

    public override PistonPushReaction GetPistonPushReaction(BlockState state) => PistonPushReaction.Normal;

    public override bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player) => false;

    public override void SetPlacedBy(Level level, BlockPos pos, BlockState state, LivingEntity placer,
        ItemInstance itemInstance)
    {
        if (placer != null && !level.IsClientSide && level.GetBlockEntity(pos) is FrogportBlockEntity port)
        {
            float yaw = LoopAngle.Of(pos.X + 0.5 - placer.X, pos.Z + 0.5 - placer.Z);
            port.PlacedYaw = MathF.Floor(yaw / YawStep + 0.5f) * YawStep;
            port.MarkChanged();
        }

        base.SetPlacedBy(level, pos, state, placer, itemInstance);
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (!base.Use(level, pos, state, player, hand, direction, hitX, hitY, hitZ, clientSide))
            return false;
        if (level.IsClientSide && level.GetBlockEntity(pos) is FrogportBlockEntity port)
            FrogportEffects.PlayOpen(port);
        return true;
    }

    protected override BoxSet GetBoxes(BlockState state) => s_boxes;
}
