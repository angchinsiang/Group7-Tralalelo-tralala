using UnityEngine;
using UnityEngine.InputSystem;

public class ExtinguisherSmokeXRToggle : MonoBehaviour
{
    [Header("Smoke")]
    public GameObject smokeRoot;                  // 拖 ExtinguisherSmoke（建议默认 Inactive）

    [Header("XR Input (drag an action, e.g. RightHand/Activate)")]
    public InputActionReference toggleAction;     // 从 .inputactions 里拖一个 Action

    [Header("Behavior")]
    public bool holdToSpray = false;              // 勾=按住喷；不勾=按一下切换

    // 可留着做 Inspector 对齐，但不再用于门禁（门禁走全局 static）
    public FireExtinguisherState state;

    private ParticleSystem ps;
    private bool isOn = false;

    void Awake()
    {
        if (smokeRoot)
        {
            ps = smokeRoot.GetComponent<ParticleSystem>();
            smokeRoot.SetActive(false);
        }
    }

    void OnEnable()
    {
        if (toggleAction != null && toggleAction.action != null)
        {
            if (holdToSpray)
            {
                toggleAction.action.started += OnStarted;   // 按下→开（若全局门禁通过）
                toggleAction.action.canceled += OnCanceled;  // 松开→关
            }
            else
            {
                toggleAction.action.performed += OnPerformed; // 边沿切换（若全局门禁通过）
            }
            toggleAction.action.Enable();
        }
        // 订阅全局状态变化（拔回销/松手时自动关）
        FireExtinguisherState.OnStateChanged += OnGlobalStateChanged;
    }

    void OnDisable()
    {
        if (toggleAction != null && toggleAction.action != null)
        {
            toggleAction.action.performed -= OnPerformed;
            toggleAction.action.started -= OnStarted;
            toggleAction.action.canceled -= OnCanceled;
            toggleAction.action.Disable();
        }
        FireExtinguisherState.OnStateChanged -= OnGlobalStateChanged;
    }

    private void OnPerformed(InputAction.CallbackContext _)
    {
        if (PassGate()) Set(!isOn);
    }

    private void OnStarted(InputAction.CallbackContext _)
    {
        if (PassGate()) Set(true);
    }

    private void OnCanceled(InputAction.CallbackContext _)
    {
        Set(false);
    }

    // ★ 改成用全局 static 门禁
    private bool PassGate() => FireExtinguisherState.ReadyToSpray;

    // 全局状态一变（例如 PinRemoved=false 或 IsHeld=false）就自动关掉
    private void OnGlobalStateChanged()
    {
        if (isOn && !FireExtinguisherState.ReadyToSpray)
            Set(false);
    }

    private void Set(bool on)
    {
        if (!smokeRoot || isOn == on) return;

        isOn = on;
        smokeRoot.SetActive(on);

        if (ps)
        {
            if (on) ps.Play(true);
            else ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
#if UNITY_EDITOR
        Debug.Log($"[ExtinguisherSmokeXRToggle] {(on ? "ON" : "OFF")} (GlobalGate={FireExtinguisherState.ReadyToSpray})", this);
#endif
    }
}
