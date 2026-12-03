using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class DirectionalTile : MonoBehaviour
{
    [SerializeField] private float _speed = 3f;

    public float Speed => _speed;

    private void OnCollisionStay2D(Collision2D collision)
    {
        Rigidbody2D rb = collision.rigidbody;

        if (rb == null)
            return;

        if (rb.GetComponent<WorldItem>() != null)
        {
            rb.velocity = new Vector2(
                _speed,
                rb.velocity.y
            );
        }
    }
}