using UnityEngine;

public class UIDropZone : MonoBehaviour
{
    private UISlot[] slots;

    void Awake()
    {
        CacheSlots();
    }

    void OnEnable()
    {
        CacheSlots();
    }

    void CacheSlots()
    {
        slots = GetComponentsInChildren<UISlot>(true);
    }

    public bool AllSlotsFilled()
    {
        foreach (UISlot slot in slots)
        {
            if (!slot.isOccupied)
                return false;
        }
        return true;
    }
}
