using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CraftingIngredientUI : MonoBehaviour
{
    [SerializeField] private Image _icon;
    [SerializeField] private TMP_Text _amount;

    public void Initialize(CraftingRecipe.Ingredient ingredient)
    {
        _icon.sprite = ingredient.Item != null ? ingredient.Item.Icon : null;
        _icon.enabled = _icon.sprite != null;
        _icon.preserveAspect = true;
        _amount.text = "x" + ingredient.Amount;
    }
}
