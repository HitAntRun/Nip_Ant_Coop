using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class MainLoreTab : MonoBehaviour
{
    [SerializeField] private LoreTable table;
    [SerializeField] private MainLoreSlot slotPrefab;
    [SerializeField] private Transform content;
    [SerializeField] private ScrollRect scroll;

    [Header("Progress (해금된 기록 수 / 전체, 비우면 무시)")]
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private string progressKey = "ach_progress";
    [SerializeField] private string progressFallback = "{0:D2} / {1:D2}";

    [Header("Reader")]
    [SerializeField] private GameObject readerRoot;
    [SerializeField] private TMP_Text numberText;
    [SerializeField] private TMP_Text struckTitleText;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text bodyText;
    [SerializeField] private ScrollRect bodyScroll;

    [Header("Body Colors (균열로 드러난 문장 / 검열 막대)")]
    [SerializeField] private Color revealedColor = new Color32(0xD9, 0xB2, 0x5A, 0xFF);
    [SerializeField] private Color redactedColor = new Color32(0x4A, 0x44, 0x3C, 0xFF);

#if UNITY_EDITOR
    [Tooltip("저장 상태와 상관없이 전부 원문으로 표시")]
    [SerializeField] private bool debugUnlockAll;
#endif

    private readonly List<MainLoreSlot> slots = new();
    private static int selected = -1;

    void OnEnable()
    {
        LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;

        if (!IsUnlocked(selected)) selected = FirstUnlocked();
        if (selected >= 0) LoreStore.MarkSeen(table.items[selected].id);
        Refresh(resetScroll: true);

        Canvas.ForceUpdateCanvases();
        if (scroll) scroll.verticalNormalizedPosition = 1f;
    }

    void OnDisable() => LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;

    private void OnLocaleChanged(Locale _) => Refresh(resetScroll: false);

    private LoreView ViewOf(LoreData d)
    {
#if UNITY_EDITOR
        if (debugUnlockAll) return LoreView.Original;
#endif
        return LoreStore.ViewOf(d.id);
    }

    private bool IsUnlocked(int i) =>
        i >= 0 && i < table.items.Length && ViewOf(table.items[i]) != LoreView.Locked;

    private int FirstUnlocked()
    {
        for (int i = 0; i < table.items.Length; i++)
            if (IsUnlocked(i)) return i;
        return -1;
    }

    private void Select(int i)
    {
        if (!IsUnlocked(i) || i == selected) return;
        selected = i;
        LoreStore.MarkSeen(table.items[i].id);
        Refresh(resetScroll: true);
    }

    private void Refresh(bool resetScroll)
    {
        while (slots.Count < table.items.Length)
            slots.Add(Instantiate(slotPrefab, content));

        int unlocked = 0;
        for (int i = 0; i < table.items.Length; i++)
        {
            var d = table.items[i];
            var v = ViewOf(d);
            if (v != LoreView.Locked) unlocked++;
            slots[i].Bind(d, i, v, LoreStore.IsNew(d.id), i == selected, Select);
        }

        if (progressText != null)
            progressText.text = string.Format(
                Loc.Get(Loc.UI, progressKey, progressFallback), unlocked, table.items.Length);

        FillReader(resetScroll);
    }

    private void FillReader(bool resetScroll)
    {
        bool has = selected >= 0;
        if (readerRoot) readerRoot.SetActive(has);
        if (!has) return;

        var d = table.items[selected];
        var v = ViewOf(d);
        bool original = v == LoreView.Original;

        if (numberText) numberText.text = (selected + 1).ToString("D2");

        if (struckTitleText)
        {
            struckTitleText.gameObject.SetActive(original);
            if (original) struckTitleText.text = $"<s>{d.OffTitle}</s>";
        }
        titleText.text = d.Title(v);

        bodyText.text = original
            ? d.OrgBody
            : LoreText.Render(d.OffBody, LoreStore.Flags(d.id),
                              ColorUtility.ToHtmlStringRGB(revealedColor),
                              ColorUtility.ToHtmlStringRGB(redactedColor));

        if (resetScroll && bodyScroll)
        {
            Canvas.ForceUpdateCanvases();
            bodyScroll.verticalNormalizedPosition = 1f;
        }
    }
}
