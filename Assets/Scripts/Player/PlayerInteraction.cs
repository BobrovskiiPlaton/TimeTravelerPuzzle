using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Inventory), typeof(ItemThrower), typeof(PlayerMovement))]
public class PlayerInteraction : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float _interactionRadius = 1.5f;
    [SerializeField] private LayerMask _interactionLayers;
    [SerializeField] private Camera _camera;
    private Inventory _inventory;
    private ItemThrower _thrower;
    private PlayerMovement _movement;
    private static readonly Key[] SlotKeys = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4,
        Key.Digit5, Key.Digit6, Key.Digit7, Key.Digit8, Key.Digit9 };

    private void Awake()
    {
        _inventory = GetComponent<Inventory>();
        _thrower = GetComponent<ItemThrower>();
        _movement = GetComponent<PlayerMovement>();
        if (_camera == null) _camera = Camera.main;
    }

    private void Update()
    {
        if (!_movement.AcceptLocalInput) { _thrower.CancelAim(); return; }
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            for (int i = 0; i < _inventory.Capacity; i++)
                if (keyboard[SlotKeys[i]].wasPressedThisFrame) _inventory.Select(i);
            if (keyboard.fKey.wasPressedThisFrame) Interact();
            if (keyboard.deleteKey.wasPressedThisFrame) _inventory.DestroySelected();
        }
        Mouse mouse = Mouse.current;
        if (mouse == null || _camera == null) { _thrower.CancelAim(); return; }
        Ray ray = _camera.ScreenPointToRay(mouse.position.ReadValue());
        Plane plane = new Plane(Vector3.forward, transform.position);
        if (!plane.Raycast(ray, out float distance)) { _thrower.CancelAim(); return; }
        Vector2 cursor = ray.GetPoint(distance);
        if (mouse.rightButton.wasPressedThisFrame) _thrower.BeginAim();
        if (mouse.rightButton.wasReleasedThisFrame) _thrower.Release(cursor);
        else if (mouse.rightButton.isPressed && _thrower.IsAiming) _thrower.UpdateAim(cursor);
        else if (!mouse.rightButton.isPressed) _thrower.CancelAim();
    }

    public bool Interact()
    {
        if (!_inventory.HasSpace) return false;
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, _interactionRadius, _interactionLayers);
        WorldItem nearestItem = null;
        ResourceSource nearestSource = null;
        float bestDistance = float.PositiveInfinity;
        TimeBarrier barrier = TimeBarrier.Active;
        foreach (Collider2D hit in hits)
        {
            WorldItem item = hit.GetComponentInParent<WorldItem>();
            ResourceSource source = hit.GetComponentInParent<ResourceSource>();
            if (barrier != null)
            {
                float objectX = item != null ? item.Body.position.x
                    : source != null ? source.transform.position.x : hit.transform.position.x;
                if (barrier.GetPeriod(objectX) != barrier.GetPeriod(transform.position.x)) continue;
            }
            if ((item == null || !item.CanPickup) && (source == null || !source.CanGive)) continue;
            float distance = ((Vector2)transform.position - hit.ClosestPoint(transform.position)).sqrMagnitude;
            if (distance >= bestDistance) continue;
            bestDistance = distance;
            nearestItem = item != null && item.CanPickup ? item : null;
            nearestSource = source != null && source.CanGive ? source : null;
        }
        if (nearestItem != null) return nearestItem.TryPickup(_inventory);
        return nearestSource != null && nearestSource.TryGive(_inventory);
    }

    private void OnDisable() { if (_thrower != null) _thrower.CancelAim(); }
}
