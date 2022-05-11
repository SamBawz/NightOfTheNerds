using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class PlayPause : MonoBehaviour
{
  public VideoPlayer video;
    private void Awake()
    {
       // video = GetComponent<VideoPlayer>();
    }

    public void PlayVideo()
    {
        Debug.Log("test 124");
        video.Play();
        
    }

    public void PauseVideo()
    {
        Debug.Log("test 123");
        video.Pause();
        
    }
}
