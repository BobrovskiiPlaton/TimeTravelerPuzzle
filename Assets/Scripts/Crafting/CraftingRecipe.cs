using System;
using UnityEngine;

[CreateAssetMenu(menuName = "TimeTraveler/Crafting Recipe", fileName = "Recipe")]
public class CraftingRecipe : ScriptableObject
{
    [Serializable]
    public struct Ingredient
    {
        public ItemData Item;
        [Min(1)] public int Amount;
    }

    public Ingredient[] Ingredients;
    public ItemData Result;
    [Min(1)] public int ResultAmount = 1;
}
