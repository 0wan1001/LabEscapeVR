using LabEscape.Core;
using UnityEngine;

namespace LabEscape.UI
{
    /// <summary>
    /// 게임 상태에 따라 어떤 패널을 보일지 정한다.
    /// Ready: 시작 패널 / Playing: 손목 HUD / Cleared·Failed: 결과 패널(플레이어 앞에 배치).
    /// </summary>
    public class UIPanelSwitcher : MonoBehaviour
    {
        [SerializeField] GameManager game;
        [SerializeField] GameObject startPanel;
        [SerializeField] GameObject hudPanel;
        [SerializeField] GameObject resultPanel;
        [Tooltip("결과 패널을 띄울 기준 (보통 Main Camera)")]
        [SerializeField] Transform viewer;
        [SerializeField] float resultDistance = 1.6f;

        void OnEnable()
        {
            if (game != null) game.StateChanged += OnStateChanged;
        }

        void OnDisable()
        {
            if (game != null) game.StateChanged -= OnStateChanged;
        }

        void Start()
        {
            if (game != null) OnStateChanged(game.State);
        }

        void OnStateChanged(GameState state)
        {
            SetActive(startPanel, state == GameState.Ready);
            SetActive(hudPanel, state == GameState.Playing);

            var finished = state == GameState.Cleared || state == GameState.Failed;
            if (finished) PlaceInFrontOfViewer(resultPanel.transform);
            SetActive(resultPanel, finished);
        }

        void PlaceInFrontOfViewer(Transform panel)
        {
            if (viewer == null || panel == null) return;
            var forward = Vector3.ProjectOnPlane(viewer.forward, Vector3.up);
            if (forward.sqrMagnitude < 0.01f) forward = Vector3.forward;
            forward.Normalize();
            var pos = viewer.position + forward * resultDistance;
            pos.y = viewer.position.y;
            panel.SetPositionAndRotation(pos, Quaternion.LookRotation(forward, Vector3.up));
        }

        static void SetActive(GameObject go, bool on)
        {
            if (go != null && go.activeSelf != on) go.SetActive(on);
        }
    }
}
