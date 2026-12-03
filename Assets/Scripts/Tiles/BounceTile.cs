using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class BounceTile : MonoBehaviour
{
    [SerializeField, Min(0f)]
    private float _bounceMultiplier = 1f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Rigidbody2D rb = collision.rigidbody;

        if (rb == null || collision.contactCount == 0)
            return;

        PlayerMovement player = rb.GetComponent<PlayerMovement>();

        Vector2 normal = -collision.GetContact(0).normal;
        Vector2 incoming = collision.relativeVelocity;

        // Направление скорости объекта относительно тайла.
        if (Vector2.Dot(incoming, normal) >= 0f)
            return;

        Vector2 reflected = Vector2.Reflect(incoming, normal)
                            * _bounceMultiplier;

        if (player != null)
            player.ApplyBounce(reflected);
        else if (rb.GetComponent<WorldItem>() != null)
            rb.velocity = reflected;
    }
}