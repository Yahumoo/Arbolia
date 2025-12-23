using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FadeIn : MonoBehaviour
{
    public float fadeInTime;
    public bool isImage;
    Image image;
    TextMeshProUGUI text;

    public void OnEnable()
    {
        if (isImage) image = GetComponent<Image>();
        else text = GetComponent<TextMeshProUGUI>();

        StartCoroutine(FadeInCoroutine());
    }

    IEnumerator FadeInCoroutine()
    {
        if (isImage)
        {
            image.color = new Color(image.color.r, image.color.g, image.color.b, 0);
            for (float i = 0; i < fadeInTime; i += 0.01f)
            {
                image.color = new Color(image.color.r, image.color.g, image.color.b, image.color.a + 0.01f / fadeInTime);
                yield return new WaitForSeconds(0.01f);
            }
        }
        else
        {
            text.color = new Color(text.color.r, text.color.g, text.color.b, 0);
            for (float i = 0; i < fadeInTime; i += 0.01f)
            {
                text.color = new Color(text.color.r, text.color.g, text.color.b, text.color.a + 0.01f / fadeInTime);
                yield return new WaitForSeconds(0.01f);
            }
        }
    }
}
