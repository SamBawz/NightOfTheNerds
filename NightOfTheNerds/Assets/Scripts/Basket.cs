using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Basket : MonoBehaviour
{
    GameObject[] cotton;
    float dist;
    int cottonCount = 0;

    // Start is called before the first frame update.
    void Start()
    {
        cotton = GameObject.FindGameObjectsWithTag("Cotton");
    }

    // Update is called once per frame
    void Update()
    {
        cottonCount = 0;
        foreach (GameObject cotton in cotton)
        {
            dist = Vector3.Distance(cotton.transform.position, transform.position);
            if (dist < 1)
            {
                cottonCount++;
            }
        }

        if(cottonCount >= 4)
        {
            //Complete quest and play dialogue
            Quests.quests[3].completed = true;
            Audio.instance.sounds[3].playSound();
        }
    }
}
