using System;
using UnityEngine;

namespace LabEscape.Core
{
    /// <summary>
    /// 제한 시간, 힌트 사용, 실수 횟수, 단계 클리어를 모아 점수와 등급을 계산한다.
    /// GameManager 가 호출만 하고, 계산 규칙은 이 클래스가 가진다.
    /// </summary>
    public class ScoreTimer : MonoBehaviour
    {
        [Header("시간")]
        [SerializeField, Min(30f)] float timeLimitSeconds = 600f;

        [Header("점수 규칙")]
        [SerializeField] int baseScore = 1000;
        [SerializeField] int stageClearBonus = 300;
        [SerializeField] int hintPenalty = 100;
        [SerializeField] int mistakePenalty = 30;
        [SerializeField] float pointsLostPerSecond = 1f;

        [Header("등급 기준")]
        [SerializeField, Tooltip("최우수")] int gradeS = 1600;
        [SerializeField, Tooltip("우수")] int gradeA = 1350;
        [SerializeField, Tooltip("보통")] int gradeB = 1000;

        bool m_Running;

        public float TimeLimit => timeLimitSeconds;
        public float Elapsed { get; private set; }
        public float Remaining => Mathf.Max(0f, timeLimitSeconds - Elapsed);
        public int HintsUsed { get; private set; }
        public int Mistakes { get; private set; }
        public int StagesCleared { get; private set; }
        public bool IsRunning => m_Running;

        public int Score =>
            Mathf.Max(0,
                baseScore
                + StagesCleared * stageClearBonus
                - Mathf.FloorToInt(Elapsed * pointsLostPerSecond)
                - HintsUsed * hintPenalty
                - Mistakes * mistakePenalty);

        public string Grade
        {
            get
            {
                var s = Score;
                if (s >= gradeS) return "최우수";
                if (s >= gradeA) return "우수";
                if (s >= gradeB) return "보통";
                return "노력 필요";
            }
        }

        /// <summary>점수 구성 요소(힌트, 실수, 클리어)가 바뀔 때.</summary>
        public event Action ScoreChanged;
        /// <summary>제한 시간이 끝났을 때 한 번.</summary>
        public event Action TimeUp;

        public void ResetAll()
        {
            m_Running = false;
            Elapsed = 0f;
            HintsUsed = 0;
            Mistakes = 0;
            StagesCleared = 0;
            ScoreChanged?.Invoke();
        }

        public void StartTimer() => m_Running = true;
        public void StopTimer() => m_Running = false;

        public void AddHint() { HintsUsed++; ScoreChanged?.Invoke(); }
        public void AddMistake() { Mistakes++; ScoreChanged?.Invoke(); }
        public void AddStageClear() { StagesCleared++; ScoreChanged?.Invoke(); }

        void Update()
        {
            if (!m_Running)
                return;

            Elapsed += Time.deltaTime;
            if (Elapsed >= timeLimitSeconds)
            {
                Elapsed = timeLimitSeconds;
                m_Running = false;
                TimeUp?.Invoke();
            }
        }

        public static string FormatTime(float seconds)
        {
            var t = Mathf.Max(0, Mathf.CeilToInt(seconds));
            return $"{t / 60:00}:{t % 60:00}";
        }
    }
}
