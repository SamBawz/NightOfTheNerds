using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class granny : MonoBehaviour
{
    float dist;
    bool talked = false;

    // Start is called before the first frame update.
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        GameObject[] players;
        players = GameObject.FindGameObjectsWithTag("Player");

        foreach (GameObject player in players)
        {
            dist = Vector3.Distance(player.transform.position, transform.position);
            if (dist < 10)
            {
                Audio.instance.sounds[0].playSound();

                if (!talked)
                {
                    //Active quests
                    Quests.quests[0].completed = true;
                    Quests.quests[1].activated = true;
                    Quests.quests[3].activated = true;
                    Quests.quests[4].activated = true;

                    talked = true;
                }
            }
        }
    }
}