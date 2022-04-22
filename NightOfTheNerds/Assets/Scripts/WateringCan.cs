using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WateringCan : MonoBehaviour
{
    int waterLevel = 0;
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
        if (dist < 5)
        {
            waterLevel = 1500;
        }
        
        
        //Check rotatie x tussen 30 en 100 graden
        if (transform.rotation.x < 0 && waterLevel > 0)
        {
            if (!waterParticles.isPlaying)
            {
                waterParticles.Play();
            }
            waterLevel--;
        }
        else if (!waterParticles.isStopped)
        {
            waterParticles.Stop();
        }
    }
}
