using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FieldItems : MonoBehaviour
{
    public string FieldItemName;
    public Item item;

    public void SetItem(Item _item)
    {
        item.itemName = _item.itemName;
        item.itemImage = _item.itemImage;
        item.itemAmount = _item.itemAmount;
        item.itemDescription = _item.itemDescription;
        item.itemType = _item.itemType;
        item.effects = _item.effects;
    }

    public Item GetItem()
    {
        return item;
    }

    public void DestroyItem()
    {
        if (gameObject.transform.parent != null) Destroy(gameObject.transform.parent.gameObject);
        else Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Ground")
        {
            GetComponent<Rigidbody>().isKinematic = true;
        }
    }
}
