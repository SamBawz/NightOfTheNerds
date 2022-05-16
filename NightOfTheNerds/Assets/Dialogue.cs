using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Dialogue : MonoBehaviour
{
    public AudioSource GrannyDialogue;

    void Start()
    {
        GrannyDialogue = GetComponent<AudioSource> ();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player") {
            Debug.Log("hey");
            GrannyDialogue.Play();
        }

    }


}