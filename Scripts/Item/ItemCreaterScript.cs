using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemCreaterScript : MonoBehaviour
{
    public GameObject[] items;
    #if UNITY_EDITOR
    public void CreateItem()
    {
        for(int i = 0; i < items.Length; i++)
        {
            foreach(Item _item in ItemDatabase.Instance.itemDB)
            {
                if (_item.itemName == items[i].GetComponent<FieldItems>().FieldItemName)
                {
                    string filename = items[i].name;
                    string path = "Assets/Prefab/Item/" + filename + ".prefab";
                    Object obj = UnityEditor.AssetDatabase.LoadAssetAtPath<Object>(path);
                    GameObject temp = Instantiate(obj) as GameObject;

                    if(temp.GetComponent<FieldItems>() == null) temp.GetComponentInChildren<FieldItems>().SetItem(_item);
                    else temp.GetComponent<FieldItems>().SetItem(_item);

                    bool isSuccess = false;
                    UnityEditor.PrefabUtility.SaveAsPrefabAsset(temp, path, out isSuccess);
                    UnityEditor.AssetDatabase.Refresh();
                    DestroyImmediate(temp);
                    Debug.Log((isSuccess ? "Create item Successed : " : "Create item Failed : ") + _item.itemName);
                    break;
                }
            }
        }
    }
    #endif
}
