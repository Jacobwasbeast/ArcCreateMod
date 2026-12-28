using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Networking;
using Arc.Api.Client.Rendering;
using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Chassis;
using ArcCreate.Contraptions.Collisions;
using ArcCreate.Contraptions.Controls;
using ArcCreate.Contraptions.Elevators;
using ArcCreate.Contraptions.Gantries;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Contraptions.Glue;
using ArcCreate.Contraptions.Mounted;
using ArcCreate.Contraptions.Stabilizing;
using ArcCreate.Contraptions.Networking;
using ArcCreate.Rendering.Contraptions.Actors;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcCreate.Rendering.Contraptions;

internal static class ClientContraptions
{
    internal static void Register()
    {
        EntityRendererRegistry.Instance.Register(CreateContraptions.ControlledType,
            (dispatcher, context) => new ContraptionRenderer(dispatcher));
        EntityRendererRegistry.Instance.Register(CreateContraptions.GantryType,
            (dispatcher, context) => new ContraptionRenderer(dispatcher));
        EntityRendererRegistry.Instance.Register(CreateMounted.EntityType,
            (dispatcher, context) => new CartContraptionRenderer(dispatcher));
        EntityRendererRegistry.Instance.Register(CreateStabilizing.EntityType,
            (dispatcher, context) => new StabilizedContraptionRenderer(dispatcher));
        BlockEntityRendererRegistry.Instance.Register(CreateMounted.AssemblerType,
            dispatcher => new NumberedRenderer());
        BlockEntityRendererRegistry.Instance.Register(CreateContraptions.MechanicalBearingType,
            dispatcher => new BearingRenderer(SpinningParts.BearingTop));
        BlockEntityRendererRegistry.Instance.Register(CreateContraptions.WindmillBearingType,
            dispatcher => new BearingRenderer(SpinningParts.WoodenBearingTop));
        BlockEntityRendererRegistry.Instance.Register(CreateContraptions.ClockworkBearingType,
            dispatcher => new BearingRenderer(SpinningParts.BearingTop));
        BlockEntityRendererRegistry.Instance.Register(CreateContraptions.PistonType,
            dispatcher => new PistonRenderer());
        BlockEntityRendererRegistry.Instance.Register(CreateContraptions.RopePulleyType,
            dispatcher => new RopePulleyRenderer());
        BlockEntityRendererRegistry.Instance.Register(CreateElevators.PulleyType,
            dispatcher => new ElevatorPulleyRenderer());
        BlockEntityRendererRegistry.Instance.Register(CreateContraptions.GantryShaftType,
            dispatcher => new GantryShaftRenderer());
        BlockEntityRendererRegistry.Instance.Register(CreateContraptions.GantryCarriageType,
            dispatcher => new GantryCarriageRenderer());
        BlockEntityRendererRegistry.Instance.Register(CreateChassis.LinearType, dispatcher => new NumberedRenderer());
        BlockEntityRendererRegistry.Instance.Register(CreateChassis.RadialType, dispatcher => new NumberedRenderer());
        EntityRendererRegistry.Instance.Register(CreateGlue.EntityType,
            (dispatcher, context) => new HiddenRenderer(dispatcher));
        BlockEntityRendererRegistry.Instance.Register(CreateContraptions.StickerType,
            dispatcher => new StickerRenderer());
        ChassisReachDisplay.Register();
        GlueOutlines.Register();
        ActorPainters.Register();
        ClientControls.Register();
        RidingView.Register();
        var world = new ContraptionWorld();
        MovedBlockAim.Register(world);
        ClientEntityEvents.EntityLoad.Register((entity, level) => world.Add(entity));
        ClientEntityEvents.EntityUnload.Register((entity, level) =>
        {
            world.Remove(entity);
            Forget(entity);
        });
        ClientTickEvents.EndWorldTick.Register(world.Tick);
        ClientPlayConnectionEvents.Disconnect.Register((handler, client) =>
        {
            ContraptionDownloads.Clear();
            ContraptionLevel.ForgetClient();
        });
        ContraptionCollider.SendMotion = SendMotion;
        RegisterReceivers();
    }

