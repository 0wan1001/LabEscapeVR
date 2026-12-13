using LabEscape.Feedback;
using LabEscape.Puzzles;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LabEscape.UI
{
    /// <summary>
    /// 문 옆 World Space 키패드. 컨트롤러 레이(또는 손가락)로 숫자를 누른다.
    /// 버튼 → KeypadPuzzle 호출, KeypadPuzzle.DisplayChanged → 화면 갱신.
    /// </summary>
    public class KeypadPanel : MonoBehaviour
    {
        [SerializeField] KeypadPuzzle puzzle;
        [Tooltip("인덱스 = 숫자 (0~9)")]
        [SerializeField] Button[] digitButtons = new Button[10];
        [SerializeField] Button backButton;
        [SerializeField] Button enterButton;
        [SerializeField] TMP_Text displayText;
        [SerializeField] CanvasGroup buttonsGroup;
        [SerializeField] SfxPlayer sfx;

        void Awake()
        {
            for (var i = 0; i < digitButtons.Length; i++)
            {
                var digit = i; // 클로저 캡처용
                digitButtons[i].onClick.AddListener(() => { sfx?.PlayClick(); puzzle.PressDigit(digit); });
            }
            backButton.onClick.AddListener(() => { sfx?.PlayClick(); puzzle.Backspace(); });
            enterButton.onClick.AddListener(puzzle.Submit);
        }

        void OnEnable()
        {
            puzzle.DisplayChanged += OnDisplayChanged;
            OnDisplayChanged(puzzle.Display, 0);
        }

        void OnDisable() => puzzle.DisplayChanged -= OnDisplayChanged;

        void Update()
        {
            // 3단계가 열렸을 때만 버튼이 눌리도록.
            var canInput = puzzle.CanInput;
            if (buttonsGroup != null && buttonsGroup.interactable != canInput)
            {
                buttonsGroup.interactable = canInput;
                buttonsGroup.alpha = canInput ? 1f : 0.4f;
            }
        }

        void OnDisplayChanged(string text, int status)
        {
            displayText.text = text;
            displayText.color = status > 0 ? new Color(0.4f, 1f, 0.5f)
                : status < 0 ? new Color(1f, 0.35f, 0.3f)
                : new Color(0.6f, 0.9f, 1f);
        }
    }
}
