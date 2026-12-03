using UnityEngine;

[RequireComponent(typeof(Inventory), typeof(PlayerMovement))]
public class PlayerInventoryInitializer : MonoBehaviour
{
    [SerializeField] private InventoryUI _inventoryPrefab;

    private InventoryUI _inventoryUI;

    private void Start()
    {
        Canvas canvas = FindObjectOfType<Canvas>();

        if (canvas == null || _inventoryPrefab == null)
        {
            Debug.LogError("Inventory Canvas or Prefab not found", this);
            return;
        }

        _inventoryUI = Instantiate(
            _inventoryPrefab,
            canvas.transform
        );

        _inventoryUI.name = $"Inventory_{gameObject.name}";

        _inventoryUI.Initialize(
            GetComponent<Inventory>(),
            GetComponent<PlayerMovement>()
        );
    }

    private void OnDestroy()
    {
        if (_inventoryUI != null)
            Destroy(_inventoryUI.gameObject);
    }
}