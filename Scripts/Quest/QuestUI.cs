using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Cinemachine;

public class QuestUI : MonoBehaviour, IUpdatable
{
    private void OnEnable()
    {
        UpdateManager.Instance.Register(this);
    }

    private void OnDisable()
    {
        UpdateManager.Instance.Unregister(this);
    }

    public GameObject questPanel;
    public GameObject questAcceptPanel;
    public GameObject questList;
    public GameObject freeFollowCam;
    public GameObject questCam;
    CinemachineFreeLook freeFollowCamCinemachine;
    public CinemachineTargetGroup targetGroup;

    public int indexNum = 0;

    public TextMeshProUGUI npcName;
    public TextMeshProUGUI questText;

    QuestController questController;

    // Update is called once per frame
    public void OnUpdate()
    {
        if (questController == null)
        {
            if(PlayerInfo.Instance != null)
            {
                freeFollowCam = PlayerInfo.Instance.freeLookCam.gameObject;
                questCam = PlayerInfo.Instance.transform.Find("QuestCamera").gameObject;
                targetGroup = questCam.transform.Find("Target Group").GetComponent<CinemachineTargetGroup>();

                freeFollowCamCinemachine = freeFollowCam.GetComponent<CinemachineFreeLook>();
                freeFollowCam.SetActive(true);
                questCam.SetActive(false);
                questController = PlayerInfo.Instance.questController;
            }
        }

        if (!(UIManager.Instance.activeEsc || UIManager.Instance.activeSetting) && questController != null)
        {
            if (Input.GetKeyDown(KeySetting.keys[KeyAction.QUEST_UI]))
            {
                if (!PlayerInfo.Instance.questController.isTalking) QuestListPanelShow();
                else QuestListPanelShowBoolean(false);
            }

            if (Input.GetKeyDown(KeySetting.keys[KeyAction.INTERACTION]))
            {
                if (questController.currentTalkingNPC != null)
                {
                    if (questController.currentTalkingNPC.GetComponent<QuestNPC>().quest.process == QuestProcessing.None)
                    {
                        indexNum++;
                        TalkingBeforeQuest();
                    }
                    else if (questController.currentTalkingNPC.GetComponent<QuestNPC>().quest.process == QuestProcessing.Rewarding)
                    {
                        indexNum++;
                        TalkingAfterQuest();
                    }
                }
                else if (questController.hits != null)
                {
                    foreach (RaycastHit _hit in questController.hits)
                    {
                        if (_hit.transform != null)
                        {
                            if (_hit.transform.tag == "NPC")
                            {
                                foreach(var q in questController.acceptedQuest)
                                {
                                    if(q.questName ==_hit.transform.GetComponent<QuestNPC>().quest.questName)
                                    {
                                        _hit.transform.GetComponent<QuestNPC>().quest.process = q.process;
                                    }
                                }

                                if (_hit.transform.GetComponent<QuestNPC>().quest.process == QuestProcessing.None)
                                {
                                    questController.currentTalkingNPC = _hit.transform.GetComponent<QuestNPC>();
                                    indexNum++;
                                    TalkingBeforeQuest();
                                    break;
                                }
                                else if (FindQuest(_hit.transform.GetComponent<QuestNPC>().quest.questName).process == QuestProcessing.Rewarding)
                                {
                                    questController.currentTalkingNPC = _hit.transform.GetComponent<QuestNPC>();
                                    indexNum++;
                                    TalkingAfterQuest();
                                    break;
                                }
                                else break;
                            }
                        }
                    }
                }
            }

            if (questController.isTalking)
            {
                freeFollowCam.SetActive(false);
                questCam.SetActive(true);
                targetGroup.m_Targets[1].target = questController.currentTalkingNPC.transform;
            }
            else
            {
                freeFollowCam.SetActive(true);
                questCam.SetActive(false);
            }
        }
    }

    IEnumerator ResetCoroutine()
    {
        freeFollowCamCinemachine.m_RecenterToTargetHeading.m_enabled = true;
        freeFollowCamCinemachine.m_XAxis.Value = 0;
        yield return new WaitForSeconds(freeFollowCamCinemachine.m_RecenterToTargetHeading.m_RecenteringTime);
        freeFollowCamCinemachine.m_RecenterToTargetHeading.m_enabled = false;
    }

