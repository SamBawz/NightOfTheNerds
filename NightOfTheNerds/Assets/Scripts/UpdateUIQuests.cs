using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UpdateUIQuests : MonoBehaviour
{
    public List<RawImage> images;
    public List<Text> questsTxt;

    private void Start()
    {
        foreach(RawImage image in images)
        {
            image.enabled = false;
        }

        foreach (Text txt in questsTxt)
        {
            txt.text = "???";
        }
    }

    void Update()
    {
        int i = 0;
        foreach (Quests.Quest quest in Quests.quests)
        {
            if (quest.activated)
            {
                //Schrijf de quest.description op het scherm
                questsTxt[i].text = quest.description;
                if (quest.completed)
                {
                    //Check de checkbox
                    images[i].enabled = true;
                }
                i++;
            }           
        }
    }
}
