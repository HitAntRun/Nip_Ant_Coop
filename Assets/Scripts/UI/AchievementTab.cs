using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AchievementTab : MonoBehaviour
{
    [SerializeField] private AchievementTable table;
    [SerializeField] private AchievementSlot slotPrefab;
    [SerializeField] private Transform content;
    [SerializeField] private ScrollRect scroll;

    [Header("Progress (비우면 무시)")]
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private string progressKey = "ach_progress";
    [SerializeField] private string progressFallback = "{0:D2} / {1:D2}";

    private readonly List<AchievementSlot> slots = new();

    void OnEnable()                       // Menu3 클릭 → MenuTab이 SetActive(true)
    {
        while (slots.Count < table.items.Length)
            slots.Add(Instantiate(slotPrefab, content));

        int got = 0;
        for (int i = 0; i < table.items.Length; i++)
        {
            bool on = AchievementStore.IsUnlocked(table.items[i].id);
            if (on) got++;
            slots[i].Bind(table.items[i], on);
        }

        if (progressText != null)
            progressText.text = string.Format(
                Loc.Get(Loc.UI, progressKey, progressFallback), got, table.items.Length);

        Canvas.ForceUpdateCanvases();
        scroll.verticalNormalizedPosition = 1f;     // 항상 맨 위부터
    }

    void OnDisable() => AchievementTooltip.instance?.Hide();

#if UNITY_EDITOR
    [ContextMenu("Test/첫 번째 도전과제 달성")]
    void TestUnlockFirst() { AchievementStore.Unlock(table.items[0].id); OnEnable(); }
    
    [ContextMenu("Test/전부 달성")]
    void TestUnlockAll()
    {
        AchievementStore.UnlockAll(System.Array.ConvertAll(table.items, a => a.id));
        OnEnable();
    }

    [ContextMenu("Test/전부 초기화")]
    void TestReset() { AchievementStore.ResetAll(); OnEnable(); }
#endif
}