    public void QuestListPanelShow()
    {
        UIManager.Instance.activeQuest = !UIManager.Instance.activeQuest;
        for(int i =0;i< questList.GetComponentsInChildren<QuestSlot>().Length; i++)
        {
            questList.GetComponentsInChildren<QuestSlot>()[i].UpdateUI();
        }
        questList.GetComponentInChildren<QuestInfoPanel>().UpdateUI(questList.GetComponentsInChildren<QuestSlot>()[0].quest);
        questList.SetActive(UIManager.Instance.activeQuest);
    }

    public void QuestListPanelShowBoolean(bool v)
    {
        UIManager.Instance.activeQuest = v;
        for (int i = 0; i < questList.GetComponentsInChildren<QuestSlot>().Length; i++)
        {
            questList.GetComponentsInChildren<QuestSlot>()[i].UpdateUI();
        }
        questList.SetActive(UIManager.Instance.activeQuest);
    }

    public void SetQuestAcceptPanel(Quest _quest)
    {
        questAcceptPanel.transform.Find("QuestName").GetComponent<TextMeshProUGUI>().text = _quest.questName;
        questAcceptPanel.SetActive(true);
    }

    public void ResetTalking()
    {
        questController.isTalking = false;
        indexNum = 0;
        questPanel.SetActive(false);
        questAcceptPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        questController.currentTalkingNPC = null;
        StartCoroutine(ResetCoroutine());
    }

    public void OnAcceptBtn()
    {
        questController.currentTalkingNPC.quest.process = QuestProcessing.Processing;
        PlayerInfo.Instance.questController.acceptedQuest.Add(questController.currentTalkingNPC.quest);
        Debug.Log("Quest Accepted");
        GameObject.FindGameObjectWithTag("MainCanvas").transform.Find("NotificationUI").GetComponent<NotificationObject>().Notification(questController.currentTalkingNPC.quest);
        SoundManager.Instance.AudioInEvent("Quest_Accepted_UI");
        ResetTalking();
    }

    public void OnDenyBtn()
    {
        ResetTalking();
    }

    public void TalkingBeforeQuest()
    {
        questController.isTalking = true;
        if(indexNum <= questController.currentTalkingNPC.quest.questText.Length)
        {
            Cursor.lockState = CursorLockMode.None;
            questPanel.SetActive(true);
            questList.SetActive(false);
            UIManager.Instance.activeQuest = false;
            npcName.text = questController.currentTalkingNPC.quest.questNPC;
            questText.text = questController.currentTalkingNPC.quest.questText[indexNum - 1];
        }
        else
        {
            SetQuestAcceptPanel(questController.currentTalkingNPC.quest);
        }
    }

    public void TalkingAfterQuest()
    {
        questController.isTalking = true;
        if (indexNum <= CurrentQuest().afterText.Length)
        {
            Cursor.lockState = CursorLockMode.None;
            questPanel.SetActive(true);
            questList.SetActive(false);
            UIManager.Instance.activeQuest = false;
            npcName.text = questController.currentTalkingNPC.quest.questNPC;
            questText.text = CurrentQuest().afterText[indexNum - 1];
        }
        else
        {
            CurrentQuest().process = QuestProcessing.Complete;
            foreach(Item _item in CurrentQuest().questReward)
                PlayerInfo.Instance.inventoryController.AddItem(_item);
            GameObject.FindGameObjectWithTag("MainCanvas").transform.Find("NotificationUI").GetComponent<NotificationObject>().Notification(questController.currentTalkingNPC.quest);
            SoundManager.Instance.AudioInEvent("Quest_Complete_UI");
            ResetTalking();
        }
    }

    public Quest CurrentQuest()
    {
        foreach(Quest _q in questController.acceptedQuest)
        {
            if (_q.questName == questController.currentTalkingNPC.quest.questName)
            {
                return _q;
            }
        }
        return null;
    }

    public Quest FindQuest(string _questName)
    {
        foreach (Quest _q in questController.acceptedQuest)
        {
            if (_q.questName == _questName)
            {
                return _q;
            }
        }
        return null;
    }
}
