using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class SoundManager : Singleton<SoundManager>
{
    public Dictionary<string, AudioSource> sounds = new Dictionary<string, AudioSource>();
    public AudioMixer mixer;
    public AudioMixerGroup[] groups;

    [SerializeField] public AudioClip[] preloadSounds;

    protected override void Awake()
    {
        base.Awake();
    }

    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < preloadSounds.Length; i++)
        {
            GameObject obj = new GameObject(preloadSounds[i].name);
            AudioSource source = Instantiate(obj, Vector3.zero, Quaternion.identity, transform).AddComponent<AudioSource>();
            source.clip = preloadSounds[i];
            if (preloadSounds[i].name.Contains("BGM"))
            {
                source.outputAudioMixerGroup = groups[0];
            }
            else if (preloadSounds[i].name.Contains("VFX"))
            {
                source.outputAudioMixerGroup = groups[1];
            }
            else if (preloadSounds[i].name.Contains("UI"))
            {
                source.outputAudioMixerGroup = groups[2];
            }
            else if (preloadSounds[i].name.Contains("VOICE"))
            {
                source.outputAudioMixerGroup = groups[3];
            }

            if (preloadSounds[i].name.Contains("LOOP")) source.loop = true;
            sounds.Add(preloadSounds[i].name, source);
            Destroy(obj);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void AudioInEvent(string _name)
    {
        sounds[_name].Play();
    }

    public void FadeInAppliedSound(string _name)
    {
        StartCoroutine(FadeInSound(_name));
    }

    public void FadeOutAppliedSound(string _name)
    {
        StartCoroutine(FadeOutSound(_name));
    }

    IEnumerator FadeInSound(string _name)
    {
        sounds[_name].volume = 0;
        sounds[_name].Play();
        for (float i = 0; i < 3; i += 0.01f)
        {
            sounds[_name].volume += 0.01f / 3;
            yield return new WaitForSeconds(0.01f);
        }
        sounds[_name].volume = 1;
    }

    IEnumerator FadeOutSound(string _name)
    {
        sounds[_name].volume = 1;

        for (float i = 0; i < 3; i += 0.01f)
        {
            sounds[_name].volume -= 0.01f / 3;
            yield return new WaitForSeconds(0.01f);
        }
        sounds[_name].volume = 0;
    }
}
