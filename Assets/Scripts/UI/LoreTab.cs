using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class LoreTab : MonoBehaviour
{
    [SerializeField] private LoreTable table;
    [SerializeField] private LoreSlot slotPrefab;
    [SerializeField] private Transform content;
    [SerializeField] private ScrollRect scroll;

    [Header("Detail")]
    [SerializeField] private GameObject listRoot;     // Scroll View
    [SerializeField] private GameObject detailRoot;   // LoreDetail
    [SerializeField] private TMP_Text detailTitle;
    [SerializeField] private TMP_Text detailBody;
    [SerializeField] private ScrollRect detailScroll;
    [SerializeField] private Button backButton;

#if UNITY_EDITOR
    [Tooltip("저장 상태와 상관없이 전부 원문으로 표시")]
    [SerializeField] private bool debugUnlockAll;
#endif

    private readonly List<LoreSlot> slots = new();
    private LoreData current;

    void Awake() => backButton.onClick.AddListener(ShowList);

    void OnEnable()                       // Menu2 클릭 → MenuTab이 SetActive(true)
    {
        LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
        ShowList();
        Canvas.ForceUpdateCanvases();
        scroll.verticalNormalizedPosition = 1f;
    }

    void OnDisable() => LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;

    private void OnLocaleChanged(Locale _)
    {
        RefreshSlots();
        if (detailRoot.activeSelf && current != null) FillDetail(current);
    }

    private LoreView ViewOf(LoreData d)
    {
#if UNITY_EDITOR
        if (debugUnlockAll) return LoreView.Original;
#endif
        return LoreStore.ViewOf(d.id);
    }

    private void RefreshSlots()
    {
        while (slots.Count < table.items.Length)
            slots.Add(Instantiate(slotPrefab, content));

        for (int i = 0; i < table.items.Length; i++)
        {
            var d = table.items[i];
            slots[i].Bind(d, i, ViewOf(d), LoreStore.IsNew(d.id), ShowDetail);
        }
    }

    private void ShowDetail(LoreData d)
    {
        if (ViewOf(d) == LoreView.Locked) return;

        current = d;
        FillDetail(d);
        LoreStore.MarkSeen(d.id);

        listRoot.SetActive(false);
        detailRoot.SetActive(true);
        Canvas.ForceUpdateCanvases();
        if (detailScroll) detailScroll.verticalNormalizedPosition = 1f;
    }

    private void FillDetail(LoreData d)
    {
        var view = ViewOf(d);
        detailTitle.text = d.Title(view);
        detailBody.text  = d.Body(view);
    }

    private void ShowList()
    {
        current = null;
        RefreshSlots();
        detailRoot.SetActive(false);
        listRoot.SetActive(true);
    }
}
