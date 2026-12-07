using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoreSlot : MonoBehaviour
{
    [SerializeField] private Button button;        // 검은 배경(BG)에 붙은 Button
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private GameObject starIcon;  // 왼쪽 별 (해금된 칸만)
    [SerializeField] private Image starImage;
    [SerializeField] private Sprite officialSprite;
    [SerializeField] private Sprite originalSprite;
    [SerializeField] private GameObject nextIcon;  // 오른쪽 화살표 (장식)
    [SerializeField] private GameObject lockIcon;  // 오른쪽 자물쇠
    [SerializeField] private CanvasGroup group;
    [SerializeField] private ButtonHover hover;

    [Header("NEW 뱃지 (비워 두면 생략)")]
    [Tooltip("해금·갱신 후 아직 열어 보지 않은 항목 표시")]
    [SerializeField] private GameObject newBadge;

    [Header("Locked")]
    [SerializeField, Range(0f, 1f)] private float lockedAlpha = 0.55f;
    [SerializeField] private string lockedKey = "ach_locked";   // 도전과제 "???" 키 재사용
    [SerializeField] private string lockedFallback = "???";

    private LoreData data;
    private System.Action<LoreData> onClick;

    void Awake() => button.onClick.AddListener(() => { if (data != null) onClick?.Invoke(data); });

    public void Bind(LoreData d, int index, LoreView view, bool isNew, System.Action<LoreData> click)
    {
        data = d;
        onClick = click;
        bool unlocked = view != LoreView.Locked;

        string title = unlocked ? d.Title(view) : Loc.Get(Loc.UI, lockedKey, lockedFallback);
        titleText.text = $"{index + 1}. {title}";

        starIcon.SetActive(unlocked);
        if (starImage && unlocked)
            starImage.sprite = view == LoreView.Original ? originalSprite : officialSprite;
        if (newBadge) newBadge.SetActive(unlocked && isNew);

        nextIcon.SetActive(unlocked);
        lockIcon.SetActive(!unlocked);

        button.interactable = unlocked;
        group.alpha = unlocked ? 1f : lockedAlpha;
        if (hover) hover.enabled = unlocked;
    }
}
