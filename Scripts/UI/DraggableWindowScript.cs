using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableWindowScript : MonoBehaviour, IDragHandler
{
    float width;
    float height;
    public Canvas canvas;

    RectTransform rect;

    private void Start()
    {
        rect = GetComponent<RectTransform>();
        width = (rect.sizeDelta.x - canvas.GetComponent<RectTransform>().sizeDelta.x) / 2;
        height = (rect.sizeDelta.y - canvas.GetComponent<RectTransform>().sizeDelta.y) / 2;
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 _t = rect.anchoredPosition + eventData.delta / canvas.scaleFactor;
        rect.anchoredPosition = new Vector2(Mathf.Clamp(_t.x, width, -width),
            Mathf.Clamp(_t.y, height, -height));
    }
}
