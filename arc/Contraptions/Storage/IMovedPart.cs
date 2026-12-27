namespace ArcCreate.Contraptions.Storage;

internal interface IMovedPart
{
    MovedBlock Block { get; }
    bool IsShown { get; }
    bool IsChanged { get; }

    void Write();
}
