using System;
using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Kinetics;
using ArcCreate.Ponder.Elements;
using ArcCreate.Ponder.Levels;
using ArcCreate.Ponder.Playback;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcCreate.Ponder.Drawing;

internal sealed class ScenePainter : IDisposable
{
    private const int DepthBuffer = 1;
    private const int ModelView = 0;
    private const int Projection = 1;
    private const int GreaterTest = 4;
    private const int SourceAlpha = 4;
    private const int OneMinusSourceAlpha = 5;
    private const float LeastAlpha = 0.1f;
    private const float LightStep = 16.0f;
    private const int DarkestLight = 5;
    private const double Near = 1000.0;
    private const double Far = 9000.0;
    private const float Middle = -5000.0f;

    private readonly SceneStage _stage;
    private readonly SceneEye _eye;
    private readonly SceneOutlinePainter _outlines = new();
    private readonly CrackPainter _cracks;
    private readonly Dictionary<SectionElement, SectionPicture> _pictures = new();
    private readonly List<SectionElement> _gone = new();

    internal ScenePainter(SceneStage stage)
    {
        _stage = stage;
        _eye = new SceneEye(stage.World.Stage);
        _cracks = new CrackPainter(stage.World);
    }

    public void Dispose()
    {
        foreach (SectionPicture picture in _pictures.Values)
            picture.Dispose();
        _pictures.Clear();
    }

    internal void Draw(MenuPainter painter, float middleX, float middleY, float scale, float partialTicks)
    {
        Update();
        _stage.ShowPoses(partialTicks);
        long before = RotationClock.Set(_stage.Ticks);
        _eye.Begin(_stage.Camera.GetYaw(partialTicks));
        BeginView(painter.Frame, middleX, middleY, scale, partialTicks);
        DrawSections(partialTicks, false);
        DrawEntities(partialTicks);
        DrawSections(partialTicks, true);
        SetLight(SceneLevel.FullLight);
        GlStateManager.DisableLighting();
        _stage.World.Particles.Render(_eye.Entity, partialTicks);
        _outlines.Draw(_stage.Outlines, partialTicks);
        EndView();
        _eye.End();
        RotationClock.Set(before);
    }

    private void Update()
    {
        foreach (SectionElement section in _pictures.Keys)
            if (!_stage.Sections.Contains(section))
                _gone.Add(section);
        foreach (SectionElement section in _gone)
        {
            _pictures[section].Dispose();
            _pictures.Remove(section);
        }

        _gone.Clear();
        foreach (SectionElement section in _stage.Sections)
        {
            if (!_pictures.TryGetValue(section, out SectionPicture picture))
            {
                picture = new SectionPicture();
                _pictures.Add(section, picture);
            }

            picture.Show(section.Selection);
            picture.MarkChanged(_stage.World.Changed);
            picture.Update(_stage.World.Stage);
        }

        _stage.World.Changed.Clear();
    }

    private void BeginView(MenuFrame frame, float middleX, float middleY, float scale, float partialTicks)
    {
        GlStateManager.Clear(DepthBuffer);
        GlStateManager.MatrixMode(Projection);
        GlStateManager.PushMatrix();
        GlStateManager.LoadIdentity();
        GlStateManager.Ortho(0.0, ConsoleUIController.Instance.ScreenWidth,
            ConsoleUIController.Instance.ScreenHeight, 0.0, Near, Far);
        GlStateManager.MatrixMode(ModelView);
        GlStateManager.PushMatrix();
        GlStateManager.LoadIdentity();
        GlStateManager.Translatef(frame.OriginX + middleX * frame.Unit, frame.OriginY + middleY * frame.Unit, Middle);
        SceneCamera camera = _stage.Camera;
        float size = camera.BlockScale * scale * frame.Unit;
        GlStateManager.Rotatef(SceneCamera.Pitch, 1.0f, 0.0f, 0.0f);
        GlStateManager.Rotatef(camera.GetYaw(partialTicks), 0.0f, 1.0f, 0.0f);
        GlStateManager.Scalef(size, -size, size);
        Translate(camera.Shift);
        GlStateManager.EnableDepthTest();
        GlStateManager.DepthMask(true);
        GlStateManager.EnableAlphaTest();
        GlStateManager.EnableRescaleNormal();
        GlStateManager.EnableTexture();
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        Lighting.TurnOn();
    }

