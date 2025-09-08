using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(XRGrabInteractable), typeof(Rigidbody))]
public class Pull_Pin : MonoBehaviour
{
    [Header("原位(插着时)")] public Transform home;        // PinHome
    [Header("拉出多少米算拔掉")] public float detachDistance = 0.06f;
    [Header("一抓就掉?")] public bool detachImmediately = false;
    [Header("可选：灭火器状态")] public FireExtinguisherState state;

    [Header("拉环/销子上的碰撞体(都拖进来)")]
    public Collider[] pinColliders;            // pull_rig_low / pin_low
    [Header("瓶身碰撞体(用于忽略/恢复碰撞)")]
    public Collider[] parentBodyColliders;     // 瓶身 Capsule/Box 等

    XRGrabInteractable grab;
    Rigidbody rb;
    bool detached;

    // ✅ 抓住它的“手/控制器”
    IXRSelectInteractor currentInteractor;

    void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();

        // ✅ 不再强制设置 pinColliders 为 Trigger
        foreach (var pc in pinColliders)
            foreach (var bc in parentBodyColliders)
                if (pc && bc) Physics.IgnoreCollision(pc, bc, true);

        rb.isKinematic = true;
        rb.useGravity = false;
        if (home) transform.SetPositionAndRotation(home.position, home.rotation);

        grab.selectEntered.AddListener(OnSelectEntered);
        grab.selectExited.AddListener(OnSelectExited);
    }

    void OnDestroy()
    {
        if (grab != null)
        {
            grab.selectEntered.RemoveListener(OnSelectEntered);
            grab.selectExited.RemoveListener(OnSelectExited);
        }
    }

    void OnSelectEntered(SelectEnterEventArgs args)
    {
        currentInteractor = args.interactorObject;   // IXRSelectInteractor
        if (detachImmediately) ForceExitThenDrop();
        // 非“立刻掉”模式：保持触发器+运动学，等拉远再掉
    }

    void OnSelectExited(SelectExitEventArgs args)
    {
        currentInteractor = null;
    }

    void LateUpdate()
    {
        if (detached) return;

        // 插着 & 未被抓 → 每帧锁在原位，防漂移
        if (!grab.isSelected && home)
            transform.SetPositionAndRotation(home.position, home.rotation);

        if (!detachImmediately && grab.isSelected && home)
        {
            if (Vector3.Distance(transform.position, home.position) > detachDistance)
                ForceExitThenDrop();
        }
    }

    void ForceExitThenDrop()
    {
        var mgr = grab.interactionManager;
        if (mgr != null && currentInteractor != null)
            mgr.SelectExit(currentInteractor, grab); // (IXRSelectInteractor, IXRSelectInteractable)

        DetachAndDrop();
    }

    void DetachAndDrop()
    {
        if (detached) return;
        detached = true;

        // 变实体 & 恢复与瓶身的碰撞
        foreach (var c in pinColliders) if (c) c.isTrigger = false;
        foreach (var pc in pinColliders)
            foreach (var bc in parentBodyColliders)
                if (pc && bc) Physics.IgnoreCollision(pc, bc, false);

        transform.SetParent(null, true);
        rb.isKinematic = false;
        rb.useGravity = true;
        rb.AddForce(transform.forward * 0.8f + Vector3.up * 0.2f, ForceMode.Impulse);

        grab.enabled = false;
        if (state) state.SetPinRemoved(true);
    }
}
