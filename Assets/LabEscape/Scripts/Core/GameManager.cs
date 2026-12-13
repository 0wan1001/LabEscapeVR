using System;
using System.Collections.Generic;
using LabEscape.Feedback;
using LabEscape.Puzzles;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace LabEscape.Core
{
    /// <summary>
    /// 컨텐츠 진행을 관리한다.
    /// Ready → (Start) → Stage 1..N 순서대로 퍼즐 활성화 → 모두 풀면 Cleared, 시간이 끝나면 Failed.
    /// 퍼즐은 PuzzleBase.Solved / MistakeMade 이벤트로만 GameManager 와 통신한다.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [Tooltip("진행 순서대로 나열한 단계(퍼즐) 목록")]
        [SerializeField] List<PuzzleBase> stages = new List<PuzzleBase>();
        [SerializeField] ScoreTimer scoreTimer;
        [SerializeField] SfxPlayer sfx;

        [Header("이벤트")]
        [SerializeField] UnityEvent onGameStarted;
        [SerializeField] UnityEvent onGameCleared;
        [SerializeField] UnityEvent onGameFailed;

        public GameState State { get; private set; } = GameState.Ready;
        public int CurrentStageIndex { get; private set; } = -1;
        public int StageCount => stages.Count;
        public ScoreTimer ScoreTimer => scoreTimer;

        public PuzzleBase CurrentStage =>
            CurrentStageIndex >= 0 && CurrentStageIndex < stages.Count ? stages[CurrentStageIndex] : null;

        public event Action<GameState> StateChanged;
        /// <summary>(단계 번호 0-based, 해당 퍼즐)</summary>
        public event Action<int, PuzzleBase> StageChanged;
        /// <summary>힌트를 요청했을 때 보여줄 문장.</summary>
        public event Action<string> HintShown;

        void Awake()
        {
            if (scoreTimer == null)
                Debug.LogError($"{nameof(GameManager)}: ScoreTimer 참조가 비어 있습니다.", this);

            for (var i = 0; i < stages.Count; i++)
            {
                if (stages[i] == null)
                {
                    Debug.LogError($"{nameof(GameManager)}: stages[{i}] 가 비어 있습니다.", this);
                    continue;
                }
                stages[i].Solved += OnStageSolved;
                stages[i].MistakeMade += OnStageMistake;
            }
        }

        void OnEnable()
        {
            if (scoreTimer != null)
                scoreTimer.TimeUp += OnTimeUp;
        }

        void OnDisable()
        {
            if (scoreTimer != null)
                scoreTimer.TimeUp -= OnTimeUp;
        }

        void OnDestroy()
        {
            foreach (var stage in stages)
            {
                if (stage == null) continue;
                stage.Solved -= OnStageSolved;
                stage.MistakeMade -= OnStageMistake;
            }
        }

        void Start()
        {
            scoreTimer?.ResetAll();
            SetState(GameState.Ready);
        }

        /// <summary>시작 패널의 Start 버튼에서 호출.</summary>
        public void StartGame()
        {
            if (State != GameState.Ready)
                return;

            scoreTimer.ResetAll();
            scoreTimer.StartTimer();
            SetState(GameState.Playing);
            sfx?.PlayUnlock();
            onGameStarted.Invoke();
            AdvanceTo(0);
        }

        /// <summary>HUD 의 Hint 버튼에서 호출. 현재 단계의 힌트를 보여주고 감점한다.</summary>
        public void RequestHint()
        {
            if (State != GameState.Playing || CurrentStage == null)
                return;

            scoreTimer.AddHint();
            sfx?.PlayClick();
            HintShown?.Invoke(CurrentStage.HintText);
        }

        /// <summary>결과 패널의 Restart 버튼에서 호출.</summary>
        public void Restart()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        void AdvanceTo(int index)
        {
            CurrentStageIndex = index;
            var stage = CurrentStage;
            StageChanged?.Invoke(index, stage);
            stage?.Activate();
        }

        void OnStageSolved(PuzzleBase puzzle)
        {
            if (State != GameState.Playing || puzzle != CurrentStage)
                return;

            scoreTimer.AddStageClear();
            sfx?.PlaySuccess();

            if (CurrentStageIndex + 1 < stages.Count)
                AdvanceTo(CurrentStageIndex + 1);
            else
                FinishGame(GameState.Cleared);
        }

        void OnStageMistake(PuzzleBase puzzle)
        {
            if (State != GameState.Playing)
                return;

            scoreTimer.AddMistake();
            sfx?.PlayFail();
        }

        void OnTimeUp()
        {
            if (State == GameState.Playing)
                FinishGame(GameState.Failed);
        }

        void FinishGame(GameState result)
        {
            scoreTimer.StopTimer();
            SetState(result);

            if (result == GameState.Cleared)
                onGameCleared.Invoke();
            else
            {
                sfx?.PlayFail();
                onGameFailed.Invoke();
            }
        }

        void SetState(GameState next)
        {
            State = next;
            StateChanged?.Invoke(next);
        }
    }
}
