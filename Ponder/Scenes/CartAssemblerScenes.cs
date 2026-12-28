using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;
using ConsolesForever.Entities.Vehicles;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes;

internal static class CartAssemblerScenes
{
    internal static void Anchor(SceneBuilder scene)
    {
        scene.Title("cart_assembler");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ScaleSceneView(0.9f);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);

        var assemblerPos = new BlockPos(2, 1, 2);
        scene.World.SetBlock(assemblerPos, Named.VanillaBlock("rail"), false);
        for (int z = 0; z < 5; z++)
        {
            scene.World.ShowSection(scene.Select.Position(2, 1, z), Direction.Down);
            scene.Idle(2);
        }

        var leverPos = new BlockPos(0, 1, 2);
        Selection toggle = scene.Select.FromTo(assemblerPos, leverPos);

        scene.Idle(10);

        scene.Overlay.ShowControls(Points.CenterOf(assemblerPos), PointFrom.Down, 30)
            .RightClick()
            .WithItem(Named.Item("cart_assembler"));
        scene.Idle(7);
        scene.World.SetBlock(assemblerPos,
            Named.Block("cart_assembler").With("rail_shape", "north_south").With("rail_type", "regular"), true);
        scene.Idle(20);
        scene.World.ShowSection(scene.Select.FromTo(0, 1, 2, 1, 1, 2), Direction.East);
        scene.Idle(20);
        scene.World.ToggleRedstonePower(toggle);
        scene.Effects.IndicateRedstone(leverPos);
        scene.Idle(10);

