using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class QuestController : MonoBehaviour, IUpdatable
{
    private void OnEnable()
    {
        UpdateManager.Instance.Register(this);
    }

    private void OnDisable()
    {
        UpdateManager.Instance.Unregister(this);
    }

    public bool canGetQuest; //
    public float radius;

    public bool isTalking = false;
    public QuestNPC currentTalkingNPC;

    public RaycastHit[] hits;

    public List<Quest> acceptedQuest = new List<Quest>(); //

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    public void OnUpdate()
    {
        hits = Physics.SphereCastAll(transform.position, radius, transform.up, 0);
    }

    public void CheckingQuestCompletion()
    {
        foreach (Quest quest in acceptedQuest)
        {
            if (quest.process == QuestProcessing.Processing)
            {
                if (quest.goals == QuestGoals.Kill)
                {
                    if (quest.killAmount >= quest.killMaxAmount)
                    {
                        quest.process = QuestProcessing.Rewarding;
                        GameObject.FindGameObjectWithTag("MainCanvas").transform.Find("NotificationUI").GetComponent<NotificationObject>().Notification(quest);
                        SoundManager.Instance.AudioInEvent("Quest_Accepted_UI");
                        Debug.Log("Complete quest : " + quest.questName);
                    }
                }
                else if (quest.goals == QuestGoals.GiveItem)
                {
                    for (int i = 0; i < quest.itemMaxAmount.Length; i++)
                    {
                        if (quest.itemAmount[i] >= quest.itemMaxAmount[i])
                        {
                            quest.process = QuestProcessing.Rewarding;
                            GameObject.FindGameObjectWithTag("MainCanvas").transform.Find("NotificationUI").GetComponent<NotificationObject>().Notification(quest);
                            SoundManager.Instance.AudioInEvent("Quest_Accepted_UI");
                            Debug.Log("Complete quest : " + quest.questName);
                        }
                    }
                }
            }
        }
    }
}
