using ArcCreate.Contraptions.Actors;

namespace ArcCreate.Rendering.Contraptions.Actors;

internal readonly record struct PaintedActor(ActorContext Context, ActorPainter Painter);
