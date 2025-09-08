using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

[DisallowMultipleComponent]
[RequireComponent(typeof(UnityEngine.XR.Interaction.Toolkit.XRGrabInteractable))]
[RequireComponent(typeof(Rigidbody))]
public class GrabAsKinematicUpright : MonoBehaviour
{
    [Header("Optional: 自定义抓取点")]
    public Transform attachPoint;

    [Header("同一只灭火器的状态组件")]
    public FireExtinguisherState state;   // 不拖也行，脚本会在父层自动找

    private UnityEngine.XR.Interaction.Toolkit.XRGrabInteractable grab;
    private Rigidbody rb;

    void Reset()
    {
        rb = GetComponent<Rigidbody>();
        grab = GetComponent<UnityEngine.XR.Interaction.Toolkit.XRGrabInteractable>();
        if (!state) state = GetComponentInParent<FireExtinguisherState>();
    }

    void Awake()
    {
        grab = GetComponent<UnityEngine.XR.Interaction.Toolkit.XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();

        if (!state) state = GetComponentInParent<FireExtinguisherState>();
        if (attachPoint) grab.attachTransform = attachPoint;

        grab.selectEntered.AddListener(OnGrab);
        grab.selectExited.AddListener(OnRelease);
    }

    void OnDestroy()
    {
        if (grab != null)
        {
            grab.selectEntered.RemoveListener(OnGrab);
            grab.selectExited.RemoveListener(OnRelease);
        }
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        if (rb) rb.isKinematic = true;     // 抓住更稳
        if (state) state.SetHeld(true);    // ★ 抓住 -> IsHeld = true
#if UNITY_EDITOR
        Debug.Log("[grab_FE] IsHeld = true", this);
#endif
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        if (rb) rb.isKinematic = false;
        if (state) state.SetHeld(false);   // ★ 放开 -> IsHeld = false
#if UNITY_EDITOR
        Debug.Log("[grab_FE] IsHeld = false", this);
#endif
    }
}
