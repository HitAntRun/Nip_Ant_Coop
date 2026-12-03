using System.Collections.Generic;

public static class AchievementStore
{
    [System.Serializable]
    private class Data { public List<string> unlocked = new List<string>(); }

    private static HashSet<string> unlocked;
    public static event System.Action<string> OnUnlocked;      // 나중에 달성 알림 팝업용

    private static void EnsureLoaded()
    {
        if (unlocked != null) return;
        var d = SaveStorage.Read<Data>(SavePaths.Achievements);
        unlocked = new HashSet<string>(d?.unlocked ?? new List<string>());
    }

    public static bool IsUnlocked(string id)
    {
        EnsureLoaded();
        return unlocked.Contains(id);
    }

    public static void Unlock(string id)
    {
        EnsureLoaded();
        if (!unlocked.Add(id)) return;                          // 이미 달성
        SavePaths.EnsureDirectories();
        SaveStorage.Write(SavePaths.Achievements, new Data { unlocked = new List<string>(unlocked) });
        OnUnlocked?.Invoke(id);
    }

#if UNITY_EDITOR
    public static void ResetAll()                               // 테스트용
    {
        unlocked = new HashSet<string>();
        SaveStorage.Delete(SavePaths.Achievements);
    }
    
    public static void UnlockAll(IEnumerable<string> ids)      // 테스트용: 전부 달성
    {
        EnsureLoaded();
        foreach (var id in ids)
            if (!string.IsNullOrEmpty(id)) unlocked.Add(id);
        SavePaths.EnsureDirectories();
        SaveStorage.Write(SavePaths.Achievements, new Data { unlocked = new List<string>(unlocked) });
    }
#endif
}