using System.Collections.Generic;
using Arc.Api.Client.Event.Lifecycle;
using ArcCreate.Trains.Curves;
using ArcCreate.Trains.Tracks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.Textures;

namespace ArcCreate.Rendering.Tracks;

internal sealed class JointTrackRenderer : BlockEntityRenderer
{
    private static readonly Dictionary<BlockEntity, List<CurveMesh>> s_meshes = new();

    internal static void Register()
    {
        ClientBlockEntityEvents.BlockEntityUnload.Register((entity, level) =>
        {
            if (s_meshes.Remove(entity, out List<CurveMesh> meshes))
                Release(meshes);
        });
    }

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var joint = (JointTrackBlockEntity)blockEntity;
        if (breakProgress >= 0)
            return;
        List<CurveMesh> meshes = FindMeshes(joint);
        if (meshes == null)
            return;
        BindTexture(Textures.BlocksLocation);
        foreach (CurveMesh mesh in meshes)
            mesh.Draw(joint.Level, (float)x, (float)y, (float)z);
    }

    private static List<CurveMesh> FindMeshes(JointTrackBlockEntity joint)
    {
        s_meshes.TryGetValue(joint, out List<CurveMesh> meshes);
        int shown = 0;
        foreach (Curve curve in joint.Curves)
        {
            if (!curve.IsPrimary)
                continue;
            meshes ??= s_meshes[joint] = new List<CurveMesh>();
            if (shown >= meshes.Count || !meshes[shown].Shows(curve))
            {
                Release(meshes);
                foreach (Curve primary in joint.Curves)
                    if (primary.IsPrimary)
                        meshes.Add(new CurveMesh(primary));
                return meshes;
            }

            shown++;
        }

        if (meshes != null && shown == 0)
        {
            Release(meshes);
            s_meshes.Remove(joint);
            return null;
        }

        for (int i = (meshes?.Count ?? 0) - 1; i >= shown; i--)
        {
            meshes[i].Release();
            meshes.RemoveAt(i);
        }

        return meshes;
    }

    private static void Release(List<CurveMesh> meshes)
    {
        foreach (CurveMesh mesh in meshes)
            mesh.Release();
        meshes.Clear();
    }
}
