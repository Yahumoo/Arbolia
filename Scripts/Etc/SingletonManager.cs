using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SingletonManager : MonoBehaviour
{
    public GameObject[] obj;
    bool isObjectActive = true;

    // Update is called once per frame
    void Update()
    {
        if (GameManager.Instance.isLoadComplete)
        {
            if (!isObjectActive)
            {
                isObjectActive = true;
                for(int i = 0; i < obj.Length; i++)
                {
                    obj[i].SetActive(true);
                }
            }
        }
        else
        {
            if (isObjectActive)
            {
                isObjectActive = false;
                for (int i = 0; i < obj.Length; i++)
                {
                    obj[i].SetActive(false);
                }
            }
        }
    }
}
