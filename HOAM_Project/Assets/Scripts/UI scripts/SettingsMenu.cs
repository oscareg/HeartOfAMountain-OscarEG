using UnityEngine;
using UnityEngine.Audio;
using System.Collections;
using System.Collections.Generic;

public class SettingsMenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public AudioMixer audioMixer;

    public void SetVolume(float volume)
    {
        float dB;
        if(volume <= 0.0001f)
        {
            dB = -80f;
        }
        else
        {
            dB = Mathf.Log10(volume) * 20f;
        }
        audioMixer.SetFloat("Volume",volume);
    }
}
