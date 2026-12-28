using ArcCreate.Arms;
using ArcCreate.Belts;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Controls;
using ArcCreate.Decoration.Displays;
using ArcCreate.Fluids.Pipes;
using ArcCreate.Generators.Wheels;
using ArcCreate.Logistics.Filters;
using ArcCreate.Ponder.Playback;
using ArcCreate.Redstone.DisplayLinks;
using ArcCreate.Trains.Signals;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Ponder.Building;

internal sealed class MachineSteps
{
    private const string HeldTag = "HeldItem";
    private const string StrengthTag = "RedstoneStrength";
    private const string TextTag = "CustomText";
    private const string TextIndexTag = "CustomTextIndex";
    private const string FirstTag = "FrequencyFirst";
    private const string SecondTag = "FrequencyLast";
    private const string TrainTag = "TrainPresent";
    private const string LeverTag = "State";

    private readonly SceneBuilder _scene;

    internal MachineSteps(SceneBuilder scene)
    {
        _scene = scene;
    }

    internal void RotateBearing(BlockPos pos, float degrees, int ticks) => Pose(pos, degrees, ticks);

    internal void MovePulley(BlockPos pos, float blocks, int ticks) => Pose(pos, blocks, ticks);

    internal void MoveDeployer(BlockPos pos, float blocks, int ticks) => Pose(pos, blocks, ticks);

    internal void AnimateBogey(BlockPos pos, float blocks, int ticks) => Pose(pos, blocks, ticks + 1);

    internal void PropagatePipeChange(BlockPos pos)
    {
        _scene.World.ModifyBlockEntity<PumpBlockEntity>(pos, pump => pump.Repressurize());
    }

    internal void SetFilter(BlockPos pos, ItemInstance item, Direction side = null)
    {
        SetFilter(Selection.At(pos), item, side);
    }

    internal void SetFilter(Selection selection, ItemInstance item, Direction side = null)
    {
        _scene.World.ModifyBlockEntity<BlockEntity>(selection, entity =>
        {
            if (entity is IFiltered filtered)
                filtered.FindFilter(side).Set(item);
        });
    }

    internal void Hold(BlockPos pos, ItemInstance item) => Hold(Selection.At(pos), item);

    internal void Hold(Selection selection, ItemInstance item)
    {
        _scene.World.ModifyBlockEntityTag(selection, tag => PutItem(tag, HeldTag, item));
    }

    internal void InstructArm(BlockPos pos, ArmPhase phase, ItemInstance held, int target)
    {
        _scene.World.ModifyBlockEntity<ArmBlockEntity>(pos, arm => arm.Instruct(phase, held, target));
    }

    internal void CoverWheel(BlockPos pos, ItemInstance planks)
    {
        WheelWood wood = WheelWood.Find(Block.ByItem(planks.GetItem()));
        _scene.World.ModifyBlockEntity<WaterWheelBlockEntity>(pos, wheel => wheel.TryCover(wood));
    }

    internal void EncaseBelt(BlockPos pos, BeltCasing casing, bool showsParticles)
    {
        _scene.World.ModifyBlock(pos, state => BeltBlock.WithCasing(state, casing), showsParticles);
    }

    internal void DyeBelt(Selection selection, DyeColor color)
    {
        _scene.World.ModifyBlockEntity<BeltBlockEntity>(selection, belt => belt.Dye(color));
    }

    internal void SetTubeStrength(BlockPos pos, int strength) => SetTubeStrength(Selection.At(pos), strength);

    internal void SetTubeStrength(Selection selection, int strength)
    {
        _scene.World.ModifyBlockEntityTag(selection, tag => tag.PutInt(StrengthTag, strength));
    }

    internal void SetTubeText(BlockPos pos, string text, int index)
    {
        _scene.World.ModifyBlockEntityTag(pos, tag =>
        {
            tag.PutString(TextTag, text);
            tag.PutInt(TextIndexTag, index);
        });
    }

    internal void SetLever(BlockPos pos, int strength) => SetLever(Selection.At(pos), strength);

    internal void SetLever(Selection selection, int strength)
    {
        _scene.World.ModifyBlockEntityTag(selection, tag => tag.PutInt(LeverTag, strength));
    }

    internal void TuneLink(Selection selection, bool isFirst, ItemInstance item)
    {
        _scene.World.ModifyBlockEntityTag(selection, tag => PutItem(tag, isFirst ? FirstTag : SecondTag, item));
    }

    internal void AnimateTrainStation(BlockPos pos, bool hasTrain)
    {
        _scene.World.ModifyBlockEntityTag(pos, tag => tag.PutBoolean(TrainTag, hasTrain));
    }

    internal void ChangeSignalState(BlockPos pos, SignalState state)
    {
        _scene.World.ModifyBlockEntityTag(pos, tag => tag.PutByte(LeverTag, (byte)state));
    }

    internal void ToggleControls(BlockPos pos) => _scene.World.CycleProperty(pos, "open");

    internal void SwitchActors(BlockPos pos, bool isOff)
    {
        _scene.World.ModifyBlockEntityTag(pos, tag => ControlsBlockEntity.SetOff(tag, isOff));
    }

    internal void Roll(BlockPos pos, float speed)
    {
        _scene.World.ModifyShown<BlockEntity>(pos, entity =>
        {
            if (entity is IRollingBlock rolling)
                rolling.RollSpeed = speed;
        });
    }

    internal void SetDisplayBoardText(BlockPos pos, int line, string text)
    {
        _scene.World.ModifyBlockEntity<DisplayBoardBlockEntity>(pos, board =>
            board.FindController()?.Lines[line].ShowLabel(text));
        ShareBoards();
    }

    internal void DyeDisplayBoard(BlockPos pos, int line, DyeColor color)
    {
        _scene.World.ModifyBlockEntity<DisplayBoardBlockEntity>(pos, board =>
            board.FindController()?.Dye(line, color));
        ShareBoards();
    }

    internal void FlashDisplayLink(BlockPos pos)
    {
        _scene.World.ModifyShown<DisplayLinkBlockEntity>(pos, link => link.Glow.Flash());
    }

    private static void PutItem(CompoundTag tag, string name, ItemInstance item)
    {
        if (item.IsEmpty())
            tag.Remove(name);
        else
            tag.Put(name, item.Save(new CompoundTag()));
    }

    private void ShareBoards()
    {
        _scene.World.ModifyBlockEntity<DisplayBoardBlockEntity>(_scene.Select.Everywhere(), _ => { });
    }

    private void Pose(BlockPos pos, float change, int ticks) => _scene.Add(new PoseStep(pos, change, ticks));
}