    private static void EndView()
    {
        Lighting.TurnOff();
        GlStateManager.DisableRescaleNormal();
        GlStateManager.DisableAlphaTest();
        GlStateManager.DisableDepthTest();
        GlStateManager.EnableBlend();
        GlStateManager.BlendFunc(SourceAlpha, OneMinusSourceAlpha);
        GlStateManager.EnableTexture();
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        GlStateManager.MatrixMode(Projection);
        GlStateManager.PopMatrix();
        GlStateManager.MatrixMode(ModelView);
        GlStateManager.PopMatrix();
    }

    private void DrawSections(float partialTicks, bool isTranslucent)
    {
        for (int i = 0; i < _stage.Sections.Count; i++)
        {
            SectionElement section = _stage.Sections[i];
            if (!section.IsVisible || section.Selection.IsEmpty)
                continue;
            GlStateManager.PushMatrix();
            Place(section, partialTicks);
            float fade = section.GetFade(partialTicks);
            SetLight(fade >= 1.0f
                ? SceneLevel.FullLight
                : DarkestLight + (int)((SceneLevel.FullLight - DarkestLight) * fade));
            DrawSection(_pictures[section], partialTicks, isTranslucent);
            if (!isTranslucent)
                _cracks.Draw(section.Selection);
            GlStateManager.PopMatrix();
        }
    }

    private static void DrawSection(SectionPicture picture, float partialTicks, bool isTranslucent)
    {
        GlStateManager.EnableCull();
        GlStateManager.EnableLighting();
        GlStateManager.AlphaFunc(GreaterTest, LeastAlpha);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        if (isTranslucent)
        {
            GlStateManager.EnableBlend();
            GlStateManager.BlendFunc(SourceAlpha, OneMinusSourceAlpha);
            GlStateManager.DepthMask(false);
        }

        Minecraft.GetInstance().Textures.BindTexture(Textures.BlocksLocation);
        picture.Draw(isTranslucent);
        if (isTranslucent)
        {
            GlStateManager.DepthMask(true);
            GlStateManager.DisableBlend();
        }

        for (int i = 0; i < picture.Entities.Count; i++)
        {
            BlockEntity entity = picture.Entities[i];
            BlockPos pos = entity.GetBlockPos();
            GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
            BlockEntityRenderDispatcher.Instance.Render(entity, pos.X, pos.Y, pos.Z, partialTicks, isTranslucent, 1.0f,
                true);
        }
    }

    private void DrawEntities(float partialTicks)
    {
        SetLight(SceneLevel.FullLight);
        EntityRenderDispatcher dispatcher = Minecraft.GetInstance().EntityRenderDispatcher;
        List<Entity> entities = _stage.World.Entities;
        for (int i = 0; i < entities.Count; i++)
        {
            Entity entity = entities[i];
            GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
            dispatcher.Render(entity, entity.XOld + (entity.X - entity.XOld) * partialTicks,
                entity.YOld + (entity.Y - entity.YOld) * partialTicks,
                entity.ZOld + (entity.Z - entity.ZOld) * partialTicks, entity.YRot, partialTicks, false,
                false, false, false);
        }

        for (int i = 0; i < _stage.Models.Count; i++)
            _stage.Models[i].Draw(partialTicks);
    }

    private void SetLight(int light)
    {
        _stage.World.Stage.Light = light;
        _stage.World.Backstage.Light = light;
        GlStateManager.MultiTexCoord2f(light * LightStep, light * LightStep);
    }

    private static void Place(SectionElement section, float partialTicks)
    {
        Translate(section.Drift * (section.GetFade(partialTicks) - 1.0f) + section.Offset.Get(partialTicks));
        if (section.Turn.IsZero)
            return;
        Vector3d turn = section.Turn.Get(partialTicks);
        Vector3d pivot = section.Pivot;
        Translate(pivot);
        GlStateManager.Rotatef((float)turn.X, 1.0f, 0.0f, 0.0f);
        GlStateManager.Rotatef((float)turn.Y, 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef((float)turn.Z, 0.0f, 0.0f, 1.0f);
        Translate(pivot * -1.0);
        if (section.Anchor is not { } anchor)
            return;
        Translate(anchor);
        GlStateManager.Rotatef((float)-turn.X, 1.0f, 0.0f, 0.0f);
        GlStateManager.Rotatef((float)-turn.Y, 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef((float)-turn.Z, 0.0f, 0.0f, 1.0f);
        Translate(anchor * -1.0);
    }

    private static void Translate(Vector3d offset)
    {
        GlStateManager.Translatef((float)offset.X, (float)offset.Y, (float)offset.Z);
    }
}
