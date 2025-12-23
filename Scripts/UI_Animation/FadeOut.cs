using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FadeOut : MonoBehaviour
{
    public float stayTime;
    public float fadeOutTime;
    TextMeshProUGUI text;

    public void OnEnable()
    {
        text = GetComponent<TextMeshProUGUI>();
        StartCoroutine(FadeOutCoroutine());
    }

    IEnumerator FadeOutCoroutine()
    {
        yield return new WaitForSeconds(stayTime);

        text.color = new Color(text.color.r, text.color.g, text.color.b, 1);
        for (float i = 0; i < fadeOutTime; i += 0.01f)
        {
            text.color = new Color(text.color.r, text.color.g, text.color.b, text.color.a - 0.01f / fadeOutTime);
            yield return new WaitForSeconds(0.01f);
        }
        Destroy(gameObject);
    }
}
