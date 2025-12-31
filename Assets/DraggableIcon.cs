using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DraggableIcon : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private Canvas canvas;
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private bool dragEnabled;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = gameObject.AddComponent<CanvasGroup>(); // lets us control raycasts
        canvas = GetComponentInParent<Canvas>();
        dragEnabled = true;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!dragEnabled) return;

        canvasGroup.alpha = 0.7f;   // make semi-transparent while dragging

        //raycasts in the UI are from the cursor into the screen
        //unblocking raycasts let UI elements behind this one recognize that your cursor is over it
        canvasGroup.blocksRaycasts = false; // so raycasts pass through while dragging
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!dragEnabled) return;

        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!dragEnabled) return;

        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;
        rectTransform.anchoredPosition = Vector2.zero;
    }

    public void EnableDrag()
    {
        dragEnabled = true;
    }

    public void DisableDrag()
    {
        dragEnabled = false;
    }
}
