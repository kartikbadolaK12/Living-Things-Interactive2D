using UnityEngine;
using UnityEngine.EventSystems;

public class UiButtonHover : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler
{
    public float hoverScale = 1.1f;
    public float speed = 10f;

    private Vector3 normalScale;
    private Vector3 targetScale;

    void Awake()
    {
        normalScale = transform.localScale;
        targetScale = normalScale;
    }

    void OnEnable()
    {
        ResetScale();
    }

    void OnDisable()
    {
        ResetScale();
    }

    void Update()
    {
        transform.localScale = Vector3.Lerp(
            transform.localScale,
            targetScale,
            Time.deltaTime * speed
        );
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        targetScale = normalScale * hoverScale;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ResetScale();
    }

    void ResetScale()
    {
        targetScale = normalScale;
        transform.localScale = normalScale;
    }
}
