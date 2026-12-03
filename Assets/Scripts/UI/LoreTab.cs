using System.Collections.Generic;
using TMPro;
using UnityEngine;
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
    [SerializeField] private bool debugUnlockAll;
#endif

    private readonly List<LoreSlot> slots = new();

    void Awake() => backButton.onClick.AddListener(ShowList);

    void OnEnable()                       // Menu2 클릭 → MenuTab이 SetActive(true)
    {
        while (slots.Count < table.items.Length)
            slots.Add(Instantiate(slotPrefab, content));

        for (int i = 0; i < table.items.Length; i++)
        {
            bool unlocked = table.items[i].IsUnlocked;
#if UNITY_EDITOR
            unlocked |= debugUnlockAll;
#endif
            slots[i].Bind(table.items[i], i, unlocked, ShowDetail);
        }

        ShowList();
        Canvas.ForceUpdateCanvases();
        scroll.verticalNormalizedPosition = 1f;
    }

    private void ShowDetail(LoreData d)
    {
        detailTitle.text = d.Title;
        detailBody.text  = d.Body;
        listRoot.SetActive(false);
        detailRoot.SetActive(true);
        Canvas.ForceUpdateCanvases();
        if (detailScroll) detailScroll.verticalNormalizedPosition = 1f;
    }

    private void ShowList()
    {
        detailRoot.SetActive(false);
        listRoot.SetActive(true);
    }
}