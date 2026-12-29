using System;
using System.Collections.Generic;
using Arc.Api.Client.Models;
using ArcCreate.Logistics.Vaults;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class VaultModel : ContextualBlockModel
{
    private const string Model = "block/item_vault";
    private const string Art = "vault/vault_";

    private static readonly string[] s_faces = { "front", "side", "top", "bottom" };

    private readonly JavaModelQuad[] _regular;
    private readonly JavaModelQuad[] _large;

    private VaultModel(JavaBakedModel model, IIconRegister atlas) : base(model)
    {
        _regular = Join(model, atlas, "_medium");
        _large = Join(model, atlas, "_large");
    }

    internal static void Load(ModelLoadingContext context)
    {
        context.ModifyAfterBake((variant, atlas, model) =>
            variant.Id.GetNamespace() == CreateMod.Id && variant.Id.GetPath() == Model && model.Quads.Count != 0
                ? new VaultModel(model, atlas)
                : model);
    }

    protected override void EmitQuads(BlockModelContext context, List<JavaModelQuad> quads)
    {
        bool[] isJoined = JoinedSides.Find(context);
        JavaModelQuad[] joined = context.State.GetValue(VaultBlock.Large) ? _large : _regular;
        DirectionAxis axis = VaultBlock.AxisOf(context.State);
        for (int first = 0; first < joined.Length; first += JoinedSprite.Tiles)
            quads.Add(joined[first + GetTile(Direction.From3DDataValue(joined[first].Face), axis, isJoined)]);
    }

    private static JavaModelQuad[] Join(JavaBakedModel model, IIconRegister atlas, string size)
    {
        JoinedSprite[] sprites = Array.ConvertAll(s_faces,
            face => new JoinedSprite(atlas, Art + face + "_small", Art + face + size));
        var joined = new JavaModelQuad[model.Quads.Count * JoinedSprite.Tiles];
        for (int i = 0; i < joined.Length; i++)
        {
            JavaModelQuad quad = model.Quads[i / JoinedSprite.Tiles];
            joined[i] = Array.Find(sprites, sprite => sprite.Covers(quad)).Apply(quad, i % JoinedSprite.Tiles);
        }

        return joined;
    }

    private static int GetTile(Direction face, DirectionAxis axis, bool[] isJoined)
    {
        bool isAlongX = axis == DirectionAxis.X;
        if (face.Axis == axis)
            return JoinedSprite.GetTile(isJoined, Direction.UP, GetFrontRight(face));
        if (face.Axis != DirectionAxis.Y)
            return JoinedSprite.GetTile(isJoined, isAlongX ? Direction.East : Direction.North, Direction.Down);
        bool isTop = face == Direction.UP;
        if (isAlongX)
            return JoinedSprite.GetTile(isJoined, isTop ? Direction.East : Direction.West, Direction.South);
        return JoinedSprite.GetTile(isJoined, isTop ? Direction.North : Direction.South, Direction.East);
    }

    private static Direction GetFrontRight(Direction face)
    {
        if (face.Axis == DirectionAxis.X)
            return face == Direction.East ? Direction.North : Direction.South;
        return face == Direction.South ? Direction.East : Direction.West;
    }
}
