using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PredictionObject : MonoBehaviour
{
    public float firstDuration;
    public float duration;
    public float lastDuration;
    Material mat;

    // Start is called before the first frame update
    void Start()
    {
        Destroy(gameObject, 5);
        StartCoroutine(PredictionCoroutine());
    }

    IEnumerator PredictionCoroutine()
    {
        mat = GetComponent<Renderer>().material;
        mat.color = new Color(mat.color.r, mat.color.g, mat.color.b, 0);

        float firstTime = 0;
        while (firstTime < firstDuration)
        {
            float finalTime = firstTime / firstDuration;
            mat.color = new Color(mat.color.r, mat.color.g, mat.color.b, 0 + finalTime);
            firstTime += Time.unscaledDeltaTime;
            yield return null;
        }

        mat.color = new Color(mat.color.r, mat.color.g, mat.color.b, 1);
        yield return new WaitForSecondsRealtime(duration);

        float lastTime = lastDuration;
        while (lastTime > 0)
        {
            float finalTime = lastTime / lastDuration;
            mat.color = new Color(mat.color.r, mat.color.g, mat.color.b, finalTime);
            lastTime -= Time.unscaledDeltaTime;
            yield return null;
        }

        mat.color = new Color(mat.color.r, mat.color.g, mat.color.b, 0);
    }
}
