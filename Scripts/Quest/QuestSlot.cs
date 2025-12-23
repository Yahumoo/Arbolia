using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class QuestSlot : MonoBehaviour, IPointerClickHandler
{
    public Quest quest;
    public TextMeshProUGUI questName;
    public Image processingIcon;
    public Image completionIcon;

    public void OnPointerClick(PointerEventData eventData)
    {
        GetComponentInParent<QuestUI>().questList.GetComponentInChildren<QuestInfoPanel>().UpdateUI(quest);
        SoundManager.Instance.AudioInEvent("UI_Click");
    }

    public void UpdateUI()
    {
        foreach(Quest _q in PlayerInfo.Instance.questController.acceptedQuest)
        {
            if(_q.questName == quest.questName)
            {
                quest.process = _q.process;
                break;
            }
        }
        questName.text = quest.questName;
        processingIcon.gameObject.SetActive(quest.process == QuestProcessing.Processing);
        completionIcon.gameObject.SetActive(quest.process == QuestProcessing.Complete);
    }

    public void InitUpdateUI() 
    {
        questName.text = quest.questName;
        processingIcon.gameObject.SetActive(quest.process == QuestProcessing.Processing);
        completionIcon.gameObject.SetActive(quest.process == QuestProcessing.Complete);
    }
}
