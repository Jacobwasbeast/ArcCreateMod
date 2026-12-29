using System.Collections.Generic;
using ArcCreate.Decoration.Copycats;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering.Copycats;

internal sealed class CopycatModel : JavaBakedModel
{
    private readonly Dictionary<BlockState, QuadCrop[]> _crops;

    internal CopycatModel(JavaBakedModel plain, Dictionary<BlockState, QuadCrop[]> crops)
    {
        Quads = plain.Quads;
        Particle = plain.Particle;
        Sprite = plain.Sprite;
        AmbientOcclusion = plain.AmbientOcclusion;
        Display = plain.Display;
        _crops = crops;
    }

    public override List<JavaModelQuad> GetBlockQuads(BlockRenderer renderer, BlockState state, BlockPos pos)
    {
        if (state.GetBlock() is not CopycatBlock copycat)
            return Quads;
        LevelSource view = renderer.LevelSource;
        BlockState material = CopycatLooks.GetMaterial(view, pos);
        var parts = new List<JavaBakedModel>();
        BlockPos world = renderer.WorldPos(pos);
        JavaBlockModels.Get(material, world.X, world.Y, world.Z, parts);
        if (parts.Count == 0)
            return new List<JavaModelQuad>();
        List<JavaModelQuad> quads;
        renderer.LevelSource = new CopycatView(view, copycat, state, pos);
        try
        {
            quads = GetQuads(renderer, state, material, pos, parts);
        }
        finally
        {
            renderer.LevelSource = view;
        }

        RemoveHidden(copycat, view, state, material, pos, quads);
        return quads;
    }

    private List<JavaModelQuad> GetQuads(BlockRenderer renderer, BlockState state, BlockState material, BlockPos pos,
        List<JavaBakedModel> parts)
    {
        bool isPanel = state.GetBlock() is CopycatPanelBlock;
        if (isPanel && CopycatMaterials.IsBars(material))
            return GetBars(CopycatPanelBlock.FacingOf(state), parts);
        var quads = new List<JavaModelQuad>();
        bool isWhole = isPanel && CopycatMaterials.IsTrapdoor(material);
        foreach (JavaBakedModel part in parts)
        {
            foreach (JavaModelQuad quad in part.GetBlockQuads(renderer, material, pos))
            {
                if (isWhole)
                {
                    quads.Add(QuadCopy.Make(quad, quad.Sprite));
                    continue;
                }

                foreach (QuadCrop crop in _crops[state])
                    if (crop.Cut(quad) is { } cut)
                        quads.Add(cut);
            }
        }

        return quads;
    }

    private static List<JavaModelQuad> GetBars(Direction facing, List<JavaBakedModel> parts)
    {
        TextureAtlasSprite side = parts[0].Particle;
        TextureAtlasSprite edge = side;
        foreach (JavaBakedModel part in parts)
            foreach (JavaModelQuad quad in part.Quads)
                if (quad.CullFace < 0 && quad.Face == Direction.UP.Data3D)
                    edge = quad.Sprite;
        bool isLying = facing.Axis == DirectionAxis.Y;
        var bars = new List<JavaBakedModel>();
        JavaBlockModels.Get(CreateCopycats.Bars.Face(facing), 0, 0, 0, bars);
        var quads = new List<JavaModelQuad>();
        foreach (JavaBakedModel part in bars)
        {
            foreach (JavaModelQuad quad in part.Quads)
            {
                bool isEdge = quad.CullFace >= 0 &&
                              (isLying || Direction.From3DDataValue(quad.CullFace).Axis == DirectionAxis.Y);
                JavaModelQuad copy = QuadCopy.Make(quad, isEdge ? edge : side);
                copy.AmbientOcclusion = false;
                quads.Add(copy);
            }
        }

        return quads;
    }

    private static void RemoveHidden(CopycatBlock copycat, LevelSource view, BlockState state, BlockState material,
        BlockPos pos, List<JavaModelQuad> quads)
    {
        int hidden = 0;
        foreach (Direction face in Direction.Values)
            if (!copycat.AlwaysDraws(state, face) && IsHidden(copycat, view, state, material, pos, face))
                hidden |= 1 << face.Data3D;
        int kept = 0;
        for (int i = 0; i < quads.Count; i++)
        {
            JavaModelQuad quad = quads[i];
            if (quad.CullFace >= 0 && (hidden & 1 << quad.CullFace) != 0)
                continue;
            quad.CullFace = -1;
            quads[kept++] = quad;
        }

        quads.RemoveRange(kept, quads.Count - kept);
    }

    private static bool IsHidden(CopycatBlock copycat, LevelSource view, BlockState state, BlockState material,
        BlockPos pos, Direction face)
    {
        BlockPos beside = pos.Relative(face);
        BlockState other = view.GetBlockState(beside);
        if (other.GetBlock().IsSolidRender(other))
            return true;
        if (other.GetBlock() is CopycatBlock neighbour && neighbour.Hides(other, state,
                CopycatLooks.GetMaterial(view, beside), material, face.GetOpposite()))
            return true;
        return copycat.CanHide(state, face) && !material.GetBlock().ShouldRenderFace(material, view, pos, face);
    }
}
