using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.XR.Management;

namespace LabEscape.UI
{
    /// <summary>
    /// 시작 시 OpenXR 이 실제로 켜졌는지 확인하고, 실패하면 시작 패널에 원인을 안내한다.
    /// (Meta Quest Link 앱 미설치 / OpenXR 런타임 미지정 / 헤드셋 미연결)
    /// </summary>
    public class XRStatusNotice : MonoBehaviour
    {
        [SerializeField] TMP_Text noticeText;
        [SerializeField] float waitSeconds = 1.5f;

        IEnumerator Start()
        {
            if (noticeText != null) noticeText.text = "";
            yield return new WaitForSeconds(waitSeconds);

            var manager = XRGeneralSettings.Instance != null ? XRGeneralSettings.Instance.Manager : null;
            var running = manager != null && manager.activeLoader != null;
            if (running)
                yield break;

            // 헤드셋 없이 XR Interaction Simulator 로 테스트 중이면 경고 대신 안내만 한다.
            if (FindFirstObjectByType<UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation.XRInteractionSimulator>() != null)
            {
                if (noticeText != null)
                {
                    noticeText.color = new Color(1f, 0.85f, 0.4f);
                    noticeText.text = "키보드 시뮬레이터 모드 (G 그립, T 트리거, 시프트 누른 채 = 왼손)\n" +
                                      "헤드셋으로 테스트하기 전에 프로젝트 설정에서 시뮬레이터를 꺼 주세요.";
                }
                yield break;
            }

            const string message =
                "헤드셋이 연결되지 않았습니다.\n" +
                "메타 호라이즌 링크 앱 실행 → 설정 > 일반 > OpenXR 런타임을 메타 호라이즌 링크로 지정 → 헤드셋에서 링크를 켠 뒤 다시 실행하세요.";
            Debug.LogWarning("[LabEscape] OpenXR 이 초기화되지 않았습니다. " + message.Replace("\n", " "));
            if (noticeText != null)
                noticeText.text = message;
        }
    }
}
