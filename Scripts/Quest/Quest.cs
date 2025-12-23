using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum QuestProcessing
{
    None,
    Processing,
    Rewarding,
    Complete
}

public enum QuestGoals
{
    Kill,
    GiveItem,
    None
}

public enum KillTarget
{
    Bear,
    Wolf,
    Boss,
    None
}

[System.Serializable]
public class Quest
{
    public QuestProcessing process;
    public string questName;
    public string questNPC;
    public string questDesc;
    public string questProcessingDesc;
    public string[] questText;
    public string[] afterText;
    public QuestGoals goals;
    public KillTarget killTarget;
    public int killAmount;
    public int killMaxAmount;
    public string[] requiredItemName;
    public Item[] requiredItem;
    public int[] itemAmount;
    public int[] itemMaxAmount;
    public string[] questRewardItemName;
    public Item[] questReward;

    public Item[] QuestComplete()
    {
        return questReward;
    }
}
