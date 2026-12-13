using LabEscape.Core;
using LabEscape.Locomotion;
using UnityEngine;
using UnityEngine.UI;

namespace LabEscape.UI
{
    /// <summary>시작 패널: Start 버튼과 이동 방식 토글. 버튼 이벤트는 코드에서 연결한다.</summary>
    public class StartPanel : MonoBehaviour
    {
        [SerializeField] GameManager game;
        [SerializeField] LocomotionSettings locomotion;
        [SerializeField] Button startButton;
        [SerializeField] Toggle smoothMoveToggle;
        [SerializeField] Toggle smoothTurnToggle;

        void Awake()
        {
            startButton.onClick.AddListener(game.StartGame);
            smoothMoveToggle.onValueChanged.AddListener(locomotion.SetSmoothMove);
            smoothTurnToggle.onValueChanged.AddListener(locomotion.SetSmoothTurn);
        }

        void OnEnable()
        {
            locomotion.Changed += SyncToggles;
            SyncToggles();
        }

        void OnDisable() => locomotion.Changed -= SyncToggles;

        void OnDestroy()
        {
            startButton.onClick.RemoveListener(game.StartGame);
            smoothMoveToggle.onValueChanged.RemoveListener(locomotion.SetSmoothMove);
            smoothTurnToggle.onValueChanged.RemoveListener(locomotion.SetSmoothTurn);
        }

        void SyncToggles()
        {
            smoothMoveToggle.SetIsOnWithoutNotify(locomotion.SmoothMove);
            smoothTurnToggle.SetIsOnWithoutNotify(locomotion.SmoothTurn);
        }
    }
}
