using LabEscape.Feedback;
using LabEscape.Interaction;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace LabEscape.Puzzles
{
    /// <summary>
    /// 1단계: 배전함 소켓에 배터리를 모두 꽂으면 전원이 복구된다.
    /// 소켓의 selectEntered / selectExited 를 듣고, 꽂힌 물건의 KeyItem 이 맞는지 검사한다.
    /// 맞지 않는 물건을 꽂으면 실수로 기록하고 램프를 노랗게 표시한다.
    /// </summary>
    public class BatterySocketPuzzle : PuzzleBase
    {
        [SerializeField] XRSocketInteractor[] sockets;
        [SerializeField] string requiredItemId = "Battery";
        [Tooltip("소켓마다 하나씩, 같은 순서")]
        [SerializeField] Renderer[] indicatorLamps;
        [SerializeField] Color emptyColor = new Color(0.8f, 0.1f, 0.1f);
        [SerializeField] Color wrongColor = new Color(1f, 0.8f, 0.1f);
        [SerializeField] Color filledColor = new Color(0.1f, 0.9f, 0.2f);

        void OnEnable()
        {
            foreach (var socket in sockets)
            {
                if (socket == null) continue;
                socket.selectEntered.AddListener(OnSocketFilled);
                socket.selectExited.AddListener(OnSocketEmptied);
            }
        }

        void OnDisable()
        {
            foreach (var socket in sockets)
            {
                if (socket == null) continue;
                socket.selectEntered.RemoveListener(OnSocketFilled);
                socket.selectExited.RemoveListener(OnSocketEmptied);
            }
        }

        void Start() => Refresh();

        protected override void OnPuzzleActivated() => Refresh();

        void OnSocketFilled(SelectEnterEventArgs args)
        {
            var item = args.interactableObject.transform.GetComponent<KeyItem>();
            if (item == null || item.ItemId != requiredItemId)
                ReportMistake();
            Refresh();
        }

        void OnSocketEmptied(SelectExitEventArgs args) => Refresh();

        bool HasCorrectItem(XRSocketInteractor socket, out bool hasAnything)
        {
            hasAnything = socket != null && socket.hasSelection;
            if (!hasAnything) return false;
            var item = socket.interactablesSelected[0].transform.GetComponent<KeyItem>();
            return item != null && item.ItemId == requiredItemId;
        }

        void Refresh()
        {
            var correct = 0;
            for (var i = 0; i < sockets.Length; i++)
            {
                var ok = HasCorrectItem(sockets[i], out var hasAnything);
                if (ok) correct++;

                if (indicatorLamps != null && i < indicatorLamps.Length)
                    RendererTint.SetLamp(indicatorLamps[i], ok ? filledColor : hasAnything ? wrongColor : emptyColor);
            }

            if (IsActive && sockets.Length > 0 && correct == sockets.Length)
                CompletePuzzle();
        }
    }
}
