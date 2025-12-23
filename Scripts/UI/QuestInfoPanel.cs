using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class QuestInfoPanel : MonoBehaviour
{
    public TextMeshProUGUI questName;
    public GameObject questComplete;
    public TextMeshProUGUI questDesc;

    public void UpdateUI(Quest quest)
    {
        questName.text = quest.questName;
        questComplete.SetActive(quest.process == QuestProcessing.Complete);
        questDesc.text = quest.process == QuestProcessing.None ? quest.questDesc.Replace("\\n", "\n") : quest.questProcessingDesc.Replace("\\n", "\n");
    }
}
