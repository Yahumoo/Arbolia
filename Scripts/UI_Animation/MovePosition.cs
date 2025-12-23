using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovePosition : MonoBehaviour
{
    Vector3 startPos;
    public Vector3 targetPos;
    public float moveTime;
    public float lerpSpeed;
    public bool isLerp;
    RectTransform rect;

    public void OnEnable()
    {
        startPos = transform.localPosition;
        rect = GetComponent<RectTransform>();
        StartCoroutine(MoveCoroutine());
    }

    IEnumerator MoveCoroutine()
    {
        for (float i = 0; i < moveTime; i += 0.01f)
        {
            if (isLerp) rect.anchoredPosition = Vector3.Lerp(rect.anchoredPosition, (Vector2)targetPos + rect.anchoredPosition, Time.deltaTime * lerpSpeed);
            else rect.anchoredPosition = rect.anchoredPosition + (Vector2)((targetPos - startPos) * 0.01f / moveTime);
            yield return new WaitForSeconds(0.01f);
        }
    }
}
