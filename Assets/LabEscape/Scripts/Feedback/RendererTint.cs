using UnityEngine;

namespace LabEscape.Feedback
{
    /// <summary>
    /// MaterialPropertyBlock 으로 URP Lit 색을 바꾸는 도우미.
    /// 머티리얼 인스턴스를 만들지 않으므로 여러 스크립트가 같은 렌더러를 건드려도 안전하다.
    /// </summary>
    public static class RendererTint
    {
        static readonly int k_BaseColor = Shader.PropertyToID("_BaseColor");
        static readonly int k_EmissionColor = Shader.PropertyToID("_EmissionColor");
        static MaterialPropertyBlock s_Block;

        public static void SetBaseColor(Renderer renderer, Color color)
        {
            if (renderer == null) return;
            s_Block ??= new MaterialPropertyBlock();
            renderer.GetPropertyBlock(s_Block);
            s_Block.SetColor(k_BaseColor, color);
            renderer.SetPropertyBlock(s_Block);
        }

        public static void SetEmission(Renderer renderer, Color emission)
        {
            if (renderer == null) return;
            s_Block ??= new MaterialPropertyBlock();
            renderer.GetPropertyBlock(s_Block);
            s_Block.SetColor(k_EmissionColor, emission);
            renderer.SetPropertyBlock(s_Block);
        }

        /// <summary>램프처럼 본색과 발광색을 함께 바꾼다.</summary>
        public static void SetLamp(Renderer renderer, Color color, float intensity = 2f)
        {
            SetBaseColor(renderer, color);
            SetEmission(renderer, color * intensity);
        }
    }
}
