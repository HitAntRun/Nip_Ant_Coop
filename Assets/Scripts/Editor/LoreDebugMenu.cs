using UnityEditor;
using UnityEngine;

public static class LoreDebugMenu
{
    [MenuItem("Tools/Lore/Reset All")]
    private static void ResetAll()
    {
        LoreStore.ResetAll();
        Debug.Log("[Lore] 세계관 해금 전체 초기화");
    }

    [MenuItem("Tools/Lore/Unlock All (원문)")]
    private static void UnlockAll()
    {
        var table = AssetDatabase.LoadAssetAtPath<LoreTable>("Assets/Data/Game/LoreTable.asset");
        if (table == null) { Debug.LogError("LoreTable 에셋을 못 찾았어요"); return; }
        foreach (var d in table.items)
        {
            LoreStore.Add(d.id, LoreFlag.Official);
            LoreStore.Add(d.id, LoreFlag.Original);
        }
        Debug.Log("[Lore] 전체 원문 해금");
    }

    [MenuItem("Tools/Lore/Fire/ProfileUnlocked")] private static void F0() => Fire(LoreRules.ProfileUnlocked);
    [MenuItem("Tools/Lore/Fire/CH2_1")]     private static void F2()  => Fire("CH2_1");
    [MenuItem("Tools/Lore/Fire/CH3_1_1 (병문안)")]  private static void F3()  => Fire("CH3_1_1");
    [MenuItem("Tools/Lore/Fire/CH3_2_2 (비밀통로)")] private static void F4()  => Fire("CH3_2_2");
    [MenuItem("Tools/Lore/Fire/CH4_1_2 (병문안)")]  private static void F5()  => Fire("CH4_1_2");
    [MenuItem("Tools/Lore/Fire/CH4_2_1 (비밀통로)")] private static void F6()  => Fire("CH4_2_1");
    [MenuItem("Tools/Lore/Fire/CH4_2_2 (비밀통로)")] private static void F7()  => Fire("CH4_2_2");
    [MenuItem("Tools/Lore/Fire/End_A")]     private static void F8()  => Fire("End_A");
    [MenuItem("Tools/Lore/Fire/End_B")]     private static void F9()  => Fire("End_B");
    [MenuItem("Tools/Lore/Fire/AllEndings")] private static void F10() => Fire(LoreRules.AllEndings);

    private static void Fire(string trigger)
    {
        LoreRules.Fire(trigger);
        Debug.Log($"[Lore] {trigger} 규칙 실행");
    }
}
