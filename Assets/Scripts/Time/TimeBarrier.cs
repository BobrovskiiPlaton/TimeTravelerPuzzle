using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class TimeBarrier : MonoBehaviour
{
    [SerializeField] private bool _pastOnLeft = true;
    [SerializeField] private AudioSource _transferSound;
    public static TimeBarrier Active { get; private set; }

    private void OnEnable()
    {
        if (Active != null && Active != this)
        {
            Debug.LogError("Only one TimeBarrier is supported per level.", this);
            enabled = false;
            return;
        }
        Active = this;
    }

    private void OnDisable()
    {
        if (Active == this) Active = null;
    }

    public TimePeriod GetPeriod(float x)
    {
        bool isLeft = x < transform.position.x;
        return isLeft == _pastOnLeft ? TimePeriod.Past : TimePeriod.Future;
    }

    public void Transfer(WorldItem item, TimePeriod target)
    {
        if (item == null || item.Data == null) return;
        ItemData[] results = item.Data.GetTransition(target);
        if (results == null || results.Length == 0 || results[0] == null) return;
        Vector2 velocity = item.Body.velocity;
        Vector3 position = item.transform.position;
        // Небольшой разброс по вертикали позволяет различить составляющие.
        for (int i = 1; i < results.Length; i++)
        {
            if (results[i] == null) continue;
            WorldItem part = Instantiate(item, position, item.transform.rotation);
            part.Initialize(results[i], velocity + Vector2.up * (0.5f * i));
        }
        item.ApplyData(results[0]);
        if (_transferSound != null) _transferSound.Play();
    }
}
