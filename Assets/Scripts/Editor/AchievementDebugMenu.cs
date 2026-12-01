using UnityEditor;
using UnityEngine;

public static class AchievementDebugMenu
{
    [MenuItem("Tools/Achievements/Reset All")]
    private static void ResetAll()
    {
        AchievementStore.ResetAll();
        Debug.Log("[Achievement] 전체 초기화 완료");
    }

    [MenuItem("Tools/Achievements/Unlock first_report (토스트 테스트)")]
    private static void TestUnlock()
    {
        if (!Application.isPlaying) { Debug.LogWarning("플레이 중에만 토스트가 보여요"); return; }
        AchievementStore.Unlock("first_report");
    }
}