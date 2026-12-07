using System.Collections.Generic;
using UnityEngine;

public static class LoreRules
{
    public const string AllEndings = "AllEndings";
    public const string ProfileUnlocked = "ProfileUnlocked";
    const string TablePath = "LoreUnlockTable";

    public readonly struct Change
    {
        public readonly string loreId;
        public readonly LoreFlag flag;
        public Change(string loreId, LoreFlag flag) { this.loreId = loreId; this.flag = flag; }
    }

    public static event System.Action<string, IReadOnlyList<Change>> OnUnlocked;

    static LoreUnlockTable table;
    static LoreUnlockTable Table => table != null ? table : (table = Resources.Load<LoreUnlockTable>(TablePath));

    public static void Fire(string trigger)
    {
        if (string.IsNullOrEmpty(trigger)) return;
        var t = Table;
        if (t == null || t.rules == null)
        {
            Debug.LogWarning($"[LoreRules] Resources/{TablePath} 에셋을 찾을 수 없어요");
            return;
        }

        var changes = new List<Change>();
        foreach (var r in t.rules)
        {
            if (r == null || r.trigger != trigger) continue;
            if (!LoreStore.Add(r.loreId, r.flag)) continue;
            if (LoreStore.ViewOf(r.loreId) == LoreView.Locked) continue;
            changes.Add(new Change(r.loreId, r.flag));
        }

        if (changes.Count > 0) OnUnlocked?.Invoke(trigger, changes);
    }

    public static void OnStoryFinished(string storyId)
    {
        if (string.IsNullOrEmpty(storyId) || storyId.StartsWith("End_")) return;
        Fire(storyId);
    }

    public static void OnEndingSeen(string endingId)
    {
        Fire(endingId);
        if (AchievementStore.HasSeenEnding("End_A") && AchievementStore.HasSeenEnding("End_B"))
            Fire(AllEndings);
    }
}
