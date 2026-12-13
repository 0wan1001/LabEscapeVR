using UnityEngine;

namespace LabEscape.Locomotion
{
    /// <summary>
    /// 머리(카메라)가 벽을 뚫고 지나가지 못하게 막는다.
    /// 스틱 이동은 CharacterController 가 막아 주지만, 실제로 걸어서 움직이거나
    /// 키보드 시뮬레이터로 머리를 움직이면 충돌 없이 벽을 통과한다.
    /// 머리가 벽에 닿으면 그만큼 XR Origin 을 반대로 밀어 머리를 벽 앞에 붙잡아 둔다.
    /// </summary>
    [DefaultExecutionOrder(10000)]
    public class HeadCollisionBlocker : MonoBehaviour
    {
        [SerializeField, Tooltip("XR Origin 의 카메라")] Transform head;
        [SerializeField, Tooltip("밀어낼 XR Origin")] Transform origin;
        [SerializeField, Tooltip("머리 충돌 반지름 (m)")] float headRadius = 0.15f;
        [SerializeField, Tooltip("벽과 남겨 둘 간격 (m)")] float skin = 0.02f;
        [SerializeField, Tooltip("벽으로 취급할 레이어")] LayerMask wallLayers = ~0;

        readonly RaycastHit[] m_Hits = new RaycastHit[16];
        // 지난 프레임 머리 위치 (XR Origin 기준 좌표). 순간이동·회전으로 Origin 이 움직여도 그대로 따라간다.
        Vector3 m_LastHeadLocal;
        bool m_HasLast;

        void Awake()
        {
            if (head == null || origin == null)
            {
                Debug.LogError($"{name}: HeadCollisionBlocker 의 head / origin 참조가 비어 있습니다.", this);
                enabled = false;
            }
        }

        void OnEnable() => m_HasLast = false;

        void LateUpdate()
        {
            var current = head.position;
            if (!m_HasLast)
            {
                Remember(current);
                return;
            }

            // 순간이동·스틱 이동·회전으로 Origin 이 움직인 만큼은 이동 기능이 충돌을 처리한다.
            // 여기서는 그 뒤에 남는 "머리 자체의 움직임"(실제로 걷기, 시뮬레이터 이동)만 검사한다.
            var start = origin.TransformPoint(m_LastHeadLocal);
            var delta = current - start;
            var distance = delta.magnitude;
            if (distance > 0.0001f)
            {
                var direction = delta / distance;
                var count = Physics.SphereCastNonAlloc(start, headRadius, direction, m_Hits, distance,
                    wallLayers, QueryTriggerInteraction.Ignore);

                var allowed = distance;
                var blocked = false;
                for (var i = 0; i < count; i++)
                {
                    var hit = m_Hits[i];
                    // 들고 다니는 물건(리지드바디)은 벽이 아니다. 시작부터 겹친 경우(distance 0)도 무시한다.
                    if (hit.collider.attachedRigidbody != null || hit.distance <= 0f)
                        continue;
                    if (hit.distance < allowed)
                    {
                        allowed = hit.distance;
                        blocked = true;
                    }
                }

                if (blocked)
                {
                    var target = start + direction * Mathf.Max(0f, allowed - skin);
                    origin.position += target - current;
                    current = target;
                }
            }

            Remember(current);
        }

        void Remember(Vector3 headPos)
        {
            m_LastHeadLocal = origin.InverseTransformPoint(headPos);
            m_HasLast = true;
        }
    }
}
