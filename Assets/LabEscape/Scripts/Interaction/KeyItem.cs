using UnityEngine;

namespace LabEscape.Interaction
{
    /// <summary>소켓 퍼즐이 "맞는 물건인지" 판별할 때 쓰는 식별자.</summary>
    public class KeyItem : MonoBehaviour
    {
        [SerializeField] string itemId = "Battery";
        [SerializeField] string displayName = "배터리";

        public string ItemId => itemId;
        public string DisplayName => displayName;
    }
}
