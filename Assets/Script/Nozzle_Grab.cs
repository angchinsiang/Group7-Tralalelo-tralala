using UnityEngine;

// using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(UnityEngine.XR.Interaction.Toolkit.XRGrabInteractable), typeof(Rigidbody))]
public class Nozzle_Grab : MonoBehaviour
{
    public Transform socket;     // 拖 NozzleHome
    public Transform hoseRoot;   // 拖 HoseRoot
    public float maxHoseLength = 0.6f; // 软管最大拉出长度(米)，0=不限制

    UnityEngine.XR.Interaction.Toolkit.XRGrabInteractable grab; Rigidbody rb; bool held;
    Vector3 relPos; Quaternion relRot;

    void Awake()
    {
        grab = GetComponent<UnityEngine.XR.Interaction.Toolkit.XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();
        if (!socket) { enabled = false; return; }

        // 记录与插槽的相对位姿
        relPos = socket.InverseTransformPoint(transform.position);
        relRot = Quaternion.Inverse(socket.rotation) * transform.rotation;

        SnapToSocket();

        grab.selectEntered.AddListener(_ => { held = true; rb.isKinematic = true; });
        grab.selectExited.AddListener(_ => { held = false; SnapToSocket(); });
    }

    void LateUpdate()
    {
        if (!held)
        {
            SnapToSocket();
        }
        else if (hoseRoot && maxHoseLength > 0f)
        {
            Vector3 v = transform.position - hoseRoot.position;
            if (v.magnitude > maxHoseLength)
                transform.position = hoseRoot.position + v.normalized * maxHoseLength;
        }
    }

    void SnapToSocket()
    {
        transform.position = socket.TransformPoint(relPos);
        transform.rotation = socket.rotation * relRot;
        rb.isKinematic = true;
        rb.useGravity = false;
    }
}
