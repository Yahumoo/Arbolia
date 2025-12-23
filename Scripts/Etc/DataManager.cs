using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

[System.Serializable]
public class InputData
{
    public List<KeyCode> keys;
    public List<string> types;
    public List<float> volumes;
}

[System.Serializable]
public class GraphicData
{
    public List<int> graphics;
}

[System.Serializable]
public class PlayerData
{
    public int level;
    public float exp;
    public float maxExp;
    public float maxExpIncrese;
    public int point;
    public float health;
    public float maxHealth; 
    public float defAmount; 
    public float initDamage; 
    public float spdAmount; 
    public float criticalProb; 
    public float criticalPercent; 
    public List<Item> items = new List<Item>(new Item[63]); 
    public List<Quest> acceptedQuest = new List<Quest>(); 
    public List<Item> equipments = new List<Item>(new Item[6]);
    public List<string> skills = new List<string>(new string[4]);
    public float hpAddition;
    public float defAddition;
    public float atkAddition;
    public float spdAddition;
    public float critProbAddition;
    public float critPercentAddition;
}

public class DataManager : Singleton<DataManager>
{
    public KeyCode[] defaultKeys = new KeyCode[]
    {
        KeyCode.W,
        KeyCode.A,
        KeyCode.S,
        KeyCode.D,
        KeyCode.LeftControl,
        KeyCode.Mouse0,
        KeyCode.Alpha1,
        KeyCode.Alpha2,
        KeyCode.Alpha3,
        KeyCode.Alpha4,
        KeyCode.F,
        KeyCode.F1,
        KeyCode.F2,
        KeyCode.F3,
        KeyCode.F4,
        KeyCode.P,
        KeyCode.I,
        KeyCode.K,
        KeyCode.J,
        KeyCode.T
    };

    public string[] defaultType = new string[]
    {
        "Master", "BGM", "VFX", "UI", "VOICE"
    };

    public float[] defaultVolume = new float[]
    {
        80,100,100,100,100
    };

    public int[] defaultGraphic = new int[]
    {
        2,1,3
    };

    public InputData inputData;
    public PlayerData playerData;
    public GraphicData graphicData;

    public void SaveDataToJson(object data) //데이터를 json으로
    {
        string jsonData = JsonUtility.ToJson(data);
        string path = Path.Combine(Application.dataPath, data.ToString() + ".json");
        File.WriteAllText(path, jsonData);
    }

    public void LoadDataFromJson(object data) //json을 데이터로
    {
        string path = Path.Combine(Application.dataPath, data.ToString() + ".json");

        if (data is InputData inputData) //매개변수로 받은 데이터가 조작 데이터일 경우
        {
            if (File.Exists(path))
            {
                string jsonData = File.ReadAllText(path);
                JsonUtility.FromJsonOverwrite(jsonData, inputData);
            }
            else
            {
                for(int i = 0; i < defaultKeys.Length; i++)
                {
                    inputData.keys.Add(defaultKeys[i]);
                }
                for (int i = 0; i < defaultType.Length; i++)
                {
                    inputData.types.Add(defaultType[i]);
                }
                for (int i = 0; i < defaultVolume.Length; i++)
                {
                    inputData.volumes.Add(defaultVolume[i]);
                }
                SaveDataToJson(inputData);
            }
        }
        else if (data is PlayerData pData) //매개변수로 받은 데이터가 플레이어 데이터일 경우
        {
            if (File.Exists(path))
            {
                string jsonData = File.ReadAllText(path);
                JsonUtility.FromJsonOverwrite(jsonData, pData);
            }
            else
            {
                playerData.level = 1;
                playerData.exp = 0;
                playerData.maxExp = 100;
                playerData.maxExpIncrese = 25;
                playerData.point = 0;
                playerData.health = 50;
                playerData.maxHealth = 50;
                playerData.defAmount = 0;
                playerData.initDamage = 1;
                playerData.spdAmount = 0;
                playerData.criticalProb = 20;
                playerData.criticalPercent = 150;
                playerData.acceptedQuest = new List<Quest>();
                playerData.hpAddition = 0;
                playerData.defAddition = 0;
                playerData.atkAddition = 0;
                playerData.spdAddition = 0;
                playerData.critProbAddition = 0;
                playerData.critPercentAddition = 0;
                for (int i = 0; i < 63; i++)
                {
                    playerData.items.Add(new Item());
                }
                for (int i = 0; i < 6; i++)
                {
                    playerData.equipments.Add(new Item());
                }
                for(int i = 0;i< 4; i++)
                {
                    playerData.skills.Add("0_");
                }

                SaveDataToJson(pData);
            }
        }else if(data is GraphicData gData) //매개변수로 받은 데이터가 그래픽 데이터일 경우
        {
            if (File.Exists(path))
            {
                string jsonData = File.ReadAllText(path);
                JsonUtility.FromJsonOverwrite(jsonData, gData);
            }
            else
            {
                for (int i = 0; i < defaultGraphic.Length; i++)
                {
                    gData.graphics.Add(defaultGraphic[i]);
                }
                SaveDataToJson(gData);
            }
        }

    }

