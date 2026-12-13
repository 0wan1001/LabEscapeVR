using System;
using System.Collections;
using LabEscape.Feedback;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace LabEscape.Interaction
{
    /// <summary>
    /// 손가락으로 눌러(Poke) 쓰는 물리 버튼. XRSimpleInteractable 의 Select 를 "눌림"으로 본다.
    /// 눌리면 캡이 들어갔다 나오고, 진동과 소리를 내고, Pressed 이벤트를 보낸다.
    /// </summary>
    [RequireComponent(typeof(XRSimpleInteractable))]
    public class PokeButton : MonoBehaviour
    {
        [SerializeField] int buttonId;
        [SerializeField] Transform cap;
        [SerializeField] Renderer capRenderer;
        [SerializeField] Color baseColor = Color.white;
        [SerializeField] float pressDepth = 0.012f;
        [SerializeField] float cooldown = 0.35f;
        [SerializeField] SfxPlayer sfx;
        [SerializeField] UnityEvent onPressed;

        XRSimpleInteractable m_Interactable;
        Vector3 m_CapRest;
        float m_LastPress = -999f;
        Coroutine m_Flash;

        public int ButtonId => buttonId;
        public Color BaseColor => baseColor;
        public event Action<PokeButton> Pressed;

        void Awake()
        {
            m_Interactable = GetComponent<XRSimpleInteractable>();
            if (cap != null) m_CapRest = cap.localPosition;
            RendererTint.SetBaseColor(capRenderer, baseColor);
        }

        void OnEnable() => m_Interactable.selectEntered.AddListener(OnSelectEntered);
        void OnDisable() => m_Interactable.selectEntered.RemoveListener(OnSelectEntered);

        void OnSelectEntered(SelectEnterEventArgs args)
        {
            if (Time.time - m_LastPress < cooldown)
                return;
            m_LastPress = Time.time;

            XRHaptics.Pulse(args.interactorObject, 0.5f, 0.06f);
            sfx?.PlayClick();
            if (cap != null) StartCoroutine(PressRoutine());

            onPressed.Invoke();
            Pressed?.Invoke(this);
        }

        IEnumerator PressRoutine()
        {
            var down = m_CapRest - Vector3.up * pressDepth;
            for (float t = 0; t < 1f; t += Time.deltaTime / 0.06f)
            {
                cap.localPosition = Vector3.Lerp(m_CapRest, down, t);
                yield return null;
            }
            for (float t = 0; t < 1f; t += Time.deltaTime / 0.15f)
            {
                cap.localPosition = Vector3.Lerp(down, m_CapRest, t);
                yield return null;
            }
            cap.localPosition = m_CapRest;
        }

        /// <summary>정답/오답 표시용으로 잠깐 다른 색으로 빛난다.</summary>
        public void Flash(Color color, float duration = 0.4f)
        {
            if (!isActiveAndEnabled) return;
            if (m_Flash != null) StopCoroutine(m_Flash);
            m_Flash = StartCoroutine(FlashRoutine(color, duration));
        }

        IEnumerator FlashRoutine(Color color, float duration)
        {
            RendererTint.SetLamp(capRenderer, color, 1.5f);
            yield return new WaitForSeconds(duration);
            RendererTint.SetBaseColor(capRenderer, baseColor);
            RendererTint.SetEmission(capRenderer, Color.black);
            m_Flash = null;
        }
    }
}
