using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WateringCan : MonoBehaviour
{
    public ParticleSystem waterParticles;
    public Material orginalMaterial;
    public Material isEmptyMaterial;
    public GameObject waterCube;

    int waterLevel = 0;
    int groundFertility = 0;
    public GameObject well;
    float dist;
    GameObject[] cottonPlants;
    Vector3 waterCubePosition;
    Quaternion WaterCubeRotation;
    bool waterCubeSpawned = false;

    // Start is called before the first frame update.
    void Start()
    {
        WaterCubeRotation = Quaternion.Euler(0, 0, 0);
        waterCubePosition = new Vector3(34.39f, 83.11f, 1.22f);
        cottonPlants = GameObject.FindGameObjectsWithTag("CottonPlant");
    }

    // Update is called once per frame
    void Update()
    {
        //Fill watering can when close to the well
        dist = Vector3.Distance(well.transform.position, transform.position);
        if (dist < 5)
        {
            waterLevel = 1500;
            GetComponent<MeshRenderer>().material = orginalMaterial;

            //Update quests
            Quests.quests[2].activated = true;
            Quests.quests[1].completed = true;
            Quests.quests[1].activated = false;
        }

        //Update material when can is empty
        if (waterLevel <= 0)
        {
            GetComponent<MeshRenderer>().material = isEmptyMaterial;
        }

        //Check rotation x between 30 and 100 degrees
        if (transform.rotation.x < 0 && waterLevel > 0)
        //if (Mathf.Abs(Vector3.Dot(transform.up, Vector3.down)) < 0.125f && waterLevel > 0)
        {
            //Play watering animation
            if (!waterParticles.isPlaying)
            {
                waterParticles.Play();
            }
            //Decide distance between the watering can and every cotton plant while watering
            foreach (GameObject cottonplant in cottonPlants)
            {
                dist = Vector3.Distance(cottonplant.transform.position, transform.position);
                if (dist < 4)
                {
                    groundFertility++;
                }
            }
            //Remove water from can
            //TURNED OFF FOR NOW
            //waterLevel--;
        }
        else if (!waterParticles.isStopped)
        {
            //Stop watering animation
            waterParticles.Stop();
        }

        //Spawn water cube
        if (groundFertility > 100)
        {
            if(!waterCubeSpawned)
            {
                waterCubeSpawned = true;
                Instantiate(waterCube, waterCubePosition, WaterCubeRotation);
            }

            //Play sound and complete quests
            Quests.quests[2].completed = true;
            Audio.instance.sounds[1].playSound();
        }
    }
}