    public void SaveAllData() //다음 씬으로 넘어가기 전
    {
        Debug.Log("Save Data");

        inputData.keys = new List<KeyCode>();
        inputData.types = new List<string>();
        inputData.volumes = new List<float>();
        for (int i = 0; i < KeySetting.keys.Count; i++)
        {
            inputData.keys.Add(KeySetting.keys[(KeyAction)i]);
        }
        for (int i = 0; i < SoundSetting.volumes.Count; i++)
        {
            inputData.types.Add(defaultType[i]);
            inputData.volumes.Add(SoundSetting.volumes[defaultType[i]]);
        }
        SaveDataToJson(inputData);

        playerData.level = PlayerInfo.Instance.statusController.level;
        playerData.exp = PlayerInfo.Instance.statusController.exp;
        playerData.maxExp = PlayerInfo.Instance.statusController.maxExp;
        playerData.maxExpIncrese = PlayerInfo.Instance.statusController.maxExpIncrese;
        playerData.point = PlayerInfo.Instance.statusController.point;
        if (PlayerInfo.Instance.health <= 0) playerData.health = PlayerInfo.Instance.applyHealth;
        else playerData.health = PlayerInfo.Instance.health;
        playerData.maxHealth = PlayerInfo.Instance.maxHealth;
        playerData.defAmount = PlayerInfo.Instance.defAmount;
        playerData.initDamage = PlayerInfo.Instance.initDamage;
        playerData.criticalProb = PlayerInfo.Instance.criticalProb;
        playerData.criticalPercent = PlayerInfo.Instance.criticalPercent;
        playerData.acceptedQuest = PlayerInfo.Instance.questController.acceptedQuest;
        playerData.hpAddition = PlayerInfo.Instance.equipmentController.hpAddition;
        playerData.defAddition = PlayerInfo.Instance.equipmentController.defAddition;
        playerData.atkAddition = PlayerInfo.Instance.equipmentController.atkAddition;
        playerData.spdAddition = PlayerInfo.Instance.equipmentController.spdAddition;
        playerData.critProbAddition = PlayerInfo.Instance.equipmentController.critProbAddition;
        playerData.critPercentAddition = PlayerInfo.Instance.equipmentController.critPercentAddition;

        playerData.items.Clear();
        playerData.equipments.Clear();
        playerData.skills.Clear();

        for(int i = 0; i < 63; i++)
        {
            playerData.items.Add(new Item());
        }
        for (int i = 0; i < 6; i++)
        {
            playerData.equipments.Add(new Item());
        }
        for (int i = 0; i < 4; i++)
        {
            playerData.skills.Add("0_");
        }

        for (int i = 0; i < PlayerInfo.Instance.inventoryController.items.Count; i++)
        {
            playerData.items[i] = PlayerInfo.Instance.inventoryController.items[i];
        }

        for (int i = 0; i < PlayerInfo.Instance.equipmentController.equipments.Count; i++)
        {
            playerData.equipments[i] = PlayerInfo.Instance.equipmentController.equipments[i];
        }

        for(int i = 0; i < PlayerInfo.Instance.skillController.skills.Count; i++)
        {
            if(PlayerInfo.Instance.skillController.skills[i] != null)
            {
                playerData.skills[i] = i + "_" + PlayerInfo.Instance.skillController.skills[i].skillName;
            }
        }

        SaveDataToJson(playerData);

        graphicData.graphics = new List<int>();
        graphicData.graphics.Add(GraphicSetting.grahpics["Resolution"]);
        graphicData.graphics.Add(GraphicSetting.grahpics["Screen"]);
        graphicData.graphics.Add(GraphicSetting.grahpics["Pipeline"]);

        SaveDataToJson(graphicData);
    }

