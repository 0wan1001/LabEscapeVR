namespace LabEscape.Core
{
    /// <summary>컨텐츠 전체 진행 상태.</summary>
    public enum GameState
    {
        Ready,    // 시작 전 (시작 패널 표시)
        Playing,  // 퍼즐 진행 중
        Cleared,  // 모든 단계 해결, 탈출 성공
        Failed    // 제한 시간 초과
    }
}
