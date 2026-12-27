using ArcCreate.Fans.Treatments;

namespace ArcCreate.Fans;

internal interface IAirTarget
{
    void Treat(AirTreatment treatment);
}
