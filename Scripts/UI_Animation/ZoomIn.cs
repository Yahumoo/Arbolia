using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ZoomIn : MonoBehaviour
{
    Vector3 startScale;
    public Vector3 targetScale;
    public float zoomInTime;
    public bool isLerp;

    public void OnEnable()
    {
        StartCoroutine(ZoomInCoroutine());
    }

    IEnumerator ZoomInCoroutine()
    {
        startScale = transform.localScale;
        for (float i = 0; i < zoomInTime; i += 0.01f)
        {
            if (isLerp) transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * zoomInTime * 2);
            else transform.localScale += (targetScale - transform.localScale) * 0.01f / zoomInTime;
            yield return new WaitForSeconds(0.01f);
        }
    }
}
