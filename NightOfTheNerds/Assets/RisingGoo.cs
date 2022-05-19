using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RisingGoo : MonoBehaviour
{
    // Start is called before the first frame update.
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        //if (transform.position.y < 23.66)
        if (transform.position.y < 23.8)
        {
            transform.Translate(Vector3.up * Time.deltaTime, Space.World);

            //Complete quest and play sound
            Quests.quests[4].completed = true;
            Audio.instance.sounds[4].playSound();
        }
    }
}
