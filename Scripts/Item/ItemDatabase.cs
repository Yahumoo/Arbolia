using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class ItemDatabase : Singleton<ItemDatabase>
{
    public List<Item> itemDB = new List<Item>();

    public Item GetItem(string _name)
    {
        foreach(var item in itemDB)
        {
            if (item.itemName == _name) return item;
        }

        return null;
    }
}
