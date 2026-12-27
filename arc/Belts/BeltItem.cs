using System;
using System.Collections.Generic;
using Arc.Api.Tags;
using Arc.Api.Util;
using ArcCreate.Fans;
using ArcCreate.Fans.Treatments;
using ArcCreate.Packages;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Belts;

public sealed class BeltItem
{
    private const string StackTag = "Item";
    private const string PositionTag = "Pos";
    private const string LastPositionTag = "PrevPos";
    private const string OffsetTag = "Offset";
    private const string LastOffsetTag = "PrevOffset";
    private const string AngleTag = "Angle";
    private const string SegmentTag = "InSegment";
    private const string SideTag = "InDirection";
    private const string HeldTag = "Locked";
    private const string AirTag = "Air";
    private const int FullTurn = 360;
    private const int Sides = 4;
    private const int QuarterTurn = 90;
    private const int PackageTilt = 10;
    private const int StraightAngle = 180;
    private const float OffsetPerDegree = 1.0f / (FullTurn * 3.0f);
    private const float Straightening = 6.0f;

    private static readonly Tag<Item> s_upright = TagRegistry.Item(new Identifier(CreateMod.Id, "upright_on_belt"));

    internal BeltItem(ItemInstance stack, Random random)
    {
        Stack = stack;
        Angle = PickAngle(stack, random);
        Offset = LastOffset = RestingOffset;
        InsertedFrom = Direction.UP;
    }

    private BeltItem(CompoundTag tag)
    {
        Stack = new ItemInstance(tag.GetCompound(StackTag));
        Position = tag.GetFloat(PositionTag);
        LastPosition = tag.GetFloat(LastPositionTag);
        Offset = tag.GetFloat(OffsetTag);
        LastOffset = tag.GetFloat(LastOffsetTag);
        Angle = tag.GetInt(AngleTag);
        InsertedAt = tag.GetInt(SegmentTag);
        InsertedFrom = Direction.From3DDataValue(tag.GetByte(SideTag));
        IsHeld = tag.GetBoolean(HeldTag);
        if (tag.Contains(AirTag))
            Air = AirProgress.Load(tag.GetCompound(AirTag));
    }

    internal ItemInstance Stack { get; set; }
    internal float Position { get; private set; }
    internal float LastPosition { get; private set; }
    internal float Offset { get; private set; }
    internal float LastOffset { get; private set; }
    internal int Angle { get; private set; }
    internal int InsertedAt { get; private set; }
    internal Direction InsertedFrom { get; private set; }
    internal bool IsHeld { get; set; }
    internal bool IsPinned { get; set; }
    internal bool IsStalled { get; set; }
    internal AirProgress Air { get; set; }

    private float RestingOffset => (Angle - StraightAngle) * OffsetPerDegree;

    internal static bool IsUpright(ItemInstance stack) => s_upright.Contains(stack.GetItem());

    internal static BeltItem Load(CompoundTag tag) => new(tag);

    private static int PickAngle(ItemInstance stack, Random random)
    {
        if (PackageItem.IsPackage(stack))
            return random.NextInt(Sides) * QuarterTurn + random.NextInt(PackageTilt * 2) - PackageTilt;
        return IsUpright(stack) ? StraightAngle : random.NextInt(FullTurn);
    }

    internal BeltItem MakeResult(ItemInstance stack, Random random)
    {
        return new BeltItem(stack, random)
        {
            Position = Position,
            LastPosition = LastPosition,
            LastOffset = LastOffset,
            InsertedAt = InsertedAt,
            InsertedFrom = InsertedFrom,
            Air = Air
        };
    }

    internal BeltItem TakeOver() => TakeOver(Stack.GetCount());

    internal BeltItem TakeOver(int count)
    {
        var taken = (BeltItem)MemberwiseClone();
        taken.Stack = Stack.Split(count);
        if (Stack.IsEmpty())
            Stack = ItemInstance.Empty;
        return taken;
    }

    internal void Place(int segment, Direction side, float position)
    {
        InsertedAt = segment;
        InsertedFrom = side;
        PlaceAt(position);
    }

    internal void PlaceAside(float offset)
    {
        Offset = LastOffset = offset;
    }

    internal void PlaceAt(float position)
    {
        Position = LastPosition = position;
    }

    internal void Turn() => Angle++;

    internal void StopAt(float position) => Position = position;

    internal void Remember()
    {
        LastPosition = Position;
        LastOffset = Offset;
    }

    internal void Move(float distance)
    {
        Position += distance;
        float left = RestingOffset - Offset;
        Offset += Math.Clamp(left * Math.Abs(distance) * Straightening, -Math.Abs(left), Math.Abs(left));
    }

    internal bool Treat(Level level, AirTreatment treatment, List<ItemInstance> results)
    {
        if (Air == null || !Air.IsFrom(treatment))
        {
            Air = AirProgress.Start(treatment, Stack);
            return false;
        }

        if (!Air.Advance())
            return false;
        treatment.Treat(level, Stack, results);
        return true;
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        tag.Put(StackTag, Stack.Save(new CompoundTag()));
        tag.PutFloat(PositionTag, Position);
        tag.PutFloat(LastPositionTag, LastPosition);
        tag.PutFloat(OffsetTag, Offset);
        tag.PutFloat(LastOffsetTag, LastOffset);
        tag.PutInt(AngleTag, Angle);
        tag.PutInt(SegmentTag, InsertedAt);
        tag.PutByte(SideTag, (byte)InsertedFrom.Data3D);
        tag.PutBoolean(HeldTag, IsHeld || IsStalled);
        if (Air != null)
        {
            var air = new CompoundTag();
            Air.Save(air);
            tag.Put(AirTag, air);
        }

        return tag;
    }
}
