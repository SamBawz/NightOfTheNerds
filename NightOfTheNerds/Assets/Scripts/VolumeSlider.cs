using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VolumeSlider : MonoBehaviour
{
    public Slider slider;
    public List<AudioSource> audioSources;

    void Start()
    {
        ChangeVolume();
    }

    public void ChangeVolume()
    {
        foreach(AudioSource audio in audioSources)
        {
            audio.volume = slider.value;
        }
    }
}
