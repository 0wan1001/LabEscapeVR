using LabEscape.Feedback;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace LabEscape.Interaction
{
    /// <summary>
    /// Hover 이벤트 반응: 손이나 레이가 올라가면 발광 + 이름표 표시 + 약한 진동.
    /// </summary>
    [RequireComponent(typeof(XRBaseInteractable))]
    public class HoverHighlighter : MonoBehaviour
    {
        [SerializeField] Renderer[] targetRenderers;
        [SerializeField] Color highlightEmission = new Color(0.35f, 0.35f, 0.25f);
        [Tooltip("Hover 중에만 켜지는 이름표 (선택)")]
        [SerializeField] GameObject tooltip;
        [SerializeField] bool hapticOnHover = true;

        XRBaseInteractable m_Interactable;

        void Awake()
        {
            m_Interactable = GetComponent<XRBaseInteractable>();
            if (targetRenderers == null || targetRenderers.Length == 0)
                targetRenderers = GetComponentsInChildren<Renderer>();
            SetHighlight(false);
        }

        void OnEnable()
        {
            m_Interactable.hoverEntered.AddListener(OnHoverEntered);
            m_Interactable.hoverExited.AddListener(OnHoverExited);
        }

        void OnDisable()
        {
            m_Interactable.hoverEntered.RemoveListener(OnHoverEntered);
            m_Interactable.hoverExited.RemoveListener(OnHoverExited);
        }

        void OnHoverEntered(HoverEnterEventArgs args)
        {
            // 소켓이 Hover 하는 경우는 강조하지 않는다 (플레이어 손일 때만).
            if (args.interactorObject is UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor)
                return;

            SetHighlight(true);
            if (hapticOnHover)
                XRHaptics.Pulse(args.interactorObject, 0.15f, 0.04f);
        }

        void OnHoverExited(HoverExitEventArgs args)
        {
            if (!HasPlayerHover())
                SetHighlight(false);
        }

        bool HasPlayerHover()
        {
            foreach (var interactor in m_Interactable.interactorsHovering)
                if (!(interactor is UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor))
                    return true;
            return false;
        }

        void SetHighlight(bool on)
        {
            foreach (var r in targetRenderers)
                RendererTint.SetEmission(r, on ? highlightEmission : Color.black);
            if (tooltip != null)
                tooltip.SetActive(on);
        }
    }
}