        scene.Overlay.ShowText(70)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.TopOf(assemblerPos))
            .PlaceNearTarget();
        scene.Idle(80);

        CartElement cart = scene.Special.CreateCart(Points.TopOf(2, 0, 4), 90, MinecartType.Rideable);
        scene.World.ShowSection(scene.Select.Position(assemblerPos.Above()), Direction.Down);
        scene.Idle(10);
        scene.Special.MoveCart(cart, Points.At(0, 0, -2), 20);
        scene.Idle(20);
        SectionElement plank = scene.World.MakeSectionIndependent(scene.Select.Position(assemblerPos.Above()));
        SectionElement anchor =
            scene.World.ShowIndependentSectionImmediately(scene.Select.Position(assemblerPos.East()));
        scene.World.MoveSection(anchor, Points.At(-1, 0, 0), 0);
        scene.Effects.IndicateSuccess(assemblerPos);
        scene.Idle(1);
        scene.World.MoveSection(anchor, Points.At(0, 0, -2), 20);
        scene.World.MoveSection(plank, Points.At(0, 0, -2), 20);
        scene.Special.MoveCart(cart, Points.At(0, 0, -2), 20);
        scene.Idle(20);

        scene.World.ToggleRedstonePower(toggle);
        scene.Idle(10);

        scene.Overlay.ShowText(70)
            .Text()
            .ColorCode(Palette.Red)
            .AttachKeyFrame()
            .PointAt(Points.TopOf(assemblerPos))
            .PlaceNearTarget();
        scene.Idle(80);

        scene.World.RotateSection(anchor, 0, 180, 0, 6);
        scene.World.RotateSection(plank, 0, 180, 0, 6);
        scene.Idle(3);

        scene.World.MoveSection(anchor, Points.At(0, 0, 2), 20);
        scene.World.MoveSection(plank, Points.At(0, 0, 2), 20);
        scene.Special.MoveCart(cart, Points.At(0, 0, 2), 20);
        scene.Idle(21);
        scene.World.MoveSection(anchor, Points.At(0, -2, 0), 0);
        scene.Special.MoveCart(cart, Points.At(0, 0, 2), 20);
        scene.Idle(30);

        scene.World.DestroyBlock(assemblerPos.Above());
        scene.Idle(5);
        scene.World.ReplaceBlocks(scene.Select.FromTo(3, 3, 2, 1, 4, 2), Named.VanillaBlock("oak_planks"), false);
        SectionElement contraption = scene.World.ShowIndependentSection(scene.Select.FromTo(1, 4, 2, 3, 3, 2),
            Direction.Down);
        scene.World.MoveSection(contraption, Points.At(0, -1, 0), 0);
        scene.Idle(10);
        scene.World.ShowSectionAndMerge(scene.Select.Position(3, 3, 1), Direction.South, contraption);

        scene.Idle(15);
        scene.Overlay.ShowOutline(Palette.Green, "glue",
            scene.Select.Position(1, 3,
            2).Add(scene.Select.FromTo(3, 2, 2, 1, 2, 2)).Add(scene.Select.Position(3, 2, 1)), 40);
        scene.Overlay.ShowControls(Points.CenterOf(new BlockPos(3, 2, 2)), PointFrom.Right, 40)
            .WithItem(Named.Item("super_glue"));

        scene.Effects.SuperGlue(new BlockPos(3, 2, 1), Direction.South, true);
        scene.Overlay.ShowText(80)
            .AttachKeyFrame()
            .SharedText("movement_anchors")
            .PointAt(Points.BlockSurface(new BlockPos(1, 3, 2), Direction.North))
            .PlaceNearTarget();
        scene.Idle(80);
        scene.World.ToggleRedstonePower(toggle);
        scene.Effects.IndicateRedstone(leverPos);

        scene.Special.MoveCart(cart, Points.At(0, 0, -2), 20);
        scene.Idle(20);
        scene.World.MoveSection(anchor, Points.At(0, 2, 0), 0);
        scene.Idle(1);
        scene.World.MoveSection(anchor, Points.At(0, 0, -2), 20);
        scene.World.MoveSection(contraption, Points.At(0, 0, -2), 20);
        scene.Special.MoveCart(cart, Points.At(0, 0, -2), 20);
        scene.Idle(25);

        Vector3d cartCenter = Points.CenterOf(assemblerPos.North(2));
        scene.Overlay.ShowControls(cartCenter, PointFrom.Left, 40)
            .RightClick()
            .WithItem(Named.Item("wrench"));
        scene.Idle(7);
        scene.Special.MoveCart(cart, Points.At(0, -100, 4), 0);
        scene.World.MoveSection(anchor, Points.At(0, -100, 4), 0);
        scene.World.MoveSection(contraption, Points.At(0, -100, 4), 0);
        ItemInstance asStack = Named.Item("minecart_contraption");
        SceneActor itemEntity = scene.World.CreateItemEntity(cartCenter, Points.At(0, 0.1, 0), asStack);
        scene.Idle(40);
        scene.Overlay.ShowText(80)
            .AttachKeyFrame()
            .Text()
            .PointAt(cartCenter)
            .PlaceNearTarget();
        scene.Idle(80);
        scene.World.RemoveEntity(itemEntity);

        scene.Overlay.ShowControls(cartCenter + Points.At(0, 0, 4), PointFrom.Down, 20)
            .RightClick()
            .WithItem(asStack);
        scene.Idle(20);
        scene.Special.MoveCart(cart, Points.At(0, 100.5, 0), 0);
        scene.World.MoveSection(anchor, Points.At(0, 100.5, 0), 0);
        scene.World.MoveSection(contraption, Points.At(0, 100.5, 0), 0);
        scene.Idle(1);
        scene.Special.MoveCart(cart, Points.At(0, -0.5, 0), 5);
        scene.World.MoveSection(anchor, Points.At(0, -0.5, 0), 5);
        scene.World.MoveSection(contraption, Points.At(0, -0.5, 0), 5);
    }

    internal static void Modes(SceneBuilder scene)
    {
        scene.Title("cart_assembler_modes");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);

        for (int z = 0; z < 4; z++)
        {
            scene.World.ShowSection(scene.Select.Position(1, 1, z), Direction.Down);
            scene.Idle(2);
        }
        for (int x = 2; x < 5; x++)
        {
            scene.World.ShowSection(scene.Select.Position(x, 1, 3), Direction.Down);
            scene.Idle(2);
        }

        var assemblerPos = new BlockPos(3, 1, 3);
        scene.Idle(5);
        scene.World.SetBlock(assemblerPos,
            Named.Block("cart_assembler").With("rail_shape", "east_west").With("rail_type", "regular"), true);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(3, 1, 1, 3, 1, 2), Direction.South);
        SectionElement contraption = scene.World.ShowIndependentSection(scene.Select.Position(3, 2, 3), Direction.Down);
        scene.Idle(10);
        scene.World.GlueBlockOnto(new BlockPos(2, 2, 3), Direction.East, contraption);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(3, 1, 1, 3, 1, 3));
        scene.Effects.IndicateRedstone(new BlockPos(3, 1, 1));
        scene.Idle(10);

        CartElement cart = scene.Special.CreateCart(Points.TopOf(new BlockPos(4, 0, 3)), 0, MinecartType.Rideable);
        scene.Idle(20);
        scene.Special.MoveCart(cart, Points.At(-1, 0, 0), 10);
        scene.Idle(10);
        SectionElement anchor =
            scene.World.ShowIndependentSectionImmediately(scene.Select.Position(assemblerPos.South()));
        scene.World.MoveSection(anchor, Points.At(0, 0, -1), 0);
        scene.Idle(1);

        scene.World.SetKineticSpeed(scene.Select.Position(2, 2, 3), 32);
        scene.Special.MoveCart(cart, Points.At(-1.5, 0, 0), 15);
        scene.World.MoveSection(anchor, Points.At(-1.5, 0, 0), 15);
        scene.World.MoveSection(contraption, Points.At(-1.5, 0, 0), 15);
        scene.Idle(16);
        scene.Special.RotateCart(cart, -45, 2);
        scene.Special.MoveCart(cart, Points.At(-0.5, 0, -0.5), 8);
        scene.World.MoveSection(anchor, Points.At(-0.5, 0, -0.5), 8);
        scene.World.MoveSection(contraption, Points.At(-0.5, 0, -0.5), 8);
        scene.World.RotateSection(anchor, 0, -90, 0, 12);
        scene.World.RotateSection(contraption, 0, -90, 0, 12);
        scene.Idle(9);
        scene.Special.RotateCart(cart, -45, 2);
        scene.Special.MoveCart(cart, Points.At(0, 0, -1.5), 15);
        scene.World.MoveSection(anchor, Points.At(0, 0, -1.5), 15);
        scene.World.MoveSection(contraption, Points.At(0, 0, -1.5), 15);
        scene.Idle(15);
        scene.World.SetKineticSpeed(scene.Select.Position(2, 2, 3), 0);

        scene.Overlay.ShowText(80)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.At(1.5, 2.5, 0))
            .PlaceNearTarget();
        scene.Idle(90);

        scene.Overlay.ShowText(80)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.TopOf(assemblerPos))
            .PlaceNearTarget();
        scene.Idle(90);

        scene.World.HideIndependentSection(contraption, Direction.UP);
        scene.World.HideIndependentSection(anchor, Direction.UP);
        scene.Special.HideElement(cart, Direction.UP);
        scene.Idle(25);

        Vector3d blockSurface = Points.BlockSurface(assemblerPos, Direction.North) + Points.At(0, -1 / 16.0f,
            -2 / 16.0f);
        scene.Overlay.ShowFilterSlotInput(blockSurface, Direction.North, 60);
        scene.Overlay.ShowControls(blockSurface, PointFrom.Down, 60).RightClick();
        scene.Idle(10);
        scene.Overlay.ShowText(60)
            .PointAt(Points.At(3, 1.5, 3))
            .PlaceNearTarget()
            .SharedText("behaviour_modify_value_panel");
        scene.Idle(70);

        contraption = scene.World.ShowIndependentSection(scene.Select.FromTo(3, 2, 3, 2, 2, 3), Direction.Down);
        cart = scene.Special.CreateCart(Points.TopOf(new BlockPos(4, 0, 3)), 0, MinecartType.Rideable);
        scene.Idle(10);
        scene.Special.MoveCart(cart, Points.At(-1, 0, 0), 10);
        scene.Idle(10);
        anchor = scene.World.ShowIndependentSectionImmediately(scene.Select.Position(assemblerPos.South()));
        scene.World.MoveSection(anchor, Points.At(0, 0, -1), 0);
        scene.Idle(1);

        scene.World.SetKineticSpeed(scene.Select.Position(2, 2, 3), 32);
        scene.Special.MoveCart(cart, Points.At(-1.5, 0, 0), 15);
        scene.World.MoveSection(anchor, Points.At(-1.5, 0, 0), 15);
        scene.World.MoveSection(contraption, Points.At(-1.5, 0, 0), 15);
        scene.Idle(16);
        scene.Special.RotateCart(cart, -45, 2);
        scene.Special.MoveCart(cart, Points.At(-0.5, 0, -0.5), 8);
        scene.World.MoveSection(anchor, Points.At(-0.5, 0, -0.5), 8);
        scene.World.MoveSection(contraption, Points.At(-0.5, 0, -0.5), 8);
        scene.Idle(9);
        scene.Special.RotateCart(cart, -45, 2);
        scene.Special.MoveCart(cart, Points.At(0, 0, -1.5), 15);
        scene.World.MoveSection(anchor, Points.At(0, 0, -1.5), 15);
        scene.World.MoveSection(contraption, Points.At(0, 0, -1.5), 15);
        scene.Idle(15);
        scene.World.SetKineticSpeed(scene.Select.Position(2, 2, 3), 0);

        scene.Overlay.ShowText(80)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.At(0, 2.5, 1.5))
            .PlaceNearTarget();
        scene.Idle(90);
    }

    internal static void Dual(SceneBuilder scene)
    {
        scene.Title("cart_assembler_dual");
        scene.ConfigureBasePlate(0, 0, 6);
        scene.ScaleSceneView(0.9f);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);

        for (int z = 0; z < 5; z++)
        {
            scene.World.ShowSection(scene.Select.Position(1, 1, z), Direction.Down);
            scene.Idle(2);
        }
        for (int x = 2; x < 6; x++)
        {
            scene.World.ShowSection(scene.Select.Position(x, 1, 4), Direction.Down);
            scene.Idle(2);
        }

        var assembler1 = new BlockPos(2, 1, 4);
        var assembler2 = new BlockPos(5, 1, 4);
        Selection chassis = scene.Select.FromTo(5, 2, 4, 2, 2, 4);

        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(2, 1, 3, 2, 1, 2), Direction.South);
        scene.Idle(5);
        CartElement cart = scene.Special.CreateCart(Points.TopOf(assembler1.Below()), 0, MinecartType.Rideable);
        CartElement cart2 = scene.Special.CreateCart(Points.TopOf(assembler2.Below()), 0, MinecartType.Chest);
        scene.Idle(15);
        scene.World.SetBlock(assembler1,
            Named.Block("cart_assembler").With("rail_shape", "east_west").With("rail_type", "controller_rail"), true);
        scene.Idle(5);
        scene.World.SetBlock(assembler2,
            Named.Block("cart_assembler").With("rail_shape", "east_west").With("rail_type", "regular"), true);
        scene.Idle(5);

        SectionElement contraption = scene.World.ShowIndependentSection(chassis, Direction.Down);
        scene.Idle(15);
        scene.Overlay.ShowOutline(Palette.Green, new object(), scene.Select.Position(assembler2), 60);
        scene.Overlay.ShowOutlineWithText(scene.Select.Position(assembler1), 60)
            .ColorCode(Palette.Green)
            .PointAt(Points.BlockSurface(new BlockPos(2, 2, 4), Direction.North))
            .PlaceNearTarget()
            .Text()
            .AttachKeyFrame();
        scene.Idle(70);

        scene.Overlay.ShowText(60)
            .PointAt(Points.BlockSurface(new BlockPos(2, 1, 4), Direction.North))
            .PlaceNearTarget()
            .Text();
        scene.Idle(70);

        scene.Effects.IndicateRedstone(new BlockPos(2, 1, 2));
        scene.World.ToggleRedstonePower(scene.Select.FromTo(2, 1, 2, 2, 1, 4));
        SectionElement anchors = scene.World.ShowIndependentSectionImmediately(scene.Select.FromTo(assembler1.South(),
            assembler2.South()));
        scene.World.MoveSection(anchors, Points.At(0, 0, -1), 0);
        scene.World.ConfigureCenterOfRotation(anchors, Points.CenterOf(new BlockPos(2, 2, 5)));
        scene.World.ConfigureCenterOfRotation(contraption, Points.CenterOf(new BlockPos(2, 2, 4)));
        scene.Idle(5);

        Vector3d m = Points.At(-0.5, 0, 0);
        scene.Special.MoveCart(cart, m, 5);
        scene.Special.MoveCart(cart2, m, 5);
        scene.World.MoveSection(contraption, m, 5);
        scene.World.MoveSection(anchors, m, 5);
        scene.Idle(5);
        scene.Special.RotateCart(cart, -45, 2);
        scene.Special.MoveCart(cart2, Points.At(-0.3, 0, 0), 8);
        m = Points.At(-0.5, 0, -0.5);
        scene.Special.MoveCart(cart, m, 8);
        scene.World.MoveSection(anchors, m, 8);
        scene.World.MoveSection(contraption, m, 8);
        scene.World.RotateSection(anchors, 0, -10, 0, 8);
        scene.World.RotateSection(contraption, 0, -10, 0, 8);
        scene.Idle(8);
        scene.Special.RotateCart(cart, -45, 2);
        scene.Special.MoveCart(cart2, Points.At(-0.4, 0, 0), 5);
        m = Points.At(0, 0, -3.5);
        scene.Special.MoveCart(cart, m, 25);
        scene.World.MoveSection(anchors, m, 25);
        scene.World.MoveSection(contraption, m, 25);
        scene.World.RotateSection(anchors, 0, -33, 0, 10);
        scene.World.RotateSection(contraption, 0, -33, 0, 10);
        scene.Idle(5);
        scene.Special.MoveCart(cart2, Points.At(-0.8, 0, 0), 5);
        scene.Idle(5);
        scene.Special.MoveCart(cart2, Points.At(-1.5, 0, 0), 9);
        scene.World.RotateSection(anchors, 0, -42, 0, 9);
        scene.World.RotateSection(contraption, 0, -42, 0, 9);
        scene.Idle(9);
        m = Points.At(-0.5, 0, -0.5);
        scene.Special.MoveCart(cart2, m, 2);
        scene.Special.RotateCart(cart2, -45, 2);
        scene.World.RotateSection(anchors, 0, -5, 0, 5);
        scene.World.RotateSection(contraption, 0, -5, 0, 5);
        scene.Idle(2);
        scene.Special.MoveCart(cart2, Points.At(0, 0, -0.5), 5);
        scene.Special.RotateCart(cart2, -45, 2);
        scene.Idle(10);

        scene.Overlay.ShowText(70)
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(new BlockPos(1, 1, 3), Direction.West))
            .PlaceNearTarget()
            .Text();
        scene.Idle(80);
    }

    internal static void Rails(SceneBuilder scene)
    {
        scene.Title("cart_assembler_rails");
        scene.ConfigureBasePlate(0, 0, 6);
        scene.ScaleSceneView(0.9f);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);

        for (int x = 0; x < 6; x++)
        {
            scene.World.ShowSection(scene.Select.Position(x, 1, 3), Direction.Down);
            scene.Idle(2);
        }

        var assembler = new BlockPos(3, 1, 3);

        Selection chassis = scene.Select.FromTo(4, 2, 3, 2, 2, 3);

        scene.Idle(5);
        scene.Overlay.ShowText(70)
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(assembler, Direction.Down))
            .PlaceNearTarget()
            .Text();
        scene.Idle(10);
        scene.World.SetBlock(assembler,
            Named.Block("cart_assembler").With("rail_shape", "east_west").With("rail_type", "regular"), true);
        scene.Idle(70);

        CartElement cart = scene.Special.CreateCart(Points.TopOf(assembler.East(2).Below()), 0, MinecartType.Rideable);
        SectionElement anchor = scene.World.ShowIndependentSection(scene.Select.Position(assembler.South()),
            Direction.Down);
        SectionElement contraption =
            scene.World.ShowIndependentSection(scene.Select.Position(assembler.South().Above()), Direction.Down);
        scene.World.MoveSection(contraption, Points.At(2, 0, -1), 0);
        scene.World.MoveSection(anchor, Points.At(2, 0, -1), 0);
        scene.Idle(10);
        scene.World.MoveSection(contraption, Points.At(-2, 0, 0), 10);
        scene.World.MoveSection(anchor, Points.At(-2, 0, 0), 10);
        scene.Special.MoveCart(cart, Points.At(-5, 0, 0), 25);
        scene.Idle(30);
        scene.Special.HideElement(cart, Direction.UP);
        scene.World.HideIndependentSection(contraption, Direction.UP);
        scene.World.MoveSection(anchor, Points.At(0, -3, 0), 0);
        scene.Idle(30);

        scene.Overlay.ShowControls(Points.TopOf(assembler), PointFrom.Down, 50)
            .WithItem(Named.VanillaItem("powered_rail"));
        scene.Idle(7);
        scene.World.SetBlock(assembler,
            Named.Block("cart_assembler").With("rail_shape", "east_west").With("rail_type", "powered_rail"), true);
        scene.Overlay.ShowText(100)
            .AttachKeyFrame()
            .PointAt(Points.TopOf(assembler))
            .PlaceNearTarget()
            .Text();
        scene.Idle(110);

        scene.World.HideIndependentSection(anchor, Direction.Down);
        cart = scene.Special.CreateCart(Points.TopOf(assembler.East(2).Below()), 0, MinecartType.Rideable);
        anchor = scene.World.ShowIndependentSection(scene.Select.Position(assembler.South()), Direction.Down);
        contraption = scene.World.ShowIndependentSection(scene.Select.Position(assembler.South().Above()),
            Direction.Down);
        scene.World.MoveSection(contraption, Points.At(2, 0, -1), 0);
        scene.World.MoveSection(anchor, Points.At(2, 0, -1), 0);
        scene.Idle(10);
        scene.World.MoveSection(contraption, Points.At(-2, 0, 0), 10);
        scene.World.MoveSection(anchor, Points.At(-2, 0, 0), 10);
        scene.Special.MoveCart(cart, Points.At(-2, 0, 0), 10);
        scene.World.ShowSection(scene.Select.FromTo(3, 1, 1, 3, 1, 2), Direction.South);
        scene.Idle(30);

        scene.World.ToggleRedstonePower(scene.Select.FromTo(3, 1, 1, 3, 1, 3));
        scene.Effects.IndicateRedstone(new BlockPos(3, 1, 1));
        scene.Idle(5);

        scene.World.MoveSection(contraption, Points.At(-3, 0, 0), 15);
        scene.World.MoveSection(anchor, Points.At(-3, 0, 0), 15);
        scene.Special.MoveCart(cart, Points.At(-3, 0, 0), 15);

        scene.Idle(30);
        scene.Special.HideElement(cart, Direction.UP);
        scene.World.HideIndependentSection(anchor, Direction.UP);
        scene.World.HideIndependentSection(contraption, Direction.UP);
        scene.Idle(20);

        cart = scene.Special.CreateCart(Points.TopOf(assembler.East(2).Below()), 0, MinecartType.Furnace);
        scene.Idle(10);
        scene.Overlay.ShowText(50)
            .AttachKeyFrame()
            .PointAt(Points.TopOf(assembler.East(2)))
            .PlaceNearTarget()
            .Text();
        scene.Idle(50);
        contraption = scene.World.ShowIndependentSection(chassis, Direction.Down);
        scene.Idle(5);
        scene.World.GlueBlockOnto(assembler.Above(2), Direction.Down, contraption);
        scene.Idle(15);

        scene.Overlay.ShowControls(Points.TopOf(assembler.Above()), PointFrom.Up, 40)
            .WithItem(Named.VanillaItem("charcoal"));
        scene.Idle(7);
        scene.Overlay.ShowText(80)
            .PointAt(Points.BlockSurface(assembler.Above(2), Direction.West))
            .PlaceNearTarget()
            .Text();
        scene.Idle(85);

        ParticleEmitter smoke = EffectSteps.SimpleEmitter(ParticleType.ParticleLargeSmoke, Vector3d.Zero);

        scene.Special.MoveCart(cart, Points.At(-5, 0, 0), 50);
        scene.Idle(20);
        anchor = scene.World.ShowIndependentSectionImmediately(scene.Select.Position(assembler.South()));
        scene.World.MoveSection(anchor, Points.At(0, 0, -1), 0);
        scene.Idle(1);
        scene.World.SetKineticSpeed(scene.Select.Position(2, 2, 3), 32);
        scene.World.MoveSection(contraption, Points.At(-3, 0, 0), 30);
        scene.World.MoveSection(anchor, Points.At(-3, 0, 0), 30);

        Vector3d vec = Points.CenterOf(assembler) + Points.At(0.25, 0.25, -0.5);
        for (int i = 0; i < 7; i++)
        {
            scene.Effects.EmitParticles(vec = vec + Points.At(-0.5, 0, 0), smoke, 2, 1);
            scene.Idle(5);
        }

        scene.World.SetKineticSpeed(scene.Select.Position(2, 2, 3), 0);
    }
}
