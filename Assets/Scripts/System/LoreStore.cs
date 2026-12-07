using System.Collections.Generic;

public static class LoreStore
{
    [System.Serializable]
    private class Entry
    {
        public string id;
        public List<LoreFlag> flags = new List<LoreFlag>();
        public int seen;
    }

    [System.Serializable]
    private class Data
    {
        public List<Entry> items = new List<Entry>();
    }

    private static Dictionary<string, Entry> entries;
    private static readonly LoreFlag[] None = new LoreFlag[0];

    private static void EnsureLoaded()
    {
        if (entries != null) return;
        entries = new Dictionary<string, Entry>();
        var d = SaveStorage.Read<Data>(SavePaths.Lore);
        if (d?.items == null) return;
        foreach (var e in d.items)
            if (e != null && !string.IsNullOrEmpty(e.id))
            {
                e.flags ??= new List<LoreFlag>();
                entries[e.id] = e;
            }
    }

    private static void Save()
    {
        SaveStorage.Write(SavePaths.Lore, new Data { items = new List<Entry>(entries.Values) });
    }

    public static bool Has(string id, LoreFlag f)
    {
        EnsureLoaded();
        return id != null && entries.TryGetValue(id, out var e) && e.flags.Contains(f);
    }

    public static IReadOnlyCollection<LoreFlag> Flags(string id)
    {
        EnsureLoaded();
        return id != null && entries.TryGetValue(id, out var e) ? e.flags : (IReadOnlyCollection<LoreFlag>)None;
    }

    public static LoreView ViewOf(string id)
    {
        if (Has(id, LoreFlag.Original)) return LoreView.Original;
        if (Has(id, LoreFlag.Official)) return LoreView.Official;
        return LoreView.Locked;
    }

    public static bool Add(string id, LoreFlag f)
    {
        EnsureLoaded();
        if (string.IsNullOrEmpty(id)) return false;
        if (!entries.TryGetValue(id, out var e)) entries[id] = e = new Entry { id = id };
        if (e.flags.Contains(f)) return false;
        e.flags.Add(f);
        Save();
        return true;
    }

    public static bool IsNew(string id)
    {
        EnsureLoaded();
        return ViewOf(id) != LoreView.Locked && entries.TryGetValue(id, out var e) && e.flags.Count > e.seen;
    }

    public static void MarkSeen(string id)
    {
        EnsureLoaded();
        if (id == null || !entries.TryGetValue(id, out var e) || e.seen == e.flags.Count) return;
        e.seen = e.flags.Count;
        Save();
    }

#if UNITY_EDITOR
    public static void ResetAll()
    {
        entries = new Dictionary<string, Entry>();
        SaveStorage.Delete(SavePaths.Lore);
    }
#endif
}
