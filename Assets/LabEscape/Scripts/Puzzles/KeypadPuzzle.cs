using System;
using LabEscape.Interaction;
using UnityEngine;
using UnityEngine.Events;

namespace LabEscape.Puzzles
{
    /// <summary>
    /// 3단계: 어두운 방 벽의 숨은 코드(손전등으로만 보임)를 찾아 키패드에 입력한다.
    /// 코드는 매 플레이 무작위 4자리. 입력 UI(KeypadPanel)는 이 클래스의 공개 메서드만 호출한다.
    /// </summary>
    public class KeypadPuzzle : PuzzleBase
    {
        [SerializeField] HiddenMessage hiddenCode;
        [SerializeField, Range(3, 6)] int codeLength = 4;
        [SerializeField] UnityEvent<string> onDisplayChanged;

        string m_Code;
        string m_Input = "";

        public string Display { get; private set; } = "잠김";
        public bool CanInput => IsActive;
        /// <summary>표시 문자열, 상태(0 보통, 1 성공, -1 실패)</summary>
        public event Action<string, int> DisplayChanged;

        void Awake()
        {
            var rng = new System.Random();
            var chars = new char[codeLength];
            for (var i = 0; i < codeLength; i++)
                chars[i] = (char)('0' + rng.Next(0, 10));
            m_Code = new string(chars);

            if (hiddenCode != null)
                hiddenCode.SetMessage($"비밀번호\n{m_Code}");
            else
                Debug.LogError($"{nameof(KeypadPuzzle)}: hiddenCode 참조가 비어 있습니다.", this);
        }

        void Start() => SetDisplay("잠김", 0);

        protected override void OnPuzzleActivated()
        {
            m_Input = "";
            SetDisplay(Mask(), 0);
        }

        public void PressDigit(int digit)
        {
            if (!IsActive || m_Input.Length >= codeLength) return;
            m_Input += Mathf.Clamp(digit, 0, 9).ToString();
            SetDisplay(Mask(), 0);
        }

        public void Backspace()
        {
            if (!IsActive || m_Input.Length == 0) return;
            m_Input = m_Input.Substring(0, m_Input.Length - 1);
            SetDisplay(Mask(), 0);
        }

        public void Submit()
        {
            if (!IsActive) return;

            if (m_Input == m_Code)
            {
                SetDisplay("열림", 1);
                CompletePuzzle();
            }
            else
            {
                m_Input = "";
                SetDisplay("틀렸습니다", -1);
                ReportMistake();
            }
        }

        string Mask()
        {
            var s = m_Input;
            for (var i = m_Input.Length; i < codeLength; i++) s += "_";
            return string.Join(" ", s.ToCharArray());
        }

        void SetDisplay(string text, int status)
        {
            Display = text;
            onDisplayChanged.Invoke(text);
            DisplayChanged?.Invoke(text, status);
        }
    }
}
