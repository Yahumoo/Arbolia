using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;
using System.Text.RegularExpressions;
using System.Runtime;
using TMPro;

public enum KeyAction
{
    FORWARD,
    LEFT,
    BACKWARD,
    RIGHT,
    ROLL,
    ATTACK,
    SKILL1,
    SKILL2,
    SKILL3,
    SKILL4,
    INTERACTION,
    QUICKSLOT1,
    QUICKSLOT2,
    QUICKSLOT3,
    QUICKSLOT4,
    STATUS_UI,
    INVENTORY_UI,
    SKILL_UI,
    QUEST_UI,
    CREATE_UI
}

public static class KeySetting { public static Dictionary<KeyAction, KeyCode> keys = new Dictionary<KeyAction, KeyCode>(); }
public static class SoundSetting { public static Dictionary<string, float> volumes = new Dictionary<string, float>(); }
public static class GraphicSetting { public static Dictionary<string, int> grahpics = new Dictionary<string, int>(); }

public class InputManager : Singleton<InputManager>, IUpdatable
{
    private void OnEnable()
    {
        UpdateManager.Instance.Register(this);
        UpdateManager.Instance.m_Register(this);
    }

    private void OnDisable()
    {
        UpdateManager.Instance.Unregister(this);
        UpdateManager.Instance.m_Unregister(this);
    }

    public delegate void OnKeyChange();
    public OnKeyChange onKeyChange;

    public TextMeshProUGUI[] quickKeysText;
    public TextMeshProUGUI[] skillKeysText;

    public GameObject controlContent;
    public GameObject graphicContent;
    public GameObject soundContent;

    public Button[] keyButtons;
    public TMP_Dropdown[] grahpicDrops;
    public SliderController[] soundObjs;
    [SerializeField] List<RenderPipelineAsset> pipelines;
    bool foundObj = false;
    int key = -1;

    private void Start()
    {
        onKeyChange += KeyUpdate;
        StartCoroutine(InitializeUI());
    }

    private void OnGUI()
    {
        Event keyEvent = Event.current;

        if (keyEvent.keyCode == KeyCode.Escape) {
            SettingManager.Instance.blockUI.SetActive(false);
            key = -1;
            return; 
        }

        if (keyEvent.isKey && key != -1)
        {
            if (KeySetting.keys.ContainsValue(keyEvent.keyCode))
            {
                for(int i = 0; i < KeySetting.keys.Count; i++)
                {
                    if(KeySetting.keys[(KeyAction)i] == keyEvent.keyCode)
                    {
                        KeySetting.keys[(KeyAction)i] = KeyCode.None;
                        string _name = Regex.Replace(KeySetting.keys[(KeyAction)i].ToString(), "(\\B[A-Z])", " $1");
                        keyButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = _name;
                        break;
                    }
                }
            }

            KeySetting.keys[(KeyAction)key] = keyEvent.keyCode;
            SettingManager.Instance.blockUI.SetActive(false);
            string keyName = Regex.Replace(KeySetting.keys[(KeyAction)key].ToString(), "(\\B[A-Z])", " $1");
            keyButtons[key].GetComponentInChildren<TextMeshProUGUI>().text = keyName;
            key = -1;
            onKeyChange.Invoke();
        }
        else if (keyEvent.type == EventType.MouseDown && key != -1)
        {
            if (keyEvent.button == 0)
            {
                if (KeySetting.keys.ContainsValue(KeyCode.Mouse0))
                {
                    for (int i = 0; i < KeySetting.keys.Count; i++)
                    {
                        if (KeySetting.keys[(KeyAction)i] == KeyCode.Mouse0)
                        {
                            KeySetting.keys[(KeyAction)i] = KeyCode.None;
                            string _name = Regex.Replace(KeySetting.keys[(KeyAction)i].ToString(), "(\\B[A-Z])", " $1");
                            keyButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = _name;
                            break;
                        }
                    }
                }
                KeySetting.keys[(KeyAction)key] = KeyCode.Mouse0;
            }
            else if (keyEvent.button == 1)
            {
                if (KeySetting.keys.ContainsValue(KeyCode.Mouse1))
                {
                    for (int i = 0; i < KeySetting.keys.Count; i++)
                    {
                        if (KeySetting.keys[(KeyAction)i] == KeyCode.Mouse1)
                        {
                            KeySetting.keys[(KeyAction)i] = KeyCode.None;
                            string _name = Regex.Replace(KeySetting.keys[(KeyAction)i].ToString(), "(\\B[A-Z])", " $1");
                            keyButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = _name;
                            break;
                        }
                    }
                }
                KeySetting.keys[(KeyAction)key] = KeyCode.Mouse1;
            }
            else if (keyEvent.button == 2) 
            {
                if (KeySetting.keys.ContainsValue(KeyCode.Mouse2))
                {
                    for (int i = 0; i < KeySetting.keys.Count; i++)
                    {
                        if (KeySetting.keys[(KeyAction)i] == KeyCode.Mouse2)
                        {
                            KeySetting.keys[(KeyAction)i] = KeyCode.None;
                            string _name = Regex.Replace(KeySetting.keys[(KeyAction)i].ToString(), "(\\B[A-Z])", " $1");
                            keyButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = _name;
                            break;
                        }
                    }
                }
                KeySetting.keys[(KeyAction)key] = KeyCode.Mouse2; 
            }
            SettingManager.Instance.blockUI.SetActive(false);
            string keyName = Regex.Replace(KeySetting.keys[(KeyAction)key].ToString(), "(\\B[A-Z])", " $1");
            keyButtons[key].GetComponentInChildren<TextMeshProUGUI>().text = keyName;
            key = -1;
            onKeyChange.Invoke();
        }
    }

