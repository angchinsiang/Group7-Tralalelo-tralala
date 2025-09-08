#if UNITY_2022_3_OR_NEWER
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;

namespace Compat.XRI
{
    public static class XRIInteractionUtil
    {
        /// <summary>
        /// 统一设置交互层，兼容 2.6.4 (value) 和 3.1.x (SetLayer)
        /// </summary>
        public static void SetInteractableLayerMask(UnityEngine.XR.Interaction.Toolkit.XRBaseInteractable it, int layerIndex)
        {
#if XRI_31
            // 3.1.x 有 SetLayer
            var mask = new InteractionLayerMask();
            mask.SetLayer(layerIndex, true);
            it.interactionLayers = mask;
#else
            // 2.6.4：InteractionLayerMask 其实是一个包装了 int 的 struct
            var mask = new InteractionLayerMask();
            mask.value = 1 << layerIndex;
            it.interactionLayers = mask;
#endif
        }
    }

    public static class XRIEventUtil
    {
        public static void BindGrabEvents(
            UnityEngine.XR.Interaction.Toolkit.XRGrabInteractable grab,
            UnityAction<SelectEnterEventArgs> onEnter,
            UnityAction<SelectExitEventArgs> onExit)
        {
            grab.selectEntered.AddListener(onEnter);
            grab.selectExited.AddListener(onExit);
        }

        public static void UnbindGrabEvents(
            UnityEngine.XR.Interaction.Toolkit.XRGrabInteractable grab,
            UnityAction<SelectEnterEventArgs> onEnter,
            UnityAction<SelectExitEventArgs> onExit)
        {
            grab.selectEntered.RemoveListener(onEnter);
            grab.selectExited.RemoveListener(onExit);
        }
    }
}
#endif
