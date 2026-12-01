using UnityEngine;

[CreateAssetMenu(menuName = "TimeTraveler/Resource", fileName = "Resource")]
public class ResourceData : ItemData
{
    [Header("Resource stages")]
    public ResourceData PreviousStage;
    public ResourceData NextStage;

    public override ItemData[] GetTransition(TimePeriod target)
    {
        // Сохраняем существующие связи ресурсов и ограничение крайних стадий.
        ResourceData next = target == TimePeriod.Past
            ? (Stage == ResourceStage.Raw ? null : PreviousStage)
            : (Stage == ResourceStage.Old ? null : NextStage);
        return new ItemData[] { next != null ? next : this };
    }
}
