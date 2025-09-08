using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

[DisallowMultipleComponent]
public class RightHandFEHeldUpdater : MonoBehaviour
{
    [Header("拖同一只灭火器的 FireExtinguisherState")]
    public FireExtinguisherState state;

    [Header("只认这个可抓物体（瓶身的 XRGrabInteractable）")]
    public XRBaseInteractable targetInteractable;

    [Header("可选：打印调试日志")]
    public bool debugLog = false;

    private XRBaseInteractor interactor;     // 右手的 Interactor（本脚本所在物体）
    private bool holdingTarget = false;

    void Reset()
    {
        interactor = GetComponent<XRBaseInteractor>();
    }

    void Awake()
    {
        if (!interactor) interactor = GetComponent<XRBaseInteractor>();
        if (!interactor)
        {
            Debug.LogError("[RightHandFEHeldUpdater] 未找到 XRBaseInteractor，请把脚本挂在右手的 Interactor 上。", this);
        }
    }

    void OnEnable()
    {
        if (interactor != null)
        {
            interactor.selectEntered.AddListener(OnSelectEntered);
            interactor.selectExited.AddListener(OnSelectExited);
        }
    }

    void OnDisable()
    {
        if (interactor != null)
        {
            interactor.selectEntered.RemoveListener(OnSelectEntered);
            interactor.selectExited.RemoveListener(OnSelectExited);
        }

        // 右手被禁用时，确保复位
        if (holdingTarget)
        {
            holdingTarget = false;
            if (state) state.SetHeld(false);
        }
    }

    private void OnSelectEntered(SelectEnterEventArgs args)
    {
        if (!state || !targetInteractable) return;

        // 只在“抓到的就是指定瓶身”时生效
        if (args.interactableObject != null &&
            args.interactableObject.transform == targetInteractable.transform)
        {
            holdingTarget = true;
            state.SetHeld(true);
            if (debugLog) Debug.Log("[RightHandFEHeldUpdater] RIGHT hand grabbed bottle -> IsHeld = true", this);
        }
        else
        {
            if (debugLog) Debug.Log($"[RightHandFEHeldUpdater] RIGHT hand grabbed other object: {args.interactableObject?.transform.name}", this);
        }
    }

    private void OnSelectExited(SelectExitEventArgs args)
    {
        if (!state || !targetInteractable) return;

        // 只在“松开的就是指定瓶身”时复位
        if (args.interactableObject != null &&
            args.interactableObject.transform == targetInteractable.transform)
        {
            holdingTarget = false;
            state.SetHeld(false);
            if (debugLog) Debug.Log("[RightHandFEHeldUpdater] RIGHT hand released bottle -> IsHeld = false", this);
        }
    }
}
