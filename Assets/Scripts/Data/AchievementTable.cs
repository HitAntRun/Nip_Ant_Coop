using UnityEngine;

[CreateAssetMenu(menuName = "Data/AchievementTable")]
public class AchievementTable : ScriptableObject
{
    public AchievementData[] items;

    public AchievementData Find(string id) => System.Array.Find(items, a => a.id == id);
}