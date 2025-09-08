using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LocationReset : MonoBehaviour
{

    //Fire Extinguisher Reset!!!

    
    public Transform resetPoint;
    // Start is called before the first frame update
    public void ResetPosition()
    {
        transform.position = resetPoint.position;
        transform.rotation = resetPoint.rotation;
    }
    public void OriginalPosition()
    {
        transform.position = transform.position;
        transform.rotation = transform.rotation;
    }
}
