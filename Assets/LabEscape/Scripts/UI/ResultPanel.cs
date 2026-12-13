using LabEscape.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LabEscape.UI
{
    /// <summary>결과 패널: 성공/실패, 시간, 힌트, 실수, 점수, 등급, 다시 하기.</summary>
    public class ResultPanel : MonoBehaviour
    {
        [SerializeField] GameManager game;
        [SerializeField] TMP_Text titleText;
        [SerializeField] TMP_Text detailText;
        [SerializeField] TMP_Text gradeText;
        [SerializeField] Button restartButton;

        void Awake() => restartButton.onClick.AddListener(game.Restart);
        void OnDestroy() => restartButton.onClick.RemoveListener(game.Restart);

        void OnEnable()
        {
            var s = game.ScoreTimer;
            var cleared = game.State == GameState.Cleared;

            titleText.text = cleared ? "탈출 성공!" : "시간 초과";
            titleText.color = cleared ? new Color(0.4f, 1f, 0.5f) : new Color(1f, 0.4f, 0.35f);
            detailText.text =
                $"걸린 시간<pos=55%>{ScoreTimer.FormatTime(s.Elapsed)}\n" +
                $"해결한 단계<pos=55%>{s.StagesCleared}/{game.StageCount}\n" +
                $"힌트 사용<pos=55%>{s.HintsUsed}회\n" +
                $"실수<pos=55%>{s.Mistakes}회\n" +
                $"<b>점수<pos=55%>{s.Score}</b>";
            gradeText.text = cleared ? s.Grade : "-";
        }
    }
}
