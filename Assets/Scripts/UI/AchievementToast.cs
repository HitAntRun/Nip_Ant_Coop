using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// 도전과제 달성 알림 (왼쪽 아래). Resources/AchievementToastCanvas 프리팹을 자동 생성해 모든 씬에서 유지
public class AchievementToast : MonoBehaviour
{
    public static AchievementToast instance { get; private set; }

    [SerializeField] private AchievementTable table;
    [SerializeField] private RectTransform box;
    [SerializeField] private CanvasGroup group;
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text label;
    [SerializeField] private string formatKey = "ach_toast_format";
    [SerializeField] private string formatFallback = "새 업적 : {0}";

    [Header("Size")]
    [SerializeField] private float rightPadding = 32f;   // 글자 끝 ~ 박스 오른쪽 끝
    [SerializeField] private float minWidth = 250f;

    [Header("Motion")]
    [SerializeField] private float inTime = 0.35f;
    [SerializeField] private float holdTime = 2.5f;
    [SerializeField] private float outTime = 0.3f;
    [SerializeField] private string sfxId = "";

    [Header("Lore")]
    [SerializeField] private LoreTable loreTable;
    [SerializeField] private Sprite loreIcon;
    [SerializeField] private int loreBulkThreshold = 3;
    [SerializeField] private string loreNewKey = "lore_toast_new";
    [SerializeField] private string loreNewFallback = "새 세계관 : {0}";
    [SerializeField] private string loreUpdateKey = "lore_toast_update";
    [SerializeField] private string loreUpdateFallback = "세계관 갱신 : {0}";
    [SerializeField] private string loreBulkNewKey = "lore_toast_bulk_new";
    [SerializeField] private string loreBulkNewFallback = "새 세계관 {0}건";
    [SerializeField] private string loreBulkUpdateKey = "lore_toast_bulk_update";
    [SerializeField] private string loreBulkUpdateFallback = "세계관 {0}건 갱신";

    [Header("Hold")]
    [SerializeField] private string[] holdScenes = { "SC_EndCredits" };   // 이 씬에서는 알림을 쌓아만 둠
    [SerializeField] private float releaseDelay = 0.8f;                   // 다음 씬 로드 후 이만큼 뒤에 재생

    private bool IsHeld => System.Array.IndexOf(holdScenes, SceneManager.GetActiveScene().name) >= 0;

    private readonly Queue<(string text, Sprite icon)> queue = new Queue<(string, Sprite)>();
    private Vector2 shownPos;
    private bool playing;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Boot()
    {
        if (instance != null) return;
        var prefab = Resources.Load<GameObject>("AchievementToastCanvas");
        if (prefab != null) Instantiate(prefab);
    }

    void Awake()
    {
        if (instance != null) { Destroy(gameObject); return; }
        instance = this;
        DontDestroyOnLoad(gameObject);
        AchievementStore.SetTable(table);                      // All clear 판정용

        shownPos = box.anchoredPosition;
        box.anchoredPosition = HiddenPos();
        group.alpha = 0f;
        group.blocksRaycasts = false;
        icon.preserveAspect = true;
        AchievementStore.OnUnlocked += Enqueue;
        LoreRules.OnUnlocked += EnqueueLore;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        if (instance != this) return;
        AchievementStore.OnUnlocked -= Enqueue;
        LoreRules.OnUnlocked -= EnqueueLore;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // 보류 씬(엔딩 크레딧)에서 쌓인 알림을 다음 씬(메인)에서 재생
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (IsHeld || playing || queue.Count == 0) return;
        DOVirtual.DelayedCall(releaseDelay, () =>
        {
            if (!playing && !IsHeld) PlayNext();
        }, true).SetLink(gameObject);
    }

    // 아이콘이 박스 왼쪽으로 튀어나와 있어서 넉넉히 화면 밖으로
    private Vector2 HiddenPos() => shownPos + Vector2.left * (box.sizeDelta.x + shownPos.x + 150f);

    private void Enqueue(string id)
    {
        var d = table != null ? table.Find(id) : null;
        if (d == null) return;
        EnqueueText(string.Format(Loc.Get(Loc.UI, formatKey, formatFallback), d.Name), d.icon);
    }

    public void EnqueueText(string text, Sprite sprite)
    {
        queue.Enqueue((text, sprite));
        if (!playing && !IsHeld) PlayNext();
    }

    private void EnqueueLore(string trigger, IReadOnlyList<LoreRules.Change> changes)
    {
        if (changes == null || changes.Count == 0) return;

        if (changes.Count >= loreBulkThreshold)
        {
            bool allNew = true;
            foreach (var c in changes)
                if (c.flag != LoreFlag.Official) { allNew = false; break; }
            string fmt = allNew ? Loc.Get(Loc.UI, loreBulkNewKey, loreBulkNewFallback)
                                : Loc.Get(Loc.UI, loreBulkUpdateKey, loreBulkUpdateFallback);
            EnqueueText(string.Format(fmt, changes.Count), loreIcon);
            return;
        }

        foreach (var c in changes)
        {
            var d = loreTable != null ? loreTable.Find(c.loreId) : null;
            if (d == null) continue;
            string title = d.Title(LoreStore.ViewOf(c.loreId));
            string fmt = c.flag == LoreFlag.Official ? Loc.Get(Loc.UI, loreNewKey, loreNewFallback)
                                                     : Loc.Get(Loc.UI, loreUpdateKey, loreUpdateFallback);
            EnqueueText(string.Format(fmt, title), loreIcon);
        }
    }

    private void PlayNext()
    {
        if (queue.Count == 0 || IsHeld) { playing = false; return; }
        playing = true;

        var (text, sprite) = queue.Dequeue();
        icon.sprite  = sprite;
        icon.enabled = sprite != null;
        label.text   = text;
        FitWidth();
        if (!string.IsNullOrEmpty(sfxId)) SoundManager.instance?.PlayUiSfx(sfxId);

        Vector2 hidden = HiddenPos();
        box.anchoredPosition = hidden;
        DOTween.Sequence()
            .SetUpdate(true)
            .Append(box.DOAnchorPos(shownPos, inTime).SetEase(Ease.OutBack))
            .Join(group.DOFade(1f, inTime))
            .AppendInterval(holdTime)
            .Append(box.DOAnchorPos(hidden, outTime).SetEase(Ease.InQuad))
            .Join(group.DOFade(0f, outTime))
            .OnComplete(PlayNext);
    }

    // 업적명 길이에 맞춰 박스 폭 조절 (Title은 박스 왼쪽 기준으로 고정돼 있음)
    private void FitWidth()
    {
        label.ForceMeshUpdate();
        var lr = label.rectTransform;
        float textW = label.GetPreferredValues(label.text).x;
        lr.sizeDelta = new Vector2(textW, lr.sizeDelta.y);
        float w = Mathf.Max(minWidth, lr.anchoredPosition.x + textW + rightPadding);
        box.sizeDelta = new Vector2(w, box.sizeDelta.y);
    }
}
