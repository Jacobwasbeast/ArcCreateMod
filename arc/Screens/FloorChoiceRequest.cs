using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Elevators;

namespace ArcCreate.Screens;

internal sealed record FloorChoiceRequest(ContraptionEntity Entity, ElevatorContraption Cabin);
