using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuestGiver : MonoBehaviour
{
    public GameObject questListContent;
    public GameObject questSlot;
    public GameObject[] npcs;

    #if UNITY_EDITOR
    public void GiveQuestNPC()
    {
        foreach(QuestSlot obj in questListContent.GetComponentsInChildren<QuestSlot>())
        {
            DestroyImmediate(questListContent.transform.GetChild(0).gameObject);
        }

        foreach (Quest quest in QuestDatabase.Instance.QuestDB)
        {
            for(int k = 0; k < quest.requiredItemName.Length; k++)
            {
                foreach(Item _item in ItemDatabase.Instance.itemDB)
                {
                    if(_item.itemName == quest.requiredItemName[k])
                        quest.requiredItem[k] = _item;
                }
            }

            for(int n = 0; n< quest.questRewardItemName.Length; n++)
            {
                foreach(Item _item in ItemDatabase.Instance.itemDB)
                {
                    if (_item.itemName == quest.questRewardItemName[n])
                        quest.questReward[n] = _item;
                }
            }

            for(int i = 0; i < npcs.Length; i++)
            {
                if(npcs[i].GetComponent<QuestNPC>().npcName == quest.questNPC)
                {
                    FixPrefabQuestSlot("QuestSlot", quest);
                    FixPrefabNPC(npcs[i].name, quest);
                    break;
                }
            }
        }
    }

    public void FixPrefabNPC(string filename, Quest quest)
    {
        string path = "Assets/Prefab/Npc/" + filename + ".prefab";
        Object obj = UnityEditor.AssetDatabase.LoadAssetAtPath<Object>(path);
        GameObject temp = Instantiate(obj) as GameObject;

        if (temp.GetComponent<QuestNPC>() == null) temp.GetComponentInChildren<QuestNPC>().SetQuest(quest);
        else temp.GetComponent<QuestNPC>().SetQuest(quest);
        temp.tag = "NPC";

        bool isSuccess = false;
        UnityEditor.PrefabUtility.SaveAsPrefabAsset(temp, path, out isSuccess);
        UnityEditor.AssetDatabase.Refresh();

        DestroyImmediate(temp);

        Debug.Log((isSuccess ? "Successfully gave " : "Giving Quest Failed ") + quest.questName + " to " + quest.questNPC);
    }

    public void FixPrefabQuestSlot(string filename, Quest _quest)
    {
        string path = "Assets/Prefab/UI/" + filename + ".prefab";
        Object obj = UnityEditor.AssetDatabase.LoadAssetAtPath<Object>(path);
        GameObject temp = Instantiate(obj, Vector3.zero, Quaternion.identity, questListContent.transform) as GameObject;

        if (temp.GetComponent<QuestSlot>() == null)
        {
            temp.GetComponentInChildren<QuestSlot>().quest = _quest;
            temp.GetComponentInChildren<QuestSlot>().InitUpdateUI();
        }
        else
        {
            temp.GetComponent<QuestSlot>().quest = _quest;
            temp.GetComponent<QuestSlot>().InitUpdateUI();
        }

        bool isSuccess = false;
        UnityEditor.PrefabUtility.SaveAsPrefabAsset(temp, path, out isSuccess);
        UnityEditor.AssetDatabase.Refresh();
    }
    #endif
}
