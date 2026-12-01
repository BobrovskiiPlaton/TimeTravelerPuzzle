using UnityEngine;

public class ResourceSource : MonoBehaviour
{
    [SerializeField] private ResourceData _resource;
    [SerializeField, Min(0)] private int _remaining = 3;
    [SerializeField] private AudioSource _interactionSound;
    public bool CanGive => _resource != null && _remaining > 0;
    public int Remaining => _remaining;

    public bool TryGive(Inventory inventory)
    {
        if (!CanGive || inventory == null || !inventory.TryAdd(_resource)) return false;
        _remaining--;
        if (_interactionSound != null) _interactionSound.Play();
        return true;
    }
}
