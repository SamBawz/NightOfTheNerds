using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CottonFarm : MonoBehaviour
{
    public GameObject portal;

    // Start is called before the first frame update
    void Start()
    {
        portal.SetActive(false);

        //Create all quests
        Quests.Quest quest_cotton_0 = new Quests.Quest("Praat met de boerin", true);
        Quests.Quest quest_cotton_1 = new Quests.Quest("Vul de gieter met water", false);
        Quests.Quest quest_cotton_2 = new Quests.Quest("Geef de planten water", false);
        Quests.Quest quest_cotton_3 = new Quests.Quest("Pluk 4 bollen katoen en stop ze in de mand", false);
        Quests.Quest quest_cotton_4 = new Quests.Quest("Haal de pesticiden uit de vaten", false);
        Quests.Quest quest_cotton_5 = new Quests.Quest("Eindig de werkdag en ga naar bed", false);

        Quests.quests[0].activated = true;
    }

    // Update is called once per frame.
    void Update()
    {
        if (Quests.questsCompleted >= 5)
        {
            //Activate portal
            Quests.quests[5].activated = true;
            portal.SetActive(true);
            Audio.instance.sounds[2].playSound();
        }

        /*
        foreach(Quests.Quest quest in Quests.quests)
        {
            if (quest.completed)
            {
                Debug.Log(quest.description);
            }
        }
        */
    }
}
