using UnityEngine;

[RequireComponent(typeof(Inventory))]
public class ItemThrower : MonoBehaviour
{
    [SerializeField] private Transform _throwOrigin;
    [SerializeField] private WorldItem _worldItemPrefab;
    [SerializeField] private TrajectoryRenderer _trajectory;
    [SerializeField, Min(0.01f)] private float _maxPullDistance = 3f;
    [SerializeField, Min(0.01f)] private float _maxSpeed = 14f;
    [SerializeField, Min(0f)] private float _minSpeed = 0.3f;
    [SerializeField] private AudioSource _throwSound;
    private Inventory _inventory;
    private int _aimSlot;
    private ItemData _aimItem;
    public bool IsAiming => _aimItem != null;
    private Vector2 Origin
    {
        get
        {
            Vector2 origin = _throwOrigin != null ? (Vector2)_throwOrigin.position : (Vector2)transform.position;
            TimeBarrier barrier = TimeBarrier.Active;
            if (barrier != null && barrier.GetPeriod(origin.x) != barrier.GetPeriod(transform.position.x))
                origin = transform.position;
            return origin;
        }
    }

    private void Awake() => _inventory = GetComponent<Inventory>();

    public bool BeginAim()
    {
        if (_worldItemPrefab == null || _inventory.SelectedItem == null) return false;
        _aimSlot = _inventory.SelectedIndex;
        _aimItem = _inventory.SelectedItem;
        return true;
    }

    private Vector2 CalculateVelocity(Vector2 cursor)
    {
        return Vector2.ClampMagnitude(Origin - cursor, _maxPullDistance) * (_maxSpeed / _maxPullDistance);
    }

    private bool ValidAim => IsAiming && _inventory.SelectedIndex == _aimSlot && _inventory.GetItem(_aimSlot) == _aimItem;

    public void UpdateAim(Vector2 cursor)
    {
        if (!ValidAim) { CancelAim(); return; }
        if (_trajectory != null)
            _trajectory.Show(Origin, CalculateVelocity(cursor), _worldItemPrefab.Body.gravityScale, _worldItemPrefab.Radius);
    }

    public bool Release(Vector2 cursor)
    {
        if (!ValidAim) { CancelAim(); return false; }
        Vector2 velocity = CalculateVelocity(cursor);
        ItemData data = _aimItem;
        int index = _aimSlot;
        CancelAim();
        if (velocity.magnitude < _minSpeed || !_inventory.TryRemove(index, data)) return false;
        WorldItem item = Instantiate(_worldItemPrefab, Origin, Quaternion.identity);
        item.Initialize(data, velocity);
        if (_throwSound != null) _throwSound.Play();
        return true;
    }

    public void CancelAim()
    {
        _aimItem = null;
        if (_trajectory != null) _trajectory.Hide();
    }

    private void OnDisable() => CancelAim();
}
