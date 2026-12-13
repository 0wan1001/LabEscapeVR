using UnityEngine;

namespace LabEscape.Feedback
{
    /// <summary>
    /// 효과음 재생. 외부 오디오 에셋 없이 시작 시 간단한 파형을 직접 만들어 쓴다.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class SfxPlayer : MonoBehaviour
    {
        [SerializeField, Range(0f, 1f)] float volume = 0.6f;

        AudioSource m_Source;
        AudioClip m_Click, m_Success, m_Fail, m_Unlock;

        const int k_SampleRate = 44100;

        void Awake()
        {
            m_Source = GetComponent<AudioSource>();
            m_Source.playOnAwake = false;
            m_Source.spatialBlend = 0f;

            m_Click = Tone("click", new[] { 1400f }, 0.05f);
            m_Success = Tone("success", new[] { 660f, 880f, 1320f }, 0.12f);
            m_Fail = Tone("fail", new[] { 220f, 160f }, 0.18f, square: true);
            m_Unlock = Tone("unlock", new[] { 440f, 554f, 659f, 880f }, 0.09f);
        }

        public void PlayClick() => Play(m_Click);
        public void PlaySuccess() => Play(m_Success);
        public void PlayFail() => Play(m_Fail);
        public void PlayUnlock() => Play(m_Unlock);

        void Play(AudioClip clip)
        {
            if (clip != null && m_Source != null)
                m_Source.PlayOneShot(clip, volume);
        }

        /// <summary>주파수 목록을 순서대로 이어 붙인 짧은 소리를 만든다.</summary>
        static AudioClip Tone(string name, float[] freqs, float noteLength, bool square = false)
        {
            var samplesPerNote = Mathf.CeilToInt(k_SampleRate * noteLength);
            var data = new float[samplesPerNote * freqs.Length];
            for (var n = 0; n < freqs.Length; n++)
            {
                for (var i = 0; i < samplesPerNote; i++)
                {
                    var t = (float)i / k_SampleRate;
                    var s = Mathf.Sin(2f * Mathf.PI * freqs[n] * t);
                    if (square) s = Mathf.Sign(s) * 0.5f;
                    var env = 1f - (float)i / samplesPerNote; // 선형 감쇠
                    data[n * samplesPerNote + i] = s * env * 0.5f;
                }
            }

            var clip = AudioClip.Create(name, data.Length, 1, k_SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
