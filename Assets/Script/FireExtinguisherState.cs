using System;
using UnityEngine;

[DisallowMultipleComponent]
public class FireExtinguisherState : MonoBehaviour
{
    // ===== 全局共享（场景唯一） =====
    private static bool s_pinRemoved = false;
    private static bool s_isHeld = false;
    private static bool s_extraGate = true;   // 额外门禁(一般保持 true)

    public static bool PinRemoved => s_pinRemoved;
    public static bool IsHeld => s_isHeld;
    public static bool ExtraGate => s_extraGate;
    public static bool ReadyToSpray => s_pinRemoved && s_isHeld && s_extraGate;

    public static event Action OnStateChanged;

    // 开关：是否把 PinRemoved 设为“锁存，一旦为真就不再变回假”
    [SerializeField] private bool latchPinRemoved = true;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void InitStatics()
    {
        s_pinRemoved = false;
        s_isHeld = false;
        s_extraGate = true;
        OnStateChanged = null;
    }

    // —— 供其它脚本调用 —— //

    /// <summary>
    /// 设置“销已拔”。当 latchPinRemoved=true 时，只允许 false→true，一旦为真将忽略设为 false 的请求。
    /// </summary>
    public void SetPinRemoved(bool value)
    {
        if (latchPinRemoved)
        {
            if (value && !s_pinRemoved)
            {
                s_pinRemoved = true;
#if UNITY_EDITOR
                Debug.Log("[FE State] PinRemoved latched TRUE", this);
#endif
                OnStateChanged?.Invoke();
                SyncInspectorView();
            }
            // 如果 value=false 或本来就为 true：忽略
            return;
        }

        // 非锁存模式：正常双向设置
        if (s_pinRemoved == value) return;
        s_pinRemoved = value;
#if UNITY_EDITOR
        Debug.Log($"[FE State] PinRemoved = {s_pinRemoved}", this);
#endif
        OnStateChanged?.Invoke();
        SyncInspectorView();
    }

    /// <summary>抓取脚本调用：右手抓瓶身=true，松开=false（不锁存）</summary>
    public void SetHeld(bool value)
    {
        if (s_isHeld == value) return;
        s_isHeld = value;
#if UNITY_EDITOR
        Debug.Log($"[FE State] IsHeld = {s_isHeld}", this);
#endif
        OnStateChanged?.Invoke();
        SyncInspectorView();
    }

    /// <summary>可选：外部快速开/关总阀</summary>
    public void SetExtraGate(bool value)
    {
        if (s_extraGate == value) return;
        s_extraGate = value;
#if UNITY_EDITOR
        Debug.Log($"[FE State] ExtraGate = {s_extraGate}", this);
#endif
        OnStateChanged?.Invoke();
        SyncInspectorView();
    }

    /// <summary>
    /// 教学/重置用：强制把 PinRemoved 设回 false（即使 latch 开着也能复位）
    /// </summary>
    public static void ForceResetPin()
    {
        if (!s_pinRemoved) return;
        s_pinRemoved = false;
#if UNITY_EDITOR
        Debug.Log("[FE State] PinRemoved reset to FALSE (ForceResetPin)");
#endif
        OnStateChanged?.Invoke();
    }

    // —— 仅用于在 Inspector 中观察当前全局值 —— //
    [Header("（只读）全局状态显示")]
    [SerializeField] private bool _pinRemovedView;
    [SerializeField] private bool _isHeldView;
    [SerializeField] private bool _readyView;

    private void OnEnable()
    {
        SyncInspectorView();
        OnStateChanged += SyncInspectorView;
    }
    private void OnDisable()
    {
        OnStateChanged -= SyncInspectorView;
    }
    private void OnValidate()
    {
        if (Application.isPlaying) SyncInspectorView();
    }
    private void SyncInspectorView()
    {
        _pinRemovedView = s_pinRemoved;
        _isHeldView = s_isHeld;
        _readyView = ReadyToSpray;
    }

    [ContextMenu("Reset All (Global)")]
    private void ResetAllGlobal()
    {
        s_pinRemoved = false;
        s_isHeld = false;
        s_extraGate = true;
        OnStateChanged?.Invoke();
        SyncInspectorView();
    }
}
