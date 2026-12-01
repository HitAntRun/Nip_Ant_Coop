using UnityEngine;

[System.Serializable]
public class AchievementData
{
    public string id;
    public Sprite icon;
    public string nameKey;
    public string nameFallback;
    public string tooltipKey;
    public string tooltipFallback;
    public string tmiKey;
    public string tmiFallback;
    public string Name => Loc.Get(Loc.UI, nameKey, nameFallback);
    public string Tooltip => Loc.Get(Loc.UI, tooltipKey, tooltipFallback);
    public string Tmi     => Loc.Get(Loc.UI, tmiKey, tmiFallback);
}