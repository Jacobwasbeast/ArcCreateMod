using System.Collections.Generic;
using Arc.Api.Attachments;
using Arc.Api.Util;
using ArcCreate.Fans.Treatments;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Fans;

internal static class DroppedItemAir
{
    private static AttachmentType<AirProgress> s_type;

    internal static void Register()
    {
        s_type = AttachmentRegistry.Create<AirProgress>(new Identifier(CreateMod.Id, "processing"))
            .Persistent((tag, progress) => progress.Save(tag), AirProgress.Load).Register();
    }

    internal static bool Advance(Level level, ItemEntity dropped, AirTreatment treatment)
    {
        AttachmentHolder attachments = dropped.Attachments();
        AirProgress progress = attachments.Get(s_type);
        if (progress == null || !progress.IsFrom(treatment))
        {
            progress = AirProgress.Start(treatment, dropped.GetItem());
            attachments.Set(s_type, progress);
        }

        if (!progress.Advance())
            return false;
        Finish(level, dropped, treatment);
        return true;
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
            extra.Attachments().Set(s_type, AirProgress.Finished(treatment));
            level.AddEntity(extra);
        }
    }
}
