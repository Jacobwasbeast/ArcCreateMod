using System;
using ArcCreate.Sequencing;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens;

internal sealed class StepScene : PanelScene
{
    private const int TypeRow = 0;
    private const int ValueRow = 1;
    private const int SpeedRow = 2;
    private const int RowCount = 3;

    private readonly StepRequest _request;

    internal StepScene(int pad, UILayer layer, StepRequest request) : base(pad, layer)
    {
        _request = request;
        List.AddSlider(TypeRow, TypeLabel, 0, InstructionType.All.Length - 1,
            Array.IndexOf(InstructionType.All, Step.Type), false);
        AddDetails();
    }

    protected override string Title =>
        L10N.GetString("create.gui.sequenced_gearshift.instruction") + " " + (_request.Index + 1);

    protected override float ListHeight => List.Step(MenuLegacyListKind.Slider) * RowCount;

    private Instruction Step
    {
        get => _request.Sequence.Get(_request.Index);
        set => _request.Sequence.Set(_request.Index, value);
    }

    private string TypeLabel => L10N.GetString(Step.Type.NameKey + ".descriptive");

    private string ValueLabel => L10N.GetString(Step.Type.ValueKey) + ": " + Step.Type.Write(Step.Value);

    private string SpeedLabel => L10N.GetString(Step.Speed.NameKey);

    public override int GetSceneType() => CreateScreens.StepId;

    public override void OnListSlide(int id, int value)
    {
        if (id == TypeRow)
        {
            ChangeType(InstructionType.All[value]);
        }
        else if (id == ValueRow)
        {
            Step = Step with { Value = Step.Type.GetValue(value) };
            List.SetLabel(ValueRow, ValueLabel);
        }
        else
        {
            Step = Step with { Speed = InstructionSpeed.All[value] };
            List.SetLabel(SpeedRow, SpeedLabel);
        }
    }

    private void ChangeType(InstructionType type)
    {
        if (type == Step.Type)
            return;
        Step = Step with { Type = type, Value = type.Start };
        List.SetLabel(TypeRow, TypeLabel);
        List.Items.RemoveRange(ValueRow, List.Items.Count - ValueRow);
        AddDetails();
    }

    private void AddDetails()
    {
        InstructionType type = Step.Type;
        if (type.ValueKey != null)
            List.AddSlider(ValueRow, ValueLabel, 1, type.HighestChoice, type.GetChoice(Step.Value), true);
        if (type.IsTurning)
            List.AddSlider(SpeedRow, SpeedLabel, 0, InstructionSpeed.All.Length - 1,
                Array.IndexOf(InstructionSpeed.All, Step.Speed), false);
    }
}
