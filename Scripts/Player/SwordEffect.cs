using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwordEffect : MonoBehaviour
{
    public GameObject slash1Effect;
    public GameObject slash2Effect;
    public GameObject slash3Effect;

    public void ActiveSlash1()
    {
        GameObject obj = Instantiate(slash1Effect, transform.position + Vector3.up * 1.82f, transform.rotation, transform);
        Destroy(obj, 2);
    }

    public void ActiveSlash2()
    {
        GameObject obj = Instantiate(slash2Effect, transform.position + Vector3.up * 1.2f, transform.rotation, transform);
        Destroy(obj, 2);
    }

    public void ActiveSlash3()
    {
        GameObject obj = Instantiate(slash3Effect, transform.position + Vector3.up * 1.8f, transform.rotation, transform);
        Destroy(obj, 2);
    }
}
