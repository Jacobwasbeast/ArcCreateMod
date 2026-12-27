using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Kinetics;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ArcCreate.Ponder.Levels;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Playback;

internal sealed class SceneStage
{
    internal SceneStage(SceneWorld world, SceneCamera camera)
    {
        World = world;
        Camera = camera;
        Base = new SectionElement(Selection.Nothing);
        Sections.Add(Base);
    }

    internal SceneWorld World { get; }
    internal SceneCamera Camera { get; }
    internal SectionElement Base { get; }
    internal List<SectionElement> Sections { get; } = new();
    internal List<ModelElement> Models { get; } = new();
    internal List<WindowElement> Windows { get; } = new();
    internal SceneOutlines Outlines { get; } = new();
    internal long Ticks { get; private set; }

    internal void ShowOutline(object slot, Selection selection, Palette colour)
    {
        if (!selection.IsBox)
        {
            Outlines.Get(slot).ShowCluster(selection, colour);
            return;
        }

        BoundingBox bounds = selection.Bounds;
        Outlines.Get(slot).ShowBox(new Vector3d(bounds.X0, bounds.Y0, bounds.Z0),
            new Vector3d(bounds.X1 + 1, bounds.Y1 + 1, bounds.Z1 + 1), colour);
    }

    internal void Tick(bool isSkipping)
    {
        long before = RotationClock.Set(++Ticks);
        World.Particles.IsMuted = isSkipping;
        Outlines.Tick();
        World.TickEntities();
        World.Particles.Tick();
        Camera.Tick();
        for (int i = 0; i < Sections.Count; i++)
            Sections[i].Tick(this);
        for (int i = 0; i < Models.Count; i++)
            Models[i].Tick(this);
        for (int i = 0; i < Windows.Count; i++)
            Windows[i].Tick(this);
        RotationClock.Set(before);
    }
}
