using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private Inventory _inventory;
    [SerializeField] private Image[] _icons = new Image[0];
    [SerializeField] private Image[] _selectionFrames = new Image[0];
    [SerializeField] private CanvasGroup _visibility;
    [SerializeField] private PlayerMovement _owner;

    private void OnEnable()
    {
        if (_inventory != null) _inventory.Changed += Refresh;
        Refresh();
    }

    private void Start() => Refresh();

    private void OnDisable()
    {
        if (_inventory != null) _inventory.Changed -= Refresh;
    }

    private void LateUpdate()
    {
        if (_visibility != null && _owner != null)
        {
            _visibility.alpha = _owner.AcceptLocalInput ? 1f : 0f;
            _visibility.blocksRaycasts = false;
        }
    }

    private void Refresh()
    {
        if (_inventory == null) return;
        for (int i = 0; i < _icons.Length; i++)
        {
            if (_icons[i] == null) continue;
            ItemData item = _inventory.GetItem(i);
            _icons[i].sprite = item != null ? item.Icon : null;
            _icons[i].enabled = item != null && item.Icon != null;
        }
        for (int i = 0; i < _selectionFrames.Length; i++)
            if (_selectionFrames[i] != null)
                _selectionFrames[i].enabled = i == _inventory.SelectedIndex;
    }
    public void Initialize(Inventory inventory, PlayerMovement owner)
    {
        if (_inventory != null)
            _inventory.Changed -= Refresh;

        _inventory = inventory;
        _owner = owner;

        if (isActiveAndEnabled)
            _inventory.Changed += Refresh;

        if (_visibility != null)
            _visibility.alpha = _owner.AcceptLocalInput ? 1f : 0f;

        Refresh();
    }
}
