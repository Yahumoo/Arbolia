using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LoadSceneManager : MonoBehaviour
{ 
    public string nextScene;
    public Image blackScreenImage;
    public Image loadingImage;
    public Image loadingIcon;

    // Update is called once per frame
    void Start()
    {
        StartCoroutine(LoadScene());
    }

    public void Update()
    {
        loadingIcon.rectTransform.rotation =
            Quaternion.Lerp(loadingIcon.rectTransform.rotation, Quaternion.Euler(new Vector3(0,0, loadingIcon.rectTransform.eulerAngles.z - 100)), Time.deltaTime * 2);
    }

    IEnumerator LoadScene()
    {
        InventoryUI.Instance.transform.Find("BlackScreen").GetComponent<Image>().color = new Color(0, 0, 0, 0); //Fade 활성화
        GameManager.Instance.isLoadComplete = false;
        loadingImage.fillAmount = 0;
        nextScene = "Floor_" + GameManager.Instance.floor.ToString() + "_" + (GameManager.Instance.isDungeon ? "Dungeon" : "Field");
        StartCoroutine(BeforeSceneLoad()); //씬 로드 되기 전 데이터 저장 및 각종 설정

        AsyncOperation op = SceneManager.LoadSceneAsync(nextScene);
        op.allowSceneActivation = false;

        yield return new WaitForSeconds(0.5f);
        InventoryUI.Instance.transform.Find("BlackScreen").GetComponent<Image>().color = new Color(0, 0, 0, 1);
        float timer = 0f;
        while (!op.isDone)
        {
            yield return null;
            timer += Time.deltaTime;
            if (op.progress < 0.9f) //씬 로드 상태가 90% 미만일 때
            {
                loadingImage.fillAmount = Mathf.Lerp(loadingImage.fillAmount, op.progress, timer);
                if (loadingImage.fillAmount >= op.progress) timer = 0f;
            }
            else //씬 로드 상태가 90% 이상일 때
            {
                loadingImage.fillAmount = Mathf.Lerp(loadingImage.fillAmount, 1, timer);
                if(loadingImage.fillAmount >= 0.999f)
                {
                    StartCoroutine(FadeOut(op)); //여기에 op.allowSceneActivation = true로 다음 씬 이동
                    yield break;
                }
            }
        }
    }

    public IEnumerator BeforeSceneLoad() //데이터 저장, 플레이어 위치 못움직이게 고정, 인풋 금지, 페이드아웃 효과 적용
    {
        StartCoroutine(FadeIn());
        GameManager.Instance.isDataSet = true;
        yield return new WaitForSeconds(0.5f);

        DataManager.Instance.SaveAllData();
        yield return new WaitForSeconds(0.5f);

        BeforeSceneLoadSaving();
    }

    public void BeforeSceneLoadSaving()
    {
        PlayerInfo.Instance.GetComponent<Rigidbody>().isKinematic = true;
        //PlayerInfo.Instance.health = PlayerInfo.Instance.applyHealth;
        PlayerInfo.Instance.UpdateHealthBar();
        PlayerInfo.Instance.isDeath = false;
        PlayerInfo.Instance.transform.position = Vector3.zero;
        PlayerInfo.Instance.transform.rotation = Quaternion.Euler(Vector3.zero);
        GameManager.Instance.InitializeCanvas();
    }

    public IEnumerator FadeIn()
    {
        blackScreenImage.color = new Color(0, 0, 0, 1);
        blackScreenImage.gameObject.SetActive(true);

        for (float i = 0; i < 0.5f; i += 0.01f)
        {
            blackScreenImage.color = new Color(0, 0, 0, blackScreenImage.color.a - 0.01f / 0.5f);
            yield return new WaitForSeconds(0.01f);
        }

        blackScreenImage.color = new Color(0, 0, 0, 0);
        blackScreenImage.gameObject.SetActive(false);
    }

    public IEnumerator FadeOut(AsyncOperation op)
    {
        DataManager.Instance.LoadAllData();

        blackScreenImage.color = new Color(0, 0, 0, 0);
        blackScreenImage.gameObject.SetActive(true);

        for (float i = 0; i < 0.5f; i += 0.01f)
        {
            blackScreenImage.gameObject.SetActive(true);
            blackScreenImage.color = new Color(0, 0, 0, blackScreenImage.color.a + 0.01f / 0.5f);
            yield return new WaitForSeconds(0.01f);
        }
        blackScreenImage.color = new Color(0, 0, 0, 1);
        yield return new WaitForSeconds(0.2f);
        GameManager.Instance.isLoadComplete = true;
        op.allowSceneActivation = true;
    }
}
