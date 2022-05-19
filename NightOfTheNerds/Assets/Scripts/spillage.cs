using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spillage : MonoBehaviour
{
    bool spilled = false;
    public GameObject goo;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Mathf.Abs(Vector3.Dot(transform.up, Vector3.down)) < 0.125f)
        {
            // Barrel is primarily neither up nor down, within 1/8 of a 90 degree rotation.
            if (!spilled)
            {
                spilled = true;
                //Vector3 position = new Vector3(transform.position.x - 10, 20, transform.position.z - 10);
                Vector3 position = new Vector3(transform.position.x - 5, 20, transform.position.z - 5);
                Instantiate(goo, position, goo.transform.rotation);
            }
        }
    }
}