using UnityEngine;

public enum ResourceStage { Raw, Processed, Old }

[CreateAssetMenu(menuName = "TimeTraveler/Item", fileName = "Item")]
public class ItemData : ScriptableObject
{
    public string DisplayName;
    public Sprite Icon;
    public Sprite WorldSprite;

    [Header("Time transitions")]
    public ResourceStage Stage = ResourceStage.Processed;
    [Tooltip("Previous version of the item. Has priority over decomposition.")]
    public ItemData PreviousVariant;
    [Tooltip("Version of the item after crossing into the future.")]
    public ItemData AgedVariant;
    [Tooltip("Items returned when there is no previous variant. Repeat entries for quantity.")]
    public ItemData[] ComponentsInPast;

    public virtual ItemData[] GetTransition(TimePeriod target)
    {
        if (target == TimePeriod.Future)
            return new[] { AgedVariant != null ? AgedVariant : this };

        if (PreviousVariant != null)
            return new[] { PreviousVariant };

        if (ComponentsInPast != null && ComponentsInPast.Length > 0)
        {
            // Некорректный массив не должен приводить к потере части предметов.
            foreach (ItemData component in ComponentsInPast)
                if (component == null) return new[] { this };

            return (ItemData[])ComponentsInPast.Clone();
        }

        return new[] { this };
    }
}
