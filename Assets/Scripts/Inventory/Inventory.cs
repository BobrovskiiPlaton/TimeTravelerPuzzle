using System;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField, Range(1, 9)] private int _capacity = 5;
    [SerializeField] private ItemData[] _startingItems;

    private ItemData[] _items;
    public int Capacity => _items != null ? _items.Length : Mathf.Clamp(_capacity, 1, 9);
    public int SelectedIndex { get; private set; }
    public ItemData SelectedItem => GetItem(SelectedIndex);
    public bool HasSpace => _items != null && Array.IndexOf(_items, null) >= 0;
    public event Action Changed;

    private void Awake()
    {
        _items = new ItemData[Mathf.Clamp(_capacity, 1, 9)];
        if (_startingItems == null) return;
        for (int i = 0; i < Mathf.Min(_items.Length, _startingItems.Length); i++)
            _items[i] = _startingItems[i];
    }

    public ItemData GetItem(int index)
    {
        return _items != null && index >= 0 && index < _items.Length ? _items[index] : null;
    }

    public bool Select(int index)
    {
        if (index < 0 || index >= Capacity) return false;
        if (index != SelectedIndex)
        {
            SelectedIndex = index;
            Changed?.Invoke();
        }
        return true;
    }

    public bool TryAdd(ItemData item)
    {
        if (item == null || !HasSpace) return false;
        int index = Array.IndexOf(_items, null);
        _items[index] = item;
        Changed?.Invoke();
        return true;
    }

    public bool TryRemove(int index, ItemData expected)
    {
        if (expected == null || GetItem(index) != expected) return false;
        _items[index] = null;
        Changed?.Invoke();
        return true;
    }

    public bool CanCraft(CraftingRecipe recipe) => TryPlanCraft(recipe, out _);

    public bool TryCraft(CraftingRecipe recipe)
    {
        if (!TryPlanCraft(recipe, out ItemData[] planned)) return false;

        // Инвентарь изменяется только после полной проверки рецепта.
        _items = planned;
        Changed?.Invoke();
        return true;
    }

    private bool TryPlanCraft(CraftingRecipe recipe, out ItemData[] planned)
    {
        planned = null;
        if (_items == null || recipe == null || recipe.Result == null
            || recipe.ResultAmount < 1 || recipe.ResultAmount > _items.Length
            || recipe.Ingredients == null || recipe.Ingredients.Length == 0)
            return false;

        ItemData[] candidate = (ItemData[])_items.Clone();
        foreach (CraftingRecipe.Ingredient ingredient in recipe.Ingredients)
        {
            if (ingredient.Item == null || ingredient.Amount < 1
                || ingredient.Amount > candidate.Length) return false;

            for (int i = 0; i < ingredient.Amount; i++)
            {
                int index = Array.IndexOf(candidate, ingredient.Item);
                if (index < 0) return false;
                candidate[index] = null;
            }
        }

        for (int i = 0; i < recipe.ResultAmount; i++)
        {
            int index = Array.IndexOf(candidate, null);
            if (index < 0) return false;
            candidate[index] = recipe.Result;
        }

        planned = candidate;
        return true;
    }

    public bool DestroySelected() => TryRemove(SelectedIndex, SelectedItem);
}
