using UnityEngine;

[System.Serializable]
public class LoreUnlockRule
{
    [Tooltip("끝난 스토리 id(Prologue, CH3_1_1 …), 엔딩 id(End_A / End_B), 또는 AllEndings")]
    public string trigger;
    public string loreId;
    public LoreFlag flag;
}

[CreateAssetMenu(menuName = "Data/LoreUnlockTable")]
public class LoreUnlockTable : ScriptableObject
{
    public LoreUnlockRule[] rules;
}
