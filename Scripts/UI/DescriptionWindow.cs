using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DescriptionWindow : MonoBehaviour, IUpdatable
{
    private void OnEnable()
    {
        UpdateManager.Instance.Register(this);
    }

    private void OnDisable()
    {
        UpdateManager.Instance.Unregister(this);
    }
    public TextMeshProUGUI itemNameTxt;
    public TextMeshProUGUI itemDescTxt;
    public Image nowImage;
    RectTransform rect;
    public Item item;

    float width;
    float height;

    public void UpdateUI(Item _item)
    {
        item = _item;
        itemDescTxt.text = item.itemDescription.Replace("\\n", "\n");
        itemNameTxt.text = item.itemName + " [ ¡¿" + item.itemAmount.ToString() + " ]";
        nowImage.sprite = item.itemImage;
    }

    void Start()
    {
        width = GetComponentInParent<CanvasScaler>().referenceResolution.x / 2;
        height = GetComponentInParent<CanvasScaler>().referenceResolution.y / 2;
        rect = GetComponent<RectTransform>();
        
    }

    public void OnUpdate()
    {
        UpdateUI(item);
        transform.position = Input.mousePosition;
        if (rect != null) 
        {
            if (rect.anchoredPosition.x + rect.sizeDelta.x > width)
                rect.pivot = new Vector2(1.05f, rect.pivot.y);
            else rect.pivot = new Vector2(-0.05f, rect.pivot.y);
            if (rect.anchoredPosition.y - rect.sizeDelta.y < -height)
                rect.pivot = new Vector2(rect.pivot.x, -0.05f);
            else rect.pivot = new Vector2(rect.pivot.x, 1.05f);
            LayoutRebuilder.ForceRebuildLayoutImmediate(rect); 
        }
        
    }
}
