using UnityEngine;

[CreateAssetMenu(menuName = "Data/LoreTable")]
public class LoreTable : ScriptableObject
{
    public LoreData[] items;

    public LoreData Find(string id)
    {
        if (items == null) return null;
        foreach (var d in items)
            if (d != null && d.id == id) return d;
        return null;
    }
}
