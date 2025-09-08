using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Extinguisher : MonoBehaviour
{
    // public Flame flameScripts;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit2, 1f))
        {
            
        }

        if (Physics.Raycast(ray, out RaycastHit hit, 4.5f) && hit.collider.TryGetComponent(out Flame flameScripts))
        {
            flameScripts.extinguish(0.2f * Time.deltaTime);
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawLine(Camera.main.transform.position, Camera.main.transform.position + Camera.main.transform.forward * 4.5f);
    }
}
