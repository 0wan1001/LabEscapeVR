using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

namespace LabEscape.Environment
{
    /// <summary>
    /// 구역 하나를 연다: 문 열기 + 그 구역의 텔레포트 바닥 활성화 + 조명 켜기.
    /// 잠긴 구역은 텔레포트 대상이 되지 않으므로 진행 순서가 이동 범위로도 드러난다.
    /// </summary>
    public class ZoneUnlocker : MonoBehaviour
    {
        [SerializeField] DoorController door;
        [SerializeField] TeleportationArea[] teleportAreas;
        [SerializeField] Light[] zoneLights;
        [SerializeField] bool lightsStayOff;
        [SerializeField] bool startUnlocked;
        [SerializeField] float lightFadeTime = 1.2f;
        [SerializeField] UnityEvent onUnlocked;

        float[] m_TargetIntensity;

        public bool IsUnlocked { get; private set; }

        void Awake()
        {
            m_TargetIntensity = new float[zoneLights.Length];
            for (var i = 0; i < zoneLights.Length; i++)
                m_TargetIntensity[i] = zoneLights[i] != null ? zoneLights[i].intensity : 0f;

            ApplyLocked(!startUnlocked);
            IsUnlocked = startUnlocked;
        }

        public void Unlock()
        {
            if (IsUnlocked) return;
            IsUnlocked = true;

            door?.Open();
            foreach (var area in teleportAreas)
                if (area != null) area.enabled = true;
            if (!lightsStayOff)
                StartCoroutine(FadeLightsIn());
            onUnlocked.Invoke();
        }

        void ApplyLocked(bool locked)
        {
            foreach (var area in teleportAreas)
                if (area != null) area.enabled = !locked;
            for (var i = 0; i < zoneLights.Length; i++)
            {
                if (zoneLights[i] == null) continue;
                var on = !locked && !lightsStayOff;
                zoneLights[i].enabled = on;
                zoneLights[i].intensity = on ? m_TargetIntensity[i] : 0f;
            }
        }

        IEnumerator FadeLightsIn()
        {
            foreach (var l in zoneLights) if (l != null) l.enabled = true;
            for (float t = 0; t < 1f; t += Time.deltaTime / lightFadeTime)
            {
                for (var i = 0; i < zoneLights.Length; i++)
                    if (zoneLights[i] != null) zoneLights[i].intensity = m_TargetIntensity[i] * t;
                yield return null;
            }
            for (var i = 0; i < zoneLights.Length; i++)
                if (zoneLights[i] != null) zoneLights[i].intensity = m_TargetIntensity[i];
        }
    }
}
