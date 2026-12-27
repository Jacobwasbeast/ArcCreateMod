using ArcCreate.Fans.Treatments;

namespace ArcCreate.Fans;

internal interface IAirTarget
{
    bool Treat(AirTreatment treatment);
}
