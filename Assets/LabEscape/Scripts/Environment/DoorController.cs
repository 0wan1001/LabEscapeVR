using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace LabEscape.Environment
{
    /// <summary>위로 미끄러져 열리는 문. 문짝 콜라이더도 같이 움직여 통로가 열린다.</summary>
    public class DoorController : MonoBehaviour
    {
        [SerializeField] Transform doorPanel;
        [SerializeField] Vector3 openOffset = new Vector3(0f, 2.7f, 0f);
        [SerializeField] float duration = 1.5f;
        [SerializeField] UnityEvent onOpened;

        Vector3 m_ClosedPos;
        Coroutine m_Routine;

        public bool IsOpen { get; private set; }

        void Awake()
        {
            if (doorPanel == null) doorPanel = transform;
            m_ClosedPos = doorPanel.localPosition;
        }

        public void Open()
        {
            if (IsOpen) return;
            IsOpen = true;
            Move(m_ClosedPos + openOffset, onOpened);
        }

        public void Close()
        {
            if (!IsOpen) return;
            IsOpen = false;
            Move(m_ClosedPos, null);
        }

        void Move(Vector3 target, UnityEvent done)
        {
            if (m_Routine != null) StopCoroutine(m_Routine);
            m_Routine = StartCoroutine(MoveRoutine(target, done));
        }

        IEnumerator MoveRoutine(Vector3 target, UnityEvent done)
        {
            var start = doorPanel.localPosition;
            for (float t = 0; t < 1f; t += Time.deltaTime / duration)
            {
                doorPanel.localPosition = Vector3.Lerp(start, target, Mathf.SmoothStep(0f, 1f, t));
                yield return null;
            }
            doorPanel.localPosition = target;
            m_Routine = null;
            done?.Invoke();
        }
    }
}
