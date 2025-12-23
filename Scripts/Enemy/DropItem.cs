using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using AYellowpaper.SerializedCollections;

public class DropItem : MonoBehaviour
{
    public int dropCount;
    [Header("Item Add")]
    public GameObject item;
    public int amount;
    [SerializedDictionary("Item Prefab", "Amount")]
    public SerializedDictionary<GameObject, int> itemList;

    public bool Dropping()
    {
        List<GameObject> items = new List<GameObject>(itemList.Keys);
        List<int> amounts = new List<int>(itemList.Values);
        List<int> alreadyDropped = new List<int>();

        for (int i = 0; i < dropCount; i++)
        {
            int a = Random.Range(0, itemList.Count);
            while (alreadyDropped.Contains(a)) a = Random.Range(0, itemList.Count);
            alreadyDropped.Add(a);

            GameObject nowItem = Instantiate(items[a], transform.position 
                + new Vector3(Random.Range(-1f, 1f), 3, Random.Range(-1f, 1f)), Quaternion.identity);

            nowItem.GetComponent<FieldItems>().item.itemAmount = amounts[a];
            Rigidbody rigid = nowItem.GetComponent<Rigidbody>();

            rigid.AddExplosionForce(10, transform.position, 10, 10, ForceMode.Impulse);

            Destroy(nowItem, 60);
        }

        return true;
    }
}

