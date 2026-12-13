using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace LabEscape.Interaction
{
    /// <summary>
    /// 손전등 빛을 받는 동안만 보이는 글씨 (UV 잉크).
    /// Flashlight 가 매 프레임 Illuminate() 를 호출하고, 빛이 떠나면 서서히 사라진다.
    /// </summary>
    public class HiddenMessage : MonoBehaviour
    {
        [SerializeField] TMP_Text text;
        [SerializeField] float fadeInSpeed = 4f;
        [SerializeField] float fadeOutSpeed = 1.5f;
        [SerializeField] float holdTime = 0.15f;
        [SerializeField] UnityEvent onFirstRevealed;

        float m_LastLitTime = -999f;
        float m_Alpha;
        bool m_EverRevealed;

        public bool EverRevealed => m_EverRevealed;
        public event Action FirstRevealed;

        void Awake()
        {
            ApplyAlpha(0f);
        }

        public void SetMessage(string message)
        {
            if (text != null)
                text.text = message;
        }

        public void Illuminate()
        {
            m_LastLitTime = Time.time;
            if (!m_EverRevealed)
            {
                m_EverRevealed = true;
                onFirstRevealed.Invoke();
                FirstRevealed?.Invoke();
            }
        }

        void Update()
        {
            var lit = Time.time - m_LastLitTime < holdTime;
            var speed = lit ? fadeInSpeed : fadeOutSpeed;
            var next = Mathf.MoveTowards(m_Alpha, lit ? 1f : 0f, speed * Time.deltaTime);
            if (!Mathf.Approximately(next, m_Alpha))
                ApplyAlpha(next);
        }

        void ApplyAlpha(float a)
        {
            m_Alpha = a;
            if (text != null)
                text.alpha = a;
        }
    }
}
