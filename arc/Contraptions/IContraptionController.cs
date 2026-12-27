namespace ArcCreate.Contraptions;

internal interface IContraptionController
{
    bool IsAttachedTo(ControlledContraptionEntity entity);

    void Attach(ControlledContraptionEntity entity);

    void OnStalled();
}
