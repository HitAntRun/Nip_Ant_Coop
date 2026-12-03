using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoreSlot : MonoBehaviour
{
    [SerializeField] private Button button;        // 검은 배경(BG)에 붙은 Button
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private GameObject starIcon;  // 왼쪽 별 (해금된 칸만)
    [SerializeField] private GameObject nextIcon;  // 오른쪽 화살표 (장식)
    [SerializeField] private GameObject lockIcon;  // 오른쪽 자물쇠
    [SerializeField] private CanvasGroup group;
    [SerializeField] private ButtonHover hover;

    [Header("Locked")]
    [SerializeField, Range(0f, 1f)] private float lockedAlpha = 0.55f;
    [SerializeField] private string lockedKey = "ach_locked";   // 도전과제 "???" 키 재사용
    [SerializeField] private string lockedFallback = "???";

    private LoreData data;
    private System.Action<LoreData> onClick;

    void Awake() => button.onClick.AddListener(() => { if (data != null) onClick?.Invoke(data); });

    public void Bind(LoreData d, int index, bool unlocked, System.Action<LoreData> click)
    {
        data = d;
        onClick = click;

        string title = unlocked ? d.Title : Loc.Get(Loc.UI, lockedKey, lockedFallback);
        titleText.text = $"{index + 1}. {title}";

        starIcon.SetActive(unlocked);
        nextIcon.SetActive(unlocked);
        lockIcon.SetActive(!unlocked);

        button.interactable = unlocked;
        group.alpha = unlocked ? 1f : lockedAlpha;
        if (hover) hover.enabled = unlocked;
    }
}