    public void LoadAllData() //다음 씬으로 넘어간 후
    {
        Debug.Log("Load Data");

        LoadDataFromJson(inputData);
        LoadDataFromJson(playerData);
        LoadDataFromJson(graphicData);

        for (int i = 0; i < inputData.keys.Count; i++)
        {
            KeySetting.keys[(KeyAction)i] = inputData.keys[i];
        }
        for (int i = 0; i < inputData.volumes.Count; i++)
        {
            SoundSetting.volumes[defaultType[i]] = inputData.volumes[i];
        }

        GraphicSetting.grahpics["Resolution"] = graphicData.graphics[0];
        GraphicSetting.grahpics["Screen"] = graphicData.graphics[1];
        GraphicSetting.grahpics["Pipeline"] = graphicData.graphics[2];

        PlayerInfo.Instance.statusController.level = playerData.level;
        PlayerInfo.Instance.statusController.exp = playerData.exp;
        PlayerInfo.Instance.statusController.maxExp = playerData.maxExp;
        PlayerInfo.Instance.statusController.maxExpIncrese = playerData.maxExpIncrese;
        PlayerInfo.Instance.statusController.point = playerData.point;
        PlayerInfo.Instance.health = playerData.health;
        PlayerInfo.Instance.maxHealth = playerData.maxHealth;
        PlayerInfo.Instance.defAmount = playerData.defAmount;
        PlayerInfo.Instance.initDamage = playerData.initDamage;
        PlayerInfo.Instance.criticalProb = playerData.criticalProb;
        PlayerInfo.Instance.criticalPercent = playerData.criticalPercent;
        PlayerInfo.Instance.questController.acceptedQuest = playerData.acceptedQuest;
        PlayerInfo.Instance.equipmentController.hpAddition = playerData.hpAddition;
        PlayerInfo.Instance.equipmentController.defAddition = playerData.defAddition;
        PlayerInfo.Instance.equipmentController.atkAddition = playerData.atkAddition;
        PlayerInfo.Instance.equipmentController.spdAddition = playerData.spdAddition;
        PlayerInfo.Instance.equipmentController.critProbAddition = playerData.critProbAddition;
        PlayerInfo.Instance.equipmentController.critPercentAddition = playerData.critPercentAddition;

        for (int i = 0; i < playerData.items.Count; i++)
        {
            PlayerInfo.Instance.inventoryController.items[i] = playerData.items[i];
        }

        for (int i = 0; i < playerData.equipments.Count; i++)
        {
            PlayerInfo.Instance.equipmentController.equipments[i] = playerData.equipments[i];
        }

        for(int i = 0; i < playerData.skills.Count; i++)
        {
            PlayerInfo.Instance.skillController.FindSkill(playerData.skills[i]);
        }
    }
}
