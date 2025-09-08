using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Anchor : MonoBehaviour
{

    [SerializeField] private MasterTeleportation masterTeleportationScript;

    // Start is called before the first frame update
    void Start()
    {
        {
            transform.position = masterTeleportationScript.tutorialPoint.position;
            transform.rotation = masterTeleportationScript.tutorialPoint.rotation;
            masterTeleportationScript.tutorialMode = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        // if (masterTeleportationScript.tutorialMode)
        // {
        //     transform.position = masterTeleportationScript.tutorialPoint.position;
        // }
    }

    public void resetPosition()
    {
        transform.position = masterTeleportationScript.tutorialPoint.position;

    }
}
