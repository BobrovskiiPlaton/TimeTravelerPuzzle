using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D), typeof(SpriteRenderer))]
public class WorldItem : MonoBehaviour
{
    [SerializeField] private ItemData _data;
    private Rigidbody2D _body;
    private SpriteRenderer _renderer;
    private Sprite _fallbackSprite;
    private TimeBarrier _barrier;
    private TimePeriod _period;
    private bool _consumed;

    public ItemData Data => _data;
    public Rigidbody2D Body => _body != null ? _body : GetComponent<Rigidbody2D>();
    public float Radius
    {
        get
        {
            var circle = GetComponent<CircleCollider2D>();
            Vector3 scale = transform.lossyScale;
            return circle.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y));
        }
    }
    public bool CanPickup => !_consumed && _data != null;

    private void Awake()
    {
        _body = GetComponent<Rigidbody2D>();
        _renderer = GetComponent<SpriteRenderer>();
        _fallbackSprite = _renderer.sprite;
        ApplyData(_data);
    }

    private void Start()
    {
        if (_barrier == null) SetBarrier(TimeBarrier.Active);
    }

    public void Initialize(ItemData data, Vector2 velocity)
    {
        _consumed = false;
        ApplyData(data);
        SetBarrier(TimeBarrier.Active);
        Body.velocity = velocity;
    }

    private void SetBarrier(TimeBarrier barrier)
    {
        _barrier = barrier;
        if (barrier != null) _period = barrier.GetPeriod(Body.position.x);
    }

    private void FixedUpdate() => SyncTimePeriod();

    public void SyncTimePeriod()
    {
        if (_consumed || _data == null) return;
        if (_barrier != TimeBarrier.Active) SetBarrier(TimeBarrier.Active);
        if (_barrier == null) return;
        float x = Body.position.x;
        if (Mathf.Abs(x - _barrier.transform.position.x) < 0.001f) return;
        TimePeriod next = _barrier.GetPeriod(x);
        if (next == _period) return;
        _period = next;
        _barrier.Transfer(this, next);
    }

    public void ApplyData(ItemData data)
    {
        _data = data;
        if (_renderer == null) return;
        _renderer.sprite = data != null && data.WorldSprite != null ? data.WorldSprite
            : data != null && data.Icon != null ? data.Icon : _fallbackSprite;
    }

    public bool TryPickup(Inventory inventory)
    {
        if (!CanPickup || inventory == null) return false;
        SyncTimePeriod();
        if (!inventory.TryAdd(_data)) return false;
        _consumed = true;
        gameObject.SetActive(false);
        Destroy(gameObject);
        return true;
    }
}
