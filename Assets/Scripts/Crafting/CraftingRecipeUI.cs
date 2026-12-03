using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CraftingRecipeUI : MonoBehaviour
{
    [SerializeField] private Transform _ingredients;
    [SerializeField] private CraftingIngredientUI _ingredientPrefab;
    [SerializeField] private Image _resultIcon;
    [SerializeField] private TMP_Text _resultAmount;
    [SerializeField] private Button _craftButton;

    private CraftingRecipe _recipe;
    private CraftingPanelUI _panel;

    public void Initialize(CraftingRecipe recipe, CraftingPanelUI panel)
    {
        _recipe = recipe;
        _panel = panel;
        if (recipe.Ingredients != null)
        {
            foreach (CraftingRecipe.Ingredient ingredient in recipe.Ingredients)
            {
                CraftingIngredientUI slot = Instantiate(_ingredientPrefab, _ingredients);
                slot.Initialize(ingredient);
            }
        }
        _resultIcon.sprite = recipe.Result != null ? recipe.Result.Icon : null;
        _resultIcon.enabled = _resultIcon.sprite != null;
        _resultIcon.preserveAspect = true;
        _resultAmount.text = "x" + recipe.ResultAmount;
        _craftButton.onClick.AddListener(Craft);
        _craftButton.interactable = false;
    }

    public void Refresh(PlayerCrafting player)
    {
        _craftButton.interactable = player != null && player.AcceptLocalInput
            && player.CanCraft(_recipe);
    }

    private void Craft() => _panel.Craft(_recipe);

    private void OnDestroy()
    {
        if (_craftButton != null) _craftButton.onClick.RemoveListener(Craft);
    }
}
