using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NotificationObject : MonoBehaviour
{
    public void Notification(Quest quest)
    {
        StopAllCoroutines();
        StartCoroutine(NotificationCoroutine(quest));
    }

    IEnumerator NotificationCoroutine(Quest quest)
    {
        GetComponent<RectTransform>().anchoredPosition = new Vector2(-1175, 467.5f);
        transform.Find("Title").GetComponent<TMPro.TextMeshProUGUI>().text = "Äù½ºÆ® " + (quest.process == QuestProcessing.Complete ? "¿Ï·á" : quest.process == QuestProcessing.Rewarding ? "º¸»ó È¹µæ °¡´É" : "¼ö¶ô");
        transform.Find("QuestName").GetComponent<TMPro.TextMeshProUGUI>().text = quest.questName;
        transform.Find("ProcessingIcon").gameObject.SetActive(quest.process == QuestProcessing.Processing);
        transform.Find("CompleteIcon").gameObject.SetActive(quest.process == QuestProcessing.Complete || quest.process == QuestProcessing.Rewarding);

        while(GetComponent<RectTransform>().anchoredPosition.x < -751)
        {
            GetComponent<RectTransform>().anchoredPosition = Vector2.Lerp(GetComponent<RectTransform>().anchoredPosition, new Vector2(-750, 467.5f), Time.deltaTime * 8);
            yield return null;
        }
        GetComponent<RectTransform>().anchoredPosition = new Vector2(-750, 467.5f);
        yield return new WaitForSeconds(3f);

        while (GetComponent<RectTransform>().anchoredPosition.x > -1174)
        {
            GetComponent<RectTransform>().anchoredPosition = Vector2.Lerp(GetComponent<RectTransform>().anchoredPosition, new Vector2(-1175, 467.5f), Time.deltaTime * 8);
            yield return null;
        }
        GetComponent<RectTransform>().anchoredPosition = new Vector2(-1175, 467.5f);
    }
}
