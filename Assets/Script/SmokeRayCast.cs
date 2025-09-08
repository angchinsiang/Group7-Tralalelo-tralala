using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SmokeRayCast : MonoBehaviour
{
    public Flame flameScripts;
    public Transform smokePoint;
    
    
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit2))
        {
            Debug.Log("Hit " + hit2.collider.name);

        }
        if (Physics.Raycast(ray, out RaycastHit hit, 3f) && hit.collider.TryGetComponent(out Flame flameScripts))
        {
            flameScripts.extinguish(0.2f * Time.deltaTime);
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawLine(transform.position, transform.position + transform.forward * 3f);
    }
}
