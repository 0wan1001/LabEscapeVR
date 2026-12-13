using LabEscape.Feedback;
using LabEscape.Interaction;
using UnityEngine;

namespace LabEscape.Puzzles
{
    /// <summary>
    /// 2단계: 벽 힌트 보드에 표시된 색 순서를 "오른쪽에서 왼쪽으로" 읽어 버튼을 누른다.
    /// 순서는 매 플레이 무작위로 만들어진다. 틀리면 진행이 초기화되고 실수로 기록된다.
    /// </summary>
    public class ButtonSequencePuzzle : PuzzleBase
    {
        [SerializeField] PokeButton[] buttons;
        [SerializeField, Range(3, 6)] int sequenceLength = 4;
        [Tooltip("힌트 보드의 색 칸 (왼쪽→오른쪽). 정답은 오른쪽부터 읽는다.")]
        [SerializeField] Renderer[] hintSlots;
        [Tooltip("진행도 램프 (sequenceLength 개)")]
        [SerializeField] Renderer[] progressLamps;
        [SerializeField] Color lampOff = new Color(0.15f, 0.15f, 0.15f);
        [SerializeField] Color lampOn = new Color(0.2f, 0.9f, 1f);

        int[] m_Sequence;
        int m_Progress;

        void Awake()
        {
            GenerateSequence();
        }

        void OnEnable()
        {
            foreach (var b in buttons)
                if (b != null) b.Pressed += OnButtonPressed;
        }

        void OnDisable()
        {
            foreach (var b in buttons)
                if (b != null) b.Pressed -= OnButtonPressed;
        }

        void Start()
        {
            PaintHintBoard();
            UpdateLamps();
        }

        /// <summary>같은 색이 연속되지 않고, 최소 3가지 색이 섞인 순서를 만든다.</summary>
        void GenerateSequence()
        {
            m_Sequence = new int[sequenceLength];
            var minDistinct = Mathf.Min(3, buttons.Length);
            do
            {
                var prev = -1;
                for (var i = 0; i < sequenceLength; i++)
                {
                    int pick;
                    do { pick = Random.Range(0, buttons.Length); } while (pick == prev && buttons.Length > 1);
                    m_Sequence[i] = pick;
                    prev = pick;
                }
            } while (System.Linq.Enumerable.Count(System.Linq.Enumerable.Distinct(m_Sequence)) < minDistinct);
        }

        /// <summary>보드에는 정답 순서를 거꾸로(왼쪽→오른쪽) 그린다.</summary>
        void PaintHintBoard()
        {
            for (var slot = 0; slot < hintSlots.Length; slot++)
            {
                if (slot >= sequenceLength) { hintSlots[slot].gameObject.SetActive(false); continue; }
                var answerIndex = sequenceLength - 1 - slot;
                RendererTint.SetLamp(hintSlots[slot], buttons[m_Sequence[answerIndex]].BaseColor, 0.8f);
            }
        }

        void OnButtonPressed(PokeButton button)
        {
            if (!IsActive)
            {
                // 아직 전원이 없는 단계: 눌러도 반응만 하고 무시.
                button.Flash(Color.gray, 0.2f);
                return;
            }

            if (button.ButtonId == m_Sequence[m_Progress])
            {
                m_Progress++;
                button.Flash(Color.white, 0.25f);
                UpdateLamps();
                if (m_Progress >= sequenceLength)
                    CompletePuzzle();
            }
            else
            {
                m_Progress = 0;
                foreach (var b in buttons) b.Flash(Color.red, 0.5f);
                UpdateLamps();
                ReportMistake();
            }
        }

        void UpdateLamps()
        {
            for (var i = 0; i < progressLamps.Length; i++)
                RendererTint.SetLamp(progressLamps[i], i < m_Progress ? lampOn : lampOff, i < m_Progress ? 2f : 0f);
        }
    }
}
