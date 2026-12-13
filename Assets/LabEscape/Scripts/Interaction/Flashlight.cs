using System;
using LabEscape.Feedback;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace LabEscape.Interaction
{
    /// <summary>
    /// 잡은 상태에서 트리거(Activate)를 당기면 켜지고/꺼지는 손전등.
    /// 켜져 있는 동안 빛이 닿는 HiddenMessage 를 드러낸다.
    /// </summary>
    [RequireComponent(typeof(XRGrabInteractable))]
    public class Flashlight : MonoBehaviour
    {
        [SerializeField] Light spotLight;
        [SerializeField] Renderer lensRenderer;
        [SerializeField] Transform beamOrigin;
        [SerializeField] float beamRange = 8f;
        [SerializeField] float beamRadius = 0.12f;
        [SerializeField] LayerMask revealMask = ~0;
        [SerializeField] SfxPlayer sfx;
        [SerializeField] UnityEvent<bool> onToggled;

        XRGrabInteractable m_Grab;
        bool m_IsOn;

        public bool IsOn => m_IsOn;
        public event Action<bool> Toggled;

        void Awake()
        {
            m_Grab = GetComponent<XRGrabInteractable>();
            if (beamOrigin == null) beamOrigin = transform;
            SetOn(false, null);
        }

        void OnEnable()
        {
            m_Grab.activated.AddListener(OnActivated);
            m_Grab.selectExited.AddListener(OnReleased);
        }

        void OnDisable()
        {
            m_Grab.activated.RemoveListener(OnActivated);
            m_Grab.selectExited.RemoveListener(OnReleased);
        }

        void OnActivated(ActivateEventArgs args)
        {
            SetOn(!m_IsOn, args.interactorObject);
        }

        void OnReleased(SelectExitEventArgs args)
        {
            // 내려놓으면 자동으로 끈다 (배터리 절약 연출).
            if (m_IsOn && !m_Grab.isSelected)
                SetOn(false, null);
        }

        void SetOn(bool on, UnityEngine.XR.Interaction.Toolkit.Interactors.IXRInteractor interactor)
        {
            var changed = on != m_IsOn;
            m_IsOn = on;
            if (spotLight != null) spotLight.enabled = on;
            RendererTint.SetEmission(lensRenderer, on ? new Color(1f, 0.95f, 0.7f) * 3f : Color.black);

            if (!changed) return;
            if (interactor != null) XRHaptics.Pulse(interactor, 0.3f, 0.05f);
            sfx?.PlayClick();
            onToggled.Invoke(on);
            Toggled?.Invoke(on);
        }

        void Update()
        {
            if (!m_IsOn) return;

            if (Physics.SphereCast(beamOrigin.position, beamRadius, beamOrigin.forward, out var hit,
                    beamRange, revealMask, QueryTriggerInteraction.Collide))
            {
                var message = hit.collider.GetComponentInParent<HiddenMessage>();
                if (message != null)
                    message.Illuminate();
            }
        }

        void OnDrawGizmosSelected()
        {
            var origin = beamOrigin != null ? beamOrigin : transform;
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(origin.position, origin.position + origin.forward * beamRange);
        }
    }
}
