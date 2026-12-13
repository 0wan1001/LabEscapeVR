using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

namespace LabEscape.Locomotion
{
    /// <summary>
    /// 이동 방식 설정. 기본은 텔레포트 + 스냅 회전(멀미 최소화),
    /// 시작 패널의 토글로 연속 이동 / 부드러운 회전으로 바꿀 수 있다. 선택은 PlayerPrefs 에 저장한다.
    /// 왼손 스틱: 텔레포트 ↔ 연속 이동, 오른손 스틱: 스냅 회전 ↔ 부드러운 회전.
    /// </summary>
    public class LocomotionSettings : MonoBehaviour
    {
        [SerializeField] ControllerInputActionManager leftHand;
        [SerializeField] ControllerInputActionManager rightHand;
        [Tooltip("연속 이동 중 멀미 완화용 비네트 (연속 이동일 때만 켬)")]
        [SerializeField] GameObject comfortVignette;
        [SerializeField] bool defaultSmoothMove;
        [SerializeField] bool defaultSmoothTurn;

        const string k_MoveKey = "LabEscape.SmoothMove";
        const string k_TurnKey = "LabEscape.SmoothTurn";

        public bool SmoothMove { get; private set; }
        public bool SmoothTurn { get; private set; }
        public event Action Changed;

        void Awake()
        {
            if (leftHand == null || rightHand == null)
                Debug.LogError($"{nameof(LocomotionSettings)}: 컨트롤러 입력 관리자 참조가 비어 있습니다.", this);
        }

        void Start()
        {
            SmoothMove = PlayerPrefs.GetInt(k_MoveKey, defaultSmoothMove ? 1 : 0) == 1;
            SmoothTurn = PlayerPrefs.GetInt(k_TurnKey, defaultSmoothTurn ? 1 : 0) == 1;
            Apply();
        }

        public void SetSmoothMove(bool on)
        {
            SmoothMove = on;
            PlayerPrefs.SetInt(k_MoveKey, on ? 1 : 0);
            Apply();
        }

        public void SetSmoothTurn(bool on)
        {
            SmoothTurn = on;
            PlayerPrefs.SetInt(k_TurnKey, on ? 1 : 0);
            Apply();
        }

        void Apply()
        {
            if (leftHand != null)
            {
                leftHand.smoothMotionEnabled = SmoothMove;  // false 면 왼손 스틱 = 텔레포트
                leftHand.smoothTurnEnabled = false;
            }
            if (rightHand != null)
            {
                rightHand.smoothMotionEnabled = false;      // 오른손 스틱 앞 = 텔레포트
                rightHand.smoothTurnEnabled = SmoothTurn;
            }
            if (comfortVignette != null)
                comfortVignette.SetActive(SmoothMove || SmoothTurn);

            Changed?.Invoke();
        }
    }
}
