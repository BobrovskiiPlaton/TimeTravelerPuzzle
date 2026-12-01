using UnityEngine;

[RequireComponent(typeof(Inventory), typeof(PlayerMovement))]
public class PlayerCrafting : MonoBehaviour
{
    private Inventory _inventory;
    private PlayerMovement _movement;

    public Inventory Inventory => _inventory != null ? _inventory : GetComponent<Inventory>();
    public bool AcceptLocalInput => isActiveAndEnabled &&
        (_movement != null ? _movement : GetComponent<PlayerMovement>()).AcceptLocalInput;

    private void Awake()
    {
        _inventory = GetComponent<Inventory>();
        _movement = GetComponent<PlayerMovement>();
    }

    public bool CanCraft(CraftingRecipe recipe) => Inventory.CanCraft(recipe);
    public bool TryCraft(CraftingRecipe recipe) => Inventory.TryCraft(recipe);

    // Для вызова из Unity UI. Нельзя крафтить за неактивного игрока.
    public void Craft(CraftingRecipe recipe)
    {
        if (AcceptLocalInput) TryCraft(recipe);
    }
}
