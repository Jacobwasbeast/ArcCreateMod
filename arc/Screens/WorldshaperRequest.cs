using ArcCreate.Equipment.Worldshaping;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Screens;

internal sealed record WorldshaperRequest(InteractionHand Hand, string Title, ItemInstance Material,
    ShaperSettings Settings);
