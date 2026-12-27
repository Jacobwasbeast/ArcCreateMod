using System;
using System.Collections.Generic;
using Arc.Api.Recipes;
using ArcCreate.Processing;
using ConsolesForever.Items;
using ConsolesForever.Packs;
using ConsolesForever.Util.Io;

namespace ArcCreate.Crafters;

internal sealed class MechanicalRecipe
{
    private const char Blank = ' ';

    private readonly ItemIngredient[] _ingredients;
    private readonly int _width;
    private readonly int _height;
    private readonly ItemInstance _result;
    private readonly bool _isMirrored;

    private MechanicalRecipe(ItemIngredient[] ingredients, int width, ItemInstance result, bool isMirrored)
    {
        _ingredients = ingredients;
        _width = width;
        _height = ingredients.Length / width;
        _result = result;
        _isMirrored = isMirrored;
    }

    internal static MechanicalRecipe Read(JsonValue json)
    {
        List<JsonValue> pattern = ProcessingRecipe.ReadList(json, "pattern");
        JsonValue keys = JavaData.JsonMember(json, "key") ?? throw new FormatException("Missing key");
        int width = pattern[0].Text.Length;
        if (width == 0)
            throw new FormatException("The pattern is empty");
        var known = new Dictionary<char, ItemIngredient> { { Blank, null } };
        var ingredients = new ItemIngredient[width * pattern.Count];
        for (int i = 0; i < ingredients.Length; i++)
        {
            string row = pattern[i / width].Text;
            if (row.Length != width)
                throw new FormatException("The rows of the pattern differ in length");
            char symbol = row[i % width];
            if (!known.TryGetValue(symbol, out ItemIngredient ingredient))
                known.Add(symbol, ingredient = new ItemIngredient(
                    IngredientRegistry.Resolve(JavaData.JsonMember(keys, symbol.ToString()))));
            ingredients[i] = ingredient;
        }

        return new MechanicalRecipe(ingredients, width,
            ProcessingResult.Read(JavaData.JsonMember(json, "result")).Largest,
            JavaData.JsonBool(json, "accept_mirrored", true));
    }

    internal bool Matches(CraftedPattern pattern)
    {
        return pattern.Width == _width && pattern.Height == _height &&
               (Matches(pattern, false) || _isMirrored && Matches(pattern, true));
    }

    internal ItemInstance Make() => _result.Copy();

    private bool Matches(CraftedPattern pattern, bool mirror)
    {
        for (int i = 0; i < _ingredients.Length; i++)
        {
            int column = i % _width;
            ItemInstance stack = pattern.GetStack(mirror ? _width - 1 - column : column, i / _width);
            if (_ingredients[i] == null ? !stack.IsEmpty() : stack.IsEmpty() || !_ingredients[i].Matches(stack))
                return false;
        }

        return true;
    }
}
