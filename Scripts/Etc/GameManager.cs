using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : Singleton<GameManager> 
{
    public int floor;
    public bool isDungeon;
    public bool isGameStart = false;
    public bool isDataSet = false;
    public bool isLoadComplete = false;

    // Start is called before the first frame update
    void Start()
    {
        if (!PlayerPrefs.HasKey("FLOOR"))
        {
            floor = 1;
            PlayerPrefs.SetInt("FLOOR", 1);
        }
        else floor = PlayerPrefs.GetInt("FLOOR");
        SceneManager.LoadScene("ManagerScene", LoadSceneMode.Additive);
    }

    private void Update()
    {
        if(Input.GetKey(KeyCode.LeftShift))
        {
            floor = 1;
            PlayerPrefs.SetInt("FLOOR", 1);
        }
    }

    public void InitializeCanvas()
    {
        Canvas canvas = InventoryUI.Instance.transform.GetComponent<Canvas>();
        for(int i = 0; i < canvas.transform.childCount; i++)
        {
            if (canvas.transform.GetChild(i).name == "Title" || canvas.transform.GetChild(i).name == "BaseUI" || canvas.transform.GetChild(i).name == "Vignette" || canvas.transform.GetChild(i).name == "NotificationUI" || canvas.transform.GetChild(i).name == "BlackScreen")
            {
                canvas.transform.GetChild(i).gameObject.SetActive(true);
            }else
            {
                canvas.transform.GetChild(i).gameObject.SetActive(false);
            }
        }
    }

    public void OnStartButtonPressed()
    {
        StartCoroutine(StartButtonCoroutine());
        SoundManager.Instance.AudioInEvent("UI_Click");
    }

    public void OnOptionButtonPressed()
    {
        SoundManager.Instance.AudioInEvent("UI_Click");
        SettingManager.Instance.settingUI.SetActive(true);
    }

    public void OnQuitButtonPressed()
    {
        SoundManager.Instance.AudioInEvent("UI_Click");
        Application.Quit();
    }

    IEnumerator StartButtonCoroutine()
    {
        isGameStart = true;
        Image blackScreen = GameObject.Find("BlackScreen").GetComponent<Image>();
        blackScreen.color = new Color(0, 0, 0, 0);

        for (float i = 0; i < 0.5f; i += 0.01f)
        {
            blackScreen.color = new Color(0, 0, 0, blackScreen.color.a + 0.01f / 0.5f);
            yield return new WaitForSeconds(0.01f);
        }

        yield return new WaitForSecondsRealtime(0.5f);

        string scene = "LoadScene";
        SceneManager.LoadScene(scene);
        DontDestroyOnLoad(this);
    }
}
