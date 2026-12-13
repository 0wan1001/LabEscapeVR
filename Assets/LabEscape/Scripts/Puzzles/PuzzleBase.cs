using System;
using UnityEngine;
using UnityEngine.Events;

namespace LabEscape.Puzzles
{
    /// <summary>
    /// 모든 단계(퍼즐)의 공통 부모.
    /// GameManager 가 Activate() 로 단계를 열고, 자식 클래스는 조건을 만족하면 CompletePuzzle(),
    /// 틀리면 ReportMistake() 를 호출한다. 비활성 상태에서는 어떤 결과도 보고하지 않는다.
    /// </summary>
    public abstract class PuzzleBase : MonoBehaviour
    {
        [Header("단계 정보")]
        [SerializeField] string stageTitle = "단계";
        [SerializeField, TextArea] string objective = "";
        [SerializeField, TextArea] string hint = "";

        [Header("퍼즐 이벤트")]
        [SerializeField] UnityEvent onActivated;
        [SerializeField] UnityEvent onSolved;
        [SerializeField] UnityEvent onMistake;

        public string StageTitle => stageTitle;
        public string Objective => objective;
        public string HintText => hint;

        public bool IsActive { get; private set; }
        public bool IsSolved { get; private set; }

        public event Action<PuzzleBase> Solved;
        public event Action<PuzzleBase> MistakeMade;

        public void Activate()
        {
            if (IsActive || IsSolved)
                return;

            IsActive = true;
            onActivated.Invoke();
            OnPuzzleActivated();
        }

        /// <summary>단계가 열렸을 때. 이미 조건이 맞춰져 있는지 다시 검사하는 데 쓴다.</summary>
        protected virtual void OnPuzzleActivated() { }

        protected void CompletePuzzle()
        {
            if (!IsActive || IsSolved)
                return;

            IsSolved = true;
            IsActive = false;
            onSolved.Invoke();
            Solved?.Invoke(this);
        }

        protected void ReportMistake()
        {
            if (!IsActive)
                return;

            onMistake.Invoke();
            MistakeMade?.Invoke(this);
        }
    }
}
