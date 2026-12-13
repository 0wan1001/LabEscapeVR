using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace LabEscape.Interaction
{
    /// <summary>
    /// 잡을 수 있는 물건이 바닥 아래로 떨어지거나 너무 멀리 날아가면 처음 위치로 되돌린다.
    /// 진행 불가 상황(열쇠 아이템 분실)을 막는다.
    /// </summary>
    [RequireComponent(typeof(XRGrabInteractable), typeof(Rigidbody))]
    public class ItemRespawner : MonoBehaviour
    {
        [SerializeField] float killHeight = -2f;
        [SerializeField] float maxDistanceFromStart = 25f;
        [SerializeField] float checkInterval = 0.5f;

        XRGrabInteractable m_Grab;
        Rigidbody m_Body;
        Vector3 m_StartPos;
        Quaternion m_StartRot;
        float m_NextCheck;

        void Awake()
        {
            m_Grab = GetComponent<XRGrabInteractable>();
            m_Body = GetComponent<Rigidbody>();
            m_StartPos = transform.position;
            m_StartRot = transform.rotation;
        }

        void Update()
        {
            if (Time.time < m_NextCheck) return;
            m_NextCheck = Time.time + checkInterval;

            if (m_Grab.isSelected) return;

            var pos = transform.position;
            if (pos.y < killHeight || (pos - m_StartPos).sqrMagnitude > maxDistanceFromStart * maxDistanceFromStart)
                Respawn();
        }

        public void Respawn()
        {
            if (!m_Body.isKinematic)
            {
                m_Body.linearVelocity = Vector3.zero;
                m_Body.angularVelocity = Vector3.zero;
            }
            transform.SetPositionAndRotation(m_StartPos, m_StartRot);
        }
    }
}
