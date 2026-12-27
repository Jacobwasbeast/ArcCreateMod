using ArcCreate.Contraptions.Geometry;

namespace ArcCreate.Trains.Curves;

internal readonly record struct CurvePoint(Vector3d Position, Vector3d Along, Vector3d Up, Vector3d Across);
