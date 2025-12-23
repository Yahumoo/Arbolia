using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LevelUpEffect : MonoBehaviour, IUpdatable
{
    private void OnEnable()
    {
        UpdateManager.Instance.Register(this);
        StartCoroutine(FadeCoroutine());
        StartCoroutine(MoveCoroutine());
    }

    private void OnDisable()
    {
        UpdateManager.Instance.Unregister(this);
    }
    public TextMeshPro text;

    private void Start()
    {
        
    }

    // Update is called once per frame
    public void OnUpdate()
    {
        transform.LookAt(PlayerInfo.Instance.freeLookCam.transform);
    }

    IEnumerator MoveCoroutine()
    {
        transform.localPosition = new Vector3(0, 5, 0);
        for (float i = 0; i < 2f; i += 0.01f)
        {
            text.transform.localScale = Vector3.Lerp(text.transform.localScale, new Vector3(1.2f, 1.2f, 1.2f), Time.deltaTime * 3);
            transform.localPosition = Vector3.Lerp(transform.localPosition, new Vector3(0, 7.5f, 0), Time.deltaTime * 3);
            yield return new WaitForSeconds(0.01f);
        }
    }

    IEnumerator FadeCoroutine()
    {
        text.color = new Color(text.color.r, text.color.g, text.color.b, 0);
        for (float i = 0; i < 0.25f; i += 0.01f)
        {
            text.color = new Color(text.color.r, text.color.g, text.color.b, text.color.a + 0.01f / 0.25f);
            yield return new WaitForSeconds(0.01f);
        }

        yield return new WaitForSeconds(0.75f);
        text.color = new Color(text.color.r, text.color.g, text.color.b, 1);
        for (float i = 0; i < 1f; i += 0.01f)
        {
            text.color = new Color(text.color.r, text.color.g, text.color.b, text.color.a - 0.01f / 0.2f);
            yield return new WaitForSeconds(0.01f);
        }
        transform.parent.gameObject.SetActive(false);
    }
}
