using UnityEngine;

[System.Serializable]
public class LoreData
{
    public string id;

    [Header("공식본")]
    public string offTitleKey;
    public string offTitleFallback;
    public string offBodyKey;
    [Tooltip("[[A:…]] CrackA로 풀림 / [[B:…]] CrackB로 풀림 / [[X:…]] 공식본에서는 끝까지 가려짐")]
    [TextArea(5, 20)] public string offBodyFallback;

    [Header("원문")]
    public string orgTitleKey;
    public string orgTitleFallback;
    public string orgBodyKey;
    [TextArea(5, 20)] public string orgBodyFallback;

    public string OffTitle  => Loc.Get(Loc.UI, offTitleKey,  offTitleFallback);
    public string OffBody   => Loc.Get(Loc.UI, offBodyKey,   offBodyFallback);
    public string OrgTitle  => Loc.Get(Loc.UI, orgTitleKey,  orgTitleFallback);
    public string OrgBody   => Loc.Get(Loc.UI, orgBodyKey,   orgBodyFallback);

    public string Title(LoreView v)  => v == LoreView.Original ? OrgTitle  : OffTitle;

    public string Body(LoreView v) =>
        v == LoreView.Original ? OrgBody : LoreText.Render(OffBody, LoreStore.Flags(id));
}
