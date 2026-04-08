using UnityEngine;
using UnityEngine.EventSystems;

public class UISlot : MonoBehaviour, IDropHandler
{
    [HideInInspector] public bool isOccupied = false;
    public float snapScale = 1.39083767f;

    public TypewriterEffect typewriterEffect;
    public AudioSource audioSource;
    public ProgressBarManager progressBar;

    [Header("Voiceovers")]
    public AudioClip sunlightVO;
    public AudioClip waterVO;
    public AudioClip airVO;
    public AudioClip foodVO;
    public AudioClip shelterVO;
    public AudioClip iceCreamVO;
    public AudioClip toysVO;
    public AudioClip booksVO;
    public AudioClip carVO;
    public AudioClip videoGameVO;

    void OnEnable()
    {
        isOccupied = false; // 🔥 reset slot
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (isOccupied) return;
        if (eventData.pointerDrag == null) return;

        UIDragItem item = eventData.pointerDrag.GetComponent<UIDragItem>();
        if (item == null) return;

        // ❌ Wrong item
        if (!item.isNeed)
        {
            PrintMessage(item.itemType);
            item.ReturnBack();
            return;
        }

        // ✅ Correct item
        PrintMessage(item.itemType);
        progressBar.AddCorrect();

        item.droppedOnSlot = true;
        item.transform.SetParent(transform, false);

        RectTransform rt = item.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition3D = Vector3.zero;
        rt.localRotation = Quaternion.identity;
        rt.localScale = Vector3.one * snapScale;

        // 🔒 lock dragging WITHOUT disabling script
        CanvasGroup cg = item.GetComponent<CanvasGroup>();
        if (cg != null)
            cg.blocksRaycasts = false;

        isOccupied = true;
    }

    void PrintMessage(UIDragItem.ItemType type)
    {
        if (audioSource != null)
            audioSource.Stop();

        AudioClip clip = null;
        string msg = "";

        switch (type)
        {
            case UIDragItem.ItemType.Sunlight:
                clip = sunlightVO; msg = "Yes! Sunlight helps living things grow."; break;
            case UIDragItem.ItemType.Water:
                clip = waterVO; msg = "Correct! Living things need water."; break;
            case UIDragItem.ItemType.Air:
                clip = airVO; msg = "Good! Living things need air to breathe."; break;
            case UIDragItem.ItemType.Food:
                clip = foodVO; msg = "Right! Food gives energy."; break;
            case UIDragItem.ItemType.Shelter:
                clip = shelterVO; msg = "Yes! Shelter keeps living things safe."; break;
            case UIDragItem.ItemType.IceCream:
                clip = iceCreamVO; msg = "Ice cream is yummy, but not needed to live."; break;
            case UIDragItem.ItemType.Toys:
                clip = toysVO; msg = "Toys are fun, but not needed for living."; break;
            case UIDragItem.ItemType.Books:
                clip = booksVO; msg = "Books help us learn, but living things don’t need them to grow."; break;
            case UIDragItem.ItemType.Car:
                clip = carVO; msg = "Cars help us travel, but they are not a need."; break;
            case UIDragItem.ItemType.VideoGame:
                clip = videoGameVO; msg = "Games are fun, but not needed to live."; break;
        }

        if (clip != null && audioSource != null)
            audioSource.PlayOneShot(clip);

        if (typewriterEffect != null)
            typewriterEffect.StartTypewriter(msg);
    }
}
