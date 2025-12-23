using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SliderController : MonoBehaviour
{
    public string type;
    public Slider slider;
    public TMP_InputField inputField;

    bool foundObj = false;

    public void ChangeSound(float volume)
    {
        float v_string = volume * 100;
        float v_float = volume;

        inputField.text = v_string.ToString("F0");
        SoundSetting.volumes[type] = Mathf.Ceil(v_string) / 100;

        if (v_float <= 0.001f)
        {
            SoundManager.Instance.mixer.SetFloat(type, -60);
            return;
        }
        else SoundManager.Instance.mixer.SetFloat(type, Mathf.Ceil(Mathf.Log10(v_float) * 20 * 100) / 100);
    }

    public void ChangeSoundInput(string volume)
    {
        float v_float = float.Parse(volume);

        SoundManager.Instance.mixer.SetFloat(type, Mathf.Ceil(Mathf.Log10(v_float / 100) * 20 * 100) / 100);
        slider.value = v_float / 100;
        SoundSetting.volumes[type] = Mathf.Ceil(v_float * 100) / 100;
    }
}
