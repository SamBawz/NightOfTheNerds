using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CottonFarm : MonoBehaviour
{
    public GameObject portal;

    // Start is called before the first frame update
    void Start()
    {
        //portal.SetActive(false);

        //Active relevant quests for scene
        foreach(Quests.Quest quest in Quests.quests)
        {
            if (quest.id == 1)
            {
                quest.activated = true;
            }
        }
    }

    // Update is called once per frame.
    void Update()
    {
        if(Quests.questsCompleted > 5)
        {
            //Activate portal
            portal.SetActive(true);
        }
    }
}
