using System.Collections.Generic;
using Arc.Api.Client.Models;
using ArcCreate.Kinetics;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class CrafterModel : ContextualBlockModel
{
    private const string Model = "block/mechanical_crafter/block";
    private const string Side = "crafter_side";
    private const string Front = "brass_casing";
    private const int SideGrid = 2;
    private const int FrontGrid = 8;

    private readonly JavaModelQuad[][] _joined;

    private CrafterModel(JavaBakedModel model, JoinedSprite side, JoinedSprite front) : base(model)
    {
        _joined = new JavaModelQuad[model.Quads.Count][];
        for (int i = 0; i < _joined.Length; i++)
        {
            JavaModelQuad quad = model.Quads[i];
            _joined[i] = side.Covers(quad) ? Join(quad, side, SideGrid) :
                front.Covers(quad) ? Join(quad, front, FrontGrid) : new[] { quad };
        }
    }

    internal static void Load(ModelLoadingContext context)
    {
        context.ModifyAfterBake((variant, atlas, model) =>
            variant.Id.GetNamespace() == CreateMod.Id && variant.Id.GetPath() == Model && model.Quads.Count != 0
                ? Make(model, atlas)
                : model);
    }

    protected override void EmitQuads(BlockModelContext context, List<JavaModelQuad> quads)
    {
        Direction facing = HorizontalKineticBlock.FacingOf(context.State);
        foreach (JavaModelQuad[] joined in _joined)
        {
            Direction face = Direction.From3DDataValue(joined[0].Face);
            quads.Add(joined.Length == 1 ? joined[0] : joined[GetTile(context, face, facing)]);
        }
    }

    private static CrafterModel Make(JavaBakedModel model, IIconRegister atlas)
    {
        return new CrafterModel(model, new JoinedSprite(atlas, Side, SideGrid),
            new JoinedSprite(atlas, Front, FrontGrid));
    }

    private static JavaModelQuad[] Join(JavaModelQuad quad, JoinedSprite sprite, int grid)
    {
        var tiles = new JavaModelQuad[grid * grid];
        for (int tile = 0; tile < tiles.Length; tile++)
            tiles[tile] = sprite.Apply(quad, tile);
        return tiles;
    }

    private static int GetTile(BlockModelContext context, Direction face, Direction facing)
    {
        bool isReversed = false;
        if (face.Axis == DirectionAxis.Y)
            isReversed = AxisMath.IsPositive(facing) == (face == Direction.Down && facing.Axis == DirectionAxis.Z);
        var joined = new JoinedFace(context, face, isReversed);
        if (face.Axis == facing.Axis)
            return joined.GetFullTile();
        return face.Axis == DirectionAxis.Y && facing.Axis == DirectionAxis.Z
            ? joined.GetHorizontalTile()
            : joined.GetVerticalTile();
    }
}
