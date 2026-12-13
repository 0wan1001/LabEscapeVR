using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace LabEscape.Interaction
{
    /// <summary>이벤트 인자에서 받은 Interactor 로 컨트롤러 진동을 보낸다.</summary>
    public static class XRHaptics
    {
        public static void Pulse(IXRInteractor interactor, float amplitude = 0.4f, float duration = 0.08f)
        {
            if (interactor is XRBaseInputInteractor inputInteractor)
                inputInteractor.SendHapticImpulse(amplitude, duration);
        }
    }
}
