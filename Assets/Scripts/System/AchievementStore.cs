using System.Collections.Generic;

public static class AchievementStore
{
    [System.Serializable]
    private class Data
    {
        public List<string> unlocked = new List<string>();
        public List<string> seenEndings = new List<string>();   // 본 엔딩 (End_A / End_B) — 진행 세이브 삭제와 무관하게 유지
    }

    private const string AllClearId = "all_clear";

    private static HashSet<string> unlocked;
    private static HashSet<string> seenEndings;
    private static AchievementTable table;                      // All clear 판정용 (AchievementToast가 등록)

    public static event System.Action<string> OnUnlocked;      // 달성 알림 팝업용

    private static void EnsureLoaded()
    {
        if (unlocked != null) return;
        var d = SaveStorage.Read<Data>(SavePaths.Achievements);
        unlocked    = new HashSet<string>(d?.unlocked    ?? new List<string>());
        seenEndings = new HashSet<string>(d?.seenEndings ?? new List<string>());
    }

    private static void Save()
    {
        SavePaths.EnsureDirectories();
        SaveStorage.Write(SavePaths.Achievements, new Data
        {
            unlocked    = new List<string>(unlocked),
            seenEndings = new List<string>(seenEndings)
        });
    }

    public static void SetTable(AchievementTable t) => table = t;

    public static bool IsUnlocked(string id)
    {
        EnsureLoaded();
        return unlocked.Contains(id);
    }

    public static void Unlock(string id)
    {
        EnsureLoaded();
        if (string.IsNullOrEmpty(id) || !unlocked.Add(id)) return;   // 이미 달성
        Save();
        OnUnlocked?.Invoke(id);
        CheckAllClear();
    }

    // ───────── 엔딩 기록 ─────────
    public static bool HasSeenEnding(string endingId)
    {
        EnsureLoaded();
        return seenEndings.Contains(endingId);
    }

    // 엔딩을 하나라도 본 적 있는지 (2회차부터 튜토리얼 건너뛰기에 사용)
    public static bool HasSeenAnyEnding()
    {
        EnsureLoaded();
        return seenEndings.Count > 0;
    }

    public static void MarkEndingSeen(string endingId)
    {
        EnsureLoaded();
        if (string.IsNullOrEmpty(endingId) || !seenEndings.Add(endingId)) return;
        Save();
    }

    // ───────── All clear: 나머지 업적을 전부 달성하면 자동 달성 ─────────
    private static void CheckAllClear()
    {
        if (table == null || table.items == null || unlocked.Contains(AllClearId)) return;
        foreach (var a in table.items)
            if (a != null && a.id != AllClearId && !unlocked.Contains(a.id)) return;
        Unlock(AllClearId);
    }

#if UNITY_EDITOR
    public static void ResetAll()                               // 테스트용 (본 엔딩 기록도 초기화)
    {
        unlocked = new HashSet<string>();
        seenEndings = new HashSet<string>();
        SaveStorage.Delete(SavePaths.Achievements);
    }
    
    public static void UnlockAll(IEnumerable<string> ids)      // 테스트용: 전부 달성 (알림 없음)
    {
        EnsureLoaded();
        foreach (var id in ids)
            if (!string.IsNullOrEmpty(id)) unlocked.Add(id);
        Save();
    }
#endif
}
