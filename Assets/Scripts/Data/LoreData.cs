using UnityEngine;

[System.Serializable]
public class LoreData
{
    public string id;
    public string unlockAfterStage;

    public string titleKey;
    public string titleFallback;
    public string bodyKey;
    [TextArea(3, 10)] public string bodyFallback;

    public string Title => Loc.Get(Loc.UI, titleKey, titleFallback);
    public string Body  => Loc.Get(Loc.UI, bodyKey,  bodyFallback);
    public bool IsUnlocked =>
        string.IsNullOrEmpty(unlockAfterStage) || GameFlow.HasStageRecord(unlockAfterStage);
}