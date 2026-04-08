using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class UIDragItem : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public enum ItemType
    {
        Sunlight, Water, Air, Food, Shelter,
        IceCream, Toys, Books, Car, VideoGame
    }

    public ItemType itemType;
    public bool isNeed = true;

    [HideInInspector] public bool droppedOnSlot = false;

    private RectTransform rt;
    private CanvasGroup canvasGroup;
    private Canvas canvas;

    private Transform startParent;
    private Vector2 startPos;
    private Vector3 startScale;

    void Awake()
    {
        rt = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        canvas = GetComponentInParent<Canvas>();
    }

    void OnEnable()
    {
        SaveStartState();
        ResetItem();
    }

    void SaveStartState()
    {
        startParent = transform.parent;
        startPos = rt.anchoredPosition;
        startScale = rt.localScale;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        droppedOnSlot = false;

        transform.SetParent(canvas.transform, true);
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        rt.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;

        if (!droppedOnSlot)
            ReturnBack();
    }

    public void ReturnBack()
    {
        ResetItem();
    }

    void ResetItem()
    {
        droppedOnSlot = false;

        transform.SetParent(startParent, false);

        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = startPos;
        rt.localScale = startScale;
        rt.localRotation = Quaternion.identity;

        canvasGroup.blocksRaycasts = true;
    }
}
