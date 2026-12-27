using ArcCreate.Equipment.Symmetry;
using ConsolesForever.Core;

namespace ArcCreate.Screens;

internal sealed record SymmetryRequest(InteractionHand Hand, string Title, MirrorKind Kind, int Orientation);
