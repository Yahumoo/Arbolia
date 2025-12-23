using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class InteractionUI : MonoBehaviour
{
    public Image blackScreenImage;
    public TextMeshProUGUI descriptionTxt;
    public GameObject InteractionObj;
    public GameObject titlePanel;

    private void Start()
    {
        
        //StartCoroutine(FadeInScreen());
    }

    public void OnPressYesBtn()
    {
        StartCoroutine(FadeOutScreen());
        PlayerInfo.Instance.canAttack = false;
        PlayerInfo.Instance.canMove = false;
        UIManager.Instance.activeInteraction = false;
    }

    public void OnPressNoBtn()
    {
        Cursor.lockState = CursorLockMode.Locked;
        PlayerInfo.Instance.canAttack = true;
        PlayerInfo.Instance.canMove = true;
        UIManager.Instance.activeInteraction = false;
    }

    public void OnReviveButtonClicked()
    {
        GameObject.FindGameObjectWithTag("MainCanvas").transform.Find("DeathUI").Find("Revive").gameObject.SetActive(false);
        AudioInEvent("UI_Click");
        StartCoroutine(ReviveButtonCoroutine());
    }

    IEnumerator ReviveButtonCoroutine()
    {
        GameManager.Instance.isDungeon = false;
        Image blackScreen = InventoryUI.Instance.transform.Find("BlackScreen").GetComponent<Image>();
        blackScreen.color = new Color(0, 0, 0, 0);
        blackScreen.gameObject.SetActive(true);

        for (float i = 0; i < 0.5f; i += 0.01f)
        {
            blackScreen.color = new Color(0, 0, 0, blackScreen.color.a + 0.02f);
            yield return new WaitForSeconds(0.01f);
        }

        yield return new WaitForSeconds(0.5f);

        SceneManager.LoadScene("LoadScene");
    }

    public IEnumerator FadeInScreen()
    {
        blackScreenImage.color = new Color(0, 0, 0, 1);
        blackScreenImage.gameObject.SetActive(true);
        
        yield return new WaitForSeconds(0.5f);

        yield return new WaitForSeconds(0.25f);
        PlayerInfo.Instance.inventoryController.onChangeItem.Invoke();
        GameObject.FindGameObjectWithTag("MainCanvas").GetComponent<SkillUI>().SkillImageSet();
        PlayerInfo.Instance.GetComponent<Rigidbody>().isKinematic = false;
        yield return new WaitForSeconds(0.25f);
        for (float i = 0; i < 0.5f; i += 0.01f)
        {
            blackScreenImage.color = new Color(0, 0, 0, blackScreenImage.color.a - 0.01f / 0.5f);
            yield return new WaitForSeconds(0.01f);
        }
        blackScreenImage.gameObject.SetActive(false);
        blackScreenImage.color = new Color(0, 0, 0, 1);
        StartCoroutine(TitleCoroutine());
    }

    public IEnumerator FadeOutScreen()
    {
        blackScreenImage.color = new Color(0, 0, 0, 0);
        blackScreenImage.gameObject.SetActive(true);
        
        for (float i = 0; i < 0.5f; i += 0.01f)
        {
            blackScreenImage.color = new Color(0, 0, 0, blackScreenImage.color.a + 0.01f / 0.5f);
            yield return new WaitForSeconds(0.01f);
        }
        GameManager.Instance.isDungeon = !GameManager.Instance.isDungeon;
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene("LoadScene");

    }

    IEnumerator TitleCoroutine()
    {
        titlePanel.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 80);
        titlePanel.GetComponentInChildren<TextMeshProUGUI>().text = " < Á¦ " + GameManager.Instance.floor + "°èÃþ " + (GameManager.Instance.isDungeon ? "´øÀü " : "") + "> ";
        yield return new WaitForSeconds(0.5f);

        float time = 0;
        while(time < 1f)
        {
            float finalTime = time / 1f;
            titlePanel.GetComponent<RectTransform>().sizeDelta = Vector2.Lerp(titlePanel.GetComponent<RectTransform>().sizeDelta, new Vector2(2000, 80), finalTime);
            time += Time.deltaTime;
            yield return null;
        }

        yield return new WaitForSeconds(3f);

        float _time = 0;
        while (_time < 1f)
        {
            float finalTime = _time / 1f;
            titlePanel.GetComponent<RectTransform>().sizeDelta = Vector2.Lerp(titlePanel.GetComponent<RectTransform>().sizeDelta, new Vector2(0, 80), finalTime);
            _time += Time.deltaTime;
            yield return null;
        }
        titlePanel.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 80);
    }

    public void AudioInEvent(string _name)
    {
        SoundManager.Instance.AudioInEvent(_name);
    } 
}
