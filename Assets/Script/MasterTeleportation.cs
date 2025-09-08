using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MasterTeleportation : MonoBehaviour
{
    public Transform tutorialPoint;
    public Transform GamePoint;
    public bool tutorialMode;
    public bool gameMode;

    void Start()
    {
        tutorialMode = true;
        gameMode = false;
    }

}
