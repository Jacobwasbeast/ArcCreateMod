using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Levels;

namespace ArcCreate.Arms.Points;

internal sealed class CampfirePoint : ArmPoint
{
    internal CampfirePoint(ArmPointType type, Level level, BlockPos pos) : base(type, level, pos)
    {
    }

    internal override int CountRoom(ItemInstance stack)
    {
        return Level.GetBlockEntity(Pos) is CampfireBlockEntity campfire && campfire.CanCook(stack) ? 1 : 0;
    }

    internal override ItemInstance Deposit(ItemInstance stack)
    {
        if (CountRoom(stack) > 0 && Level.GetBlockEntity(Pos) is CampfireBlockEntity campfire)
            campfire.PlaceFood(stack,
                FurnaceRecipes.GetInstance(FurnaceRecipesType.CampfireCooking).GetCookingTime(stack));
        return stack;
    }
}
