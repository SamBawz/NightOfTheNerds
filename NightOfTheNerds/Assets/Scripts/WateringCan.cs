using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WateringCan : MonoBehaviour
{
    bool filled = true;
    public GameObject well;
    public ParticleSystem waterParticles;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float dist = Vector3.Distance(well.transform.position, transform.position);
        if (dist < 1)
        {
            filled = true;
            print("Filled up!");
        }
        
        
        //Check rotatie x tussen 30 en 100 graden
        if (transform.rotation.x < 0 && filled)
        {
            if (!waterParticles.isPlaying)
            {
                waterParticles.Play();
            }
        }
        else if (!waterParticles.isStopped)
        {
            waterParticles.Stop();
        }
    }
}
