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
    }

    // Update is called once per frame
    void Update()
    {
        if(Quests.questsCompleted > 5)
        {
            //Activate portal
            portal.SetActive(true);
        }
    }
}
