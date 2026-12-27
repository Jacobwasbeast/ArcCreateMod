using System;
using System.Collections.Generic;
using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using ConsolesForever.Client.Models;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class TankModel : ContextualBlockModel
{
    private const int NoSide = -1;
    private const int Sides = 6;

    private readonly int[] _sides;
    private readonly JavaModelQuad[] _joined;

    internal TankModel(JavaBakedModel model, JoinedSprite[] sprites) : base(model)
    {
        _sides = new int[model.Quads.Count];
        _joined = new JavaModelQuad[_sides.Length * JoinedSprite.Tiles];
        for (int i = 0; i < _sides.Length; i++)
        {
            JavaModelQuad quad = model.Quads[i];
            _sides[i] = quad.CullFace;
            quad.CullFace = quad.CullFace == quad.Face ? quad.Face : NoSide;
            JoinedSprite sprite = Array.Find(sprites, candidate => candidate.Covers(quad));
            for (int tile = 0; tile < JoinedSprite.Tiles; tile++)
                _joined[i * JoinedSprite.Tiles + tile] = sprite == null ? quad : sprite.Apply(quad, tile);
        }
    }

    protected override void EmitQuads(BlockModelContext context, List<JavaModelQuad> quads)
    {
        var isJoined = new bool[Sides];
        if (BlockEntityRenderData.Get(context.View, context.Pos) is { } controller)
            foreach (Direction side in Direction.Values)
                isJoined[side.Data3D] = controller.Equals(
                    BlockEntityRenderData.Get(context.View, context.Pos.Relative(side)));
        for (int i = 0; i < _sides.Length; i++)
        {
            if (_sides[i] != NoSide && isJoined[_sides[i]] &&
                Direction.From3DDataValue(_sides[i]).Axis != DirectionAxis.Y)
                continue;
            int first = i * JoinedSprite.Tiles;
            quads.Add(_joined[first + GetTile(Direction.From3DDataValue(_joined[first].Face), isJoined)]);
        }
    }

    private static int GetTile(Direction face, bool[] isJoined)
    {
        Direction up = face.Axis == DirectionAxis.Y ? Direction.North : Direction.UP;
        Direction right = face.Axis == DirectionAxis.X ? Direction.South : Direction.West;
        if (face == Direction.UP || face == Direction.South || face == Direction.East)
            right = right.GetOpposite();
        if (face == Direction.Down)
        {
            up = up.GetOpposite();
            right = right.GetOpposite();
        }

        return JoinedSprite.GetTile(isJoined[up.Data3D], isJoined[up.GetOpposite().Data3D],
            isJoined[right.GetOpposite().Data3D], isJoined[right.Data3D]);
    }
}
