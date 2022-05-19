using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Audio : MonoBehaviour
{
    GameObject soundGameObject;
    AudioSource audioSource;
    public Sound[] sounds;

    //System serializable is necessary to add sound objects to the sounds list from the unity editor.
    [System.Serializable]
    public class Sound
    {
        public AudioClip source;
        public bool isPlayed;

        public Sound(AudioClip audioSource)
        {
            source = audioSource;
            isPlayed = false;
        }

        public void playSound()
        {
            if (!instance.audioSource.isPlaying && !this.isPlayed)
            {
                instance.audioSource.PlayOneShot(this.source);
                this.isPlayed = true;
            }
        }
    }

    //Return an instance of Audio if none exists
    //This makes it so you can use public objects of this class in other scripts without the class being a static class
    //To call this instance from other scripts use " Audio.instance". For example: "Audio.instance.sounds[0].playSound();"
    private static Audio _instance;
    public static Audio instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = (Instantiate(Resources.Load("Audio")) as GameObject).GetComponent<Audio>();
            }
            return _instance;
        }
    }

    void Start()
    {
        //Create a gameobject that's gonna play sounds
        soundGameObject = new GameObject("sound");
        audioSource = soundGameObject.AddComponent<AudioSource>();
    }

    public static void resetAudio()
    {
        foreach(Sound audio in instance.sounds)
        {
            audio.isPlayed = false;
        }
    }
}