    public void KeyUpdate()
    {
        for(int i = 0; i < 4; i++)
        {
            quickKeysText[i].text = KeySetting.keys[(KeyAction)i + 11].ToString();
            skillKeysText[i].text = KeySetting.keys[(KeyAction)i + 6].ToString();
        }
    }

    public void ChangeResolution(int value)
    {
        Screen.SetResolution(16 * (60 + value * 20), 9 * (60 + value * 20), Screen.fullScreen);
    }

    public void ChangeScreenMode(int value)
    {
        if (value == 0)
        {
            Screen.fullScreenMode = FullScreenMode.Windowed;
        }
        else if (value == 1)
        {
            Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
        }
    }


    public void ChangePipeline(int value)
    {
        QualitySettings.SetQualityLevel(value);
        QualitySettings.renderPipeline = pipelines[value];
    }

    public void ChangeKey(int index)
    {
        key = index;
        SettingManager.Instance.blockUI.SetActive(true);
        SoundManager.Instance.AudioInEvent("UI_Click");
    }

    public void OnUpdate()
    {
        if(GameObject.FindGameObjectWithTag("MainCanvas") != null && !foundObj)
        {
            foundObj = true;
            Transform settingUI = GameObject.FindGameObjectWithTag("MainCanvas").transform.Find("SettingUI");
            controlContent = settingUI.Find("Control Scroll View").Find("Viewport").Find("Content").gameObject;
            graphicContent = settingUI.Find("Graphic Scroll View").Find("Viewport").Find("Content").gameObject;
            soundContent = settingUI.Find("Sound Scroll View").Find("Viewport").Find("Content").gameObject;

            keyButtons = controlContent.GetComponentsInChildren<Button>();
            grahpicDrops = graphicContent.GetComponentsInChildren<TMP_Dropdown>();
            soundObjs = soundContent.GetComponentsInChildren<SliderController>();
        }
    }

    IEnumerator InitializeUI()
    {
        yield return new WaitForSeconds(0.25f);
        DataManager.Instance.LoadAllData();
        yield return new WaitForSeconds(0.25f);

        for (int i = 0; i < keyButtons.Length; i++)
        {
            string keyName = Regex.Replace(KeySetting.keys[(KeyAction)i].ToString(), "(\\B[A-Z])", " $1");
            keyButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = keyName;
        }

        ChangeResolution(GraphicSetting.grahpics["Resolution"]);
        ChangeScreenMode(GraphicSetting.grahpics["Screen"]);
        ChangePipeline(GraphicSetting.grahpics["Pipeline"]);

        grahpicDrops[0].value = GraphicSetting.grahpics["Resolution"];
        grahpicDrops[1].value = GraphicSetting.grahpics["Screen"];
        grahpicDrops[2].value = GraphicSetting.grahpics["Pipeline"];

        for (int i = 0; i < soundObjs.Length; i++)
        {
            soundObjs[i].slider = soundObjs[i].transform.GetComponentInChildren<Slider>();
            soundObjs[i].inputField = soundObjs[i].transform.GetComponentInChildren<TMP_InputField>();
            soundObjs[i].ChangeSoundInput((SoundSetting.volumes[soundObjs[i].type]).ToString());
        }

        onKeyChange.Invoke();
    }

    public void ResetSetting(string type)
    {
        if(type == "Key")
        {
            KeySetting.keys.Clear();
            for (int i = 0; i < keyButtons.Length; i++)
            {
                string keyName = Regex.Replace(DataManager.Instance.defaultKeys[i].ToString(), "(\\B[A-Z])", " $1");
                keyButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = keyName;
                KeySetting.keys[(KeyAction)i] = DataManager.Instance.defaultKeys[i];
            }
        }
        else if(type == "Graphic")
        {
            ChangeResolution(DataManager.Instance.defaultGraphic[0]);
            ChangeScreenMode(DataManager.Instance.defaultGraphic[1]);
            ChangePipeline(DataManager.Instance.defaultGraphic[2]);

            grahpicDrops[0].value = DataManager.Instance.defaultGraphic[0];
            grahpicDrops[1].value = DataManager.Instance.defaultGraphic[1];
            grahpicDrops[2].value = DataManager.Instance.defaultGraphic[2];
        }
        else if(type == "Sound")
        {
            for (int i = 0; i < soundObjs.Length; i++)
            {
                soundObjs[i].ChangeSoundInput(DataManager.Instance.defaultVolume[i].ToString());
            }
        }
    }
}

