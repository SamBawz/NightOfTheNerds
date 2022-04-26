using UnityEngine;
using System.Collections;
using UnityEngine.XR.Interaction.Toolkit;


public class Footsteps : MonoBehaviour
{
    // Use this for initialization
    public CharacterController cc;
    public AudioSource source;
    public InputHelpers.Button test;
    public XRController controller;

    void Start()
    {
        cc = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (source.isPlaying == false)
        {
           if (CheckIfActivated(controller, test))
            {
                source.pitch = Random.Range(1, 2);
                source.Play();
            }/*
        else
        {
            source.Pause();
        }
        */
        }
    }

    public bool CheckIfActivated(XRController controller, InputHelpers.Button button)
    {
        InputHelpers.IsPressed(controller.inputDevice, button, out bool isActivated, 1);
        return isActivated;
    }
}