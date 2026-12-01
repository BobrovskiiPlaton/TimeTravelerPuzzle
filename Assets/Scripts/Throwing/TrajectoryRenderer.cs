using UnityEngine;

public class TrajectoryRenderer : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _dotPrefab;
    [SerializeField, Range(2, 60)] private int _dotCount = 20;
    [SerializeField, Range(1, 10)] private int _stepsPerDot = 3;
    [SerializeField] private LayerMask _obstacles;
    private SpriteRenderer[] _dots;

    private void CreateDots()
    {
        if (_dots != null || _dotPrefab == null) return;
        _dots = new SpriteRenderer[_dotCount];
        for (int i = 0; i < _dots.Length; i++)
        {
            _dots[i] = Instantiate(_dotPrefab, transform);
            _dots[i].gameObject.SetActive(false);
        }
    }

    public void Show(Vector2 start, Vector2 velocity, float gravityScale, float radius)
    {
        CreateDots();
        if (_dots == null) return;
        Hide();
        Vector2 position = start;
        Vector2 gravity = Physics2D.gravity * gravityScale;
        float step = Time.fixedDeltaTime;
        for (int i = 0; i < _dots.Length; i++)
        {
            for (int j = 0; j < _stepsPerDot; j++)
            {
                // Semi-implicit Euler: the same free-flight step used by Rigidbody2D.
                velocity += gravity * step;
                Vector2 delta = velocity * step;
                if (delta.sqrMagnitude > 0f && Physics2D.CircleCast(position, radius,
                    delta.normalized, delta.magnitude, _obstacles).collider != null) return;
                position += delta;
            }
            _dots[i].transform.position = new Vector3(position.x, position.y, StartZ);
            _dots[i].gameObject.SetActive(true);
        }
    }

    private float StartZ => transform.position.z;

    public void Hide()
    {
        if (_dots == null) return;
        foreach (var dot in _dots) if (dot != null) dot.gameObject.SetActive(false);
    }

    private void OnDisable() => Hide();
}
