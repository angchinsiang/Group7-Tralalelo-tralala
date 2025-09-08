using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StaticAnchor : MonoBehaviour
{
    [SerializeField] private MasterTeleportation masterTeleportationScript;

    // Start is called before the first frame update
    void Start()
    {
        resetPosition();
    }

    void Update()
    {

    }

    public void resetPosition()
    {
        transform.position = masterTeleportationScript.tutorialPoint.position;
        masterTeleportationScript.gameMode = false;
        masterTeleportationScript.tutorialMode = true;

    }
    public void teleportToGamePoint()
    {
        transform.position = masterTeleportationScript.GamePoint.position;
        masterTeleportationScript.tutorialMode = false;
        masterTeleportationScript.gameMode = true;
    }
}
