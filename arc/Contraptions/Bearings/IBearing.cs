namespace ArcCreate.Contraptions.Bearings;

internal interface IBearing
{
    bool IsRunning { get; }

    void Toggle();

    void Disassemble();

    float GetAngle(float partialTicks);
}
