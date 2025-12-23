using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class QuestNPC : MonoBehaviour, IUpdatable
{
    private void OnEnable()
    {
        UpdateManager.Instance.Register(this);
    }

    private void OnDisable()
    {
        UpdateManager.Instance.Unregister(this);
    }

    public string npcName;
    public Quest quest;

    public Transform textHolder;
    public TextMeshProUGUI npcText;
    public Transform interactionHolder;

    public void OnUpdate()
    {
        if(!CheckPlayer() || PlayerInfo.Instance.questController.isTalking) interactionHolder.gameObject.SetActive(false);
    }

    public bool CheckPlayer()
    {
        bool foundPlayer = false;

        if(PlayerInfo.Instance != null)
        {
            npcText.text = npcName;
            textHolder.rotation = Quaternion.Euler(0, Camera.main.transform.eulerAngles.y + 180, 0);
            RaycastHit[] hitInfo = Physics.SphereCastAll(transform.position, 3, Vector3.up, 0);
            foreach (var hit in hitInfo)
            {
                if (hit.transform.CompareTag("Player"))
                {
                    foundPlayer = true;
                    interactionHolder.gameObject.SetActive(true);
                    interactionHolder.rotation = Quaternion.Euler(0, Camera.main.transform.eulerAngles.y + 180, 0);
                    return foundPlayer;
                }
            }
        }
        
        return foundPlayer;
    }

    public void SetQuest(Quest _q)
    {
        quest.process = _q.process;
        quest.questName = _q.questName;
        quest.questDesc = _q.questDesc;
        quest.questText = _q.questText;
        quest.questProcessingDesc = _q.questProcessingDesc;
        quest.afterText = _q.afterText;
        quest.goals = _q.goals;
        quest.killTarget = _q.killTarget;
        quest.killAmount = _q.killAmount;
        quest.killMaxAmount = _q.killMaxAmount;
        quest.requiredItem = _q.requiredItem;
        quest.itemAmount = _q.itemAmount;
        quest.itemMaxAmount = _q.itemMaxAmount;
        quest.questReward = _q.questReward;
        quest.questNPC = _q.questNPC;
    }
}