    private static void RegisterReceivers()
    {
        ClientPlayNetworking.RegisterGlobalReceiver(ContraptionPackets.Data, (client, handler, buf, sender) =>
        {
            int id = buf.ReadVarInt();
            int part = buf.ReadVarInt();
            int parts = buf.ReadVarInt();
            if (handler.GetEntity(id) is not ContraptionEntity { Contraption: not null })
                ContraptionDownloads.Add(id, part, parts, buf.GetReadableBytes());
        });
        ClientPlayNetworking.RegisterGlobalReceiver(RiderPackets.Channel, (client, handler, buf, sender) =>
        {
            if (handler.GetEntity(buf.ReadVarInt()) is not { } vehicle)
                return;
            for (int left = buf.ReadVarInt(); left > 0; left--)
                if (handler.GetEntity(buf.ReadVarInt()) is { } rider && rider.GetVehicle() != vehicle)
                    rider.StartRiding(vehicle, true);
        });
        Receive(ContraptionPackets.Stall, (entity, buf) =>
        {
            entity.Contraption.IsStalled = buf.ReadBoolean();
            entity.FollowServer(new Vector3d(buf.ReadDouble(), buf.ReadDouble(), buf.ReadDouble()), buf.ReadFloat());
        });
        Receive(ContraptionPackets.Gantry, (entity, buf) =>
            (entity as GantryContraptionEntity)?.FollowServer(buf.ReadDouble(), buf.ReadFloat(), buf.ReadFloat()));
        Receive(ContraptionPackets.Block, (entity, buf) =>
        {
            BlockPos pos = buf.ReadBlockPos();
            BlockState state = Block.StateById(buf.ReadVarInt());
            entity.Contraption.SetState(pos, state);
        });
        Receive(ContraptionPackets.BlockData, (entity, buf) =>
        {
            BlockPos pos = buf.ReadBlockPos();
            if (buf.ReadNbt() is { } data)
                entity.ShowBlockData(pos, data);
        });
        Receive(ElevatorPackets.Floors, (entity, buf) =>
            (entity.Contraption as ElevatorContraption)?.ShowFloors(ElevatorPackets.ReadFloors(buf)));
        Receive(ContraptionPackets.Seats, (entity, buf) => entity.Contraption.Seats.Read(buf));
        Receive(ContraptionPackets.Switches, (entity, buf) => entity.Contraption.Switches.Read(buf));
        Receive(ContraptionPackets.Disassembly, (entity, buf) => entity.CarryTouching(StructureTransform.Read(buf)));
    }

    private static void Receive(Identifier channel, System.Action<ContraptionEntity, PacketByteBuf> apply)
    {
        ClientPlayNetworking.RegisterGlobalReceiver(channel, (client, handler, buf, sender) =>
        {
            if (handler.GetEntity(buf.ReadVarInt()) is not ContraptionEntity entity)
                return;
            if (entity.Contraption == null)
                ContraptionDownloads.Finish(entity);
            if (entity.Contraption != null)
                apply(entity, buf);
        });
    }

    private static void SendMotion(Entity entity, Vector3d motion, float limbSwing)
    {
        if (entity is not LocalPlayer player)
            return;
        PacketByteBuf buf = PacketByteBufs.Create();
        buf.WriteDouble(motion.X);
        buf.WriteDouble(motion.Y);
        buf.WriteDouble(motion.Z);
        buf.WriteFloat(limbSwing);
        ClientPlayNetworking.Send(player.PacketListener, ContraptionPackets.Motion, buf);
    }

    private static void Forget(Entity entity)
    {
        if (entity is not ContraptionEntity contraption)
            return;
        contraption.Picture?.Dispose();
        contraption.Picture = null;
    }
}
