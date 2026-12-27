using System.Collections.Generic;
using Arc.Api.Attachments;
using Arc.Api.Util;
using ArcCreate.Fans.Treatments;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Fans;

internal sealed class AirProgress
{
    private const string TypeTag = "Type";
    private const string TimeTag = "Time";
    private const int TicksPerStage = 150;
    private const int ItemsPerStage = 16;
    private const int Done = -1;

    private static AttachmentType<AirProgress> s_type;

    private readonly AirTreatment _treatment;
    private int _time;

    private AirProgress(AirTreatment treatment, int time)
    {
        _treatment = treatment;
        _time = time;
    }

    internal static void Register()
    {
        s_type = AttachmentRegistry.Create<AirProgress>(new Identifier(CreateMod.Id, "processing"))
            .Persistent((tag, progress) => progress.Save(tag), Load).Register();
    }

    internal static void Advance(Level level, ItemEntity dropped, AirTreatment treatment)
    {
        AttachmentHolder attachments = dropped.Attachments();
        AirProgress progress = attachments.Get(s_type);
        if (progress == null || progress._treatment != treatment)
        {
            ItemInstance stack = dropped.GetItem();
            int time = treatment.Accepts(stack)
                ? TicksPerStage * ((stack.GetCount() - 1) / ItemsPerStage + 1)
                : Done;
            progress = new AirProgress(treatment, time);
            attachments.Set(s_type, progress);
        }

        if (progress._time == Done || progress._time-- > 0)
            return;
        progress._time = Done;
        Finish(level, dropped, treatment);
    }

    private static void Finish(Level level, ItemEntity dropped, AirTreatment treatment)
    {
        var results = new List<ItemInstance>();
        treatment.Treat(level, dropped.GetItem(), results);
        if (results.Count == 0)
        {
            dropped.Remove();
            return;
        }

        dropped.SetItem(results[0]);
        for (int i = 1; i < results.Count; i++)
        {
            var extra = new ItemEntity(level, dropped.X, dropped.Y, dropped.Z, results[i])
            {
                Xd = dropped.Xd,
                Yd = dropped.Yd,
                Zd = dropped.Zd
            };
            extra.Attachments().Set(s_type, new AirProgress(treatment, Done));
            level.AddEntity(extra);
        }
    }

    private static AirProgress Load(CompoundTag tag)
    {
        AirTreatment treatment = AirTreatments.Find(tag.GetString(TypeTag));
        return new AirProgress(treatment, tag.GetInt(TimeTag));
    }

    private void Save(CompoundTag tag)
    {
        tag.PutString(TypeTag, _treatment?.Name ?? "");
        tag.PutInt(TimeTag, _time);
    }
}
