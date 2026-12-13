using LabEscape.Core;
using LabEscape.Puzzles;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LabEscape.UI
{
    /// <summary>
    /// 왼손 손목 HUD: 현재 단계, 목표, 남은 시간, 점수, 힌트 버튼.
    /// </summary>
    public class HudPanel : MonoBehaviour
    {
        [SerializeField] GameManager game;
        [SerializeField] TMP_Text stageText;
        [SerializeField] TMP_Text objectiveText;
        [SerializeField] TMP_Text timerText;
        [SerializeField] TMP_Text scoreText;
        [SerializeField] TMP_Text hintText;
        [SerializeField] Button hintButton;
        [SerializeField] float warningSeconds = 60f;

        ScoreTimer m_Score;

        void Awake()
        {
            m_Score = game.ScoreTimer;
            hintButton.onClick.AddListener(game.RequestHint);
        }

        void OnEnable()
        {
            game.StageChanged += OnStageChanged;
            game.HintShown += OnHintShown;
            m_Score.ScoreChanged += RefreshScore;
            if (game.CurrentStage != null) OnStageChanged(game.CurrentStageIndex, game.CurrentStage);
            RefreshScore();
        }

        void OnDisable()
        {
            game.StageChanged -= OnStageChanged;
            game.HintShown -= OnHintShown;
            m_Score.ScoreChanged -= RefreshScore;
        }

        void OnDestroy() => hintButton.onClick.RemoveListener(game.RequestHint);

        void Update()
        {
            timerText.text = ScoreTimer.FormatTime(m_Score.Remaining);
            timerText.color = m_Score.Remaining <= warningSeconds ? new Color(1f, 0.35f, 0.3f) : Color.white;
            scoreText.text = $"점수 {m_Score.Score}";
        }

        void OnStageChanged(int index, PuzzleBase stage)
        {
            stageText.text = $"{index + 1}/{game.StageCount}단계  {stage.StageTitle}";
            objectiveText.text = stage.Objective;
            hintText.text = "";
        }

        void OnHintShown(string hint) => hintText.text = $"힌트: {hint}";

        void RefreshScore() => scoreText.text = $"점수 {m_Score.Score}";
    }
}
