using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MainLoreSlot : MonoBehaviour, IPointerEnterHandler
{
    [SerializeField] private Button button;
    [SerializeField] private Image orb;
    [SerializeField] private Image bulb;
    [SerializeField] private GameObject lockedEyes;
    [SerializeField] private TMP_Text numberText;
    [SerializeField] private TMP_Text titleText;

    [Header("NEW 뱃지 (비워 두면 생략)")]
    [SerializeField] private GameObject newBadge;

    [Header("Sprites")]
    [SerializeField] private Sprite orbOriginal;
    [SerializeField] private Sprite orbDefault;
    [SerializeField] private Sprite bulbOff;
    [SerializeField] private Sprite bulbOn;

    [Header("Title Color")]
    [SerializeField] private Color titleNormal   = new Color32(0xC8, 0xC8, 0xC8, 0xFF);
    [SerializeField] private Color titleOriginal = new Color32(0xE8, 0xDE, 0xC7, 0xFF);
    [SerializeField] private Color titleSelected = Color.white;
    [SerializeField] private Color titleLocked   = new Color32(0x8A, 0x8A, 0x8A, 0xFF);

    [Header("Selected")]
    [SerializeField] private float selectedOrbScale = 1.08f;

    [Header("Locked")]
    [SerializeField] private string lockedKey = "ach_locked";
    [SerializeField] private string lockedFallback = "???";

    [Header("SFX")]
    [SerializeField] private string hoverSfxId = "ui_hover";

    private int index;
    private bool unlocked;
    private System.Action<int> onClick;

    void Awake()
    {
        if (button != null) button.onClick.AddListener(() => { if (unlocked) onClick?.Invoke(index); });
    }

    public void Bind(LoreData d, int i, LoreView view, bool isNew, bool selected, System.Action<int> click)
    {
        index = i;
        onClick = click;
        unlocked = view != LoreView.Locked;
        bool original = view == LoreView.Original;

        if (numberText) numberText.text = (i + 1).ToString("D2");
        titleText.text = unlocked ? d.Title(view) : Loc.Get(Loc.UI, lockedKey, lockedFallback);
        titleText.color = !unlocked ? titleLocked
                        : selected ? titleSelected
                        : original ? titleOriginal
                        : titleNormal;

        if (orb != null)
        {
            orb.sprite = original ? orbOriginal : orbDefault;
            orb.rectTransform.localScale = Vector3.one * (selected ? selectedOrbScale : 1f);
        }

        if (bulb != null)
        {
            bulb.gameObject.SetActive(unlocked);
            bulb.sprite = original ? bulbOn : bulbOff;
        }
        if (lockedEyes != null) lockedEyes.SetActive(!unlocked);
        if (newBadge != null) newBadge.SetActive(unlocked && isNew);

        if (button != null) button.interactable = unlocked;
    }

    public void OnPointerEnter(PointerEventData e)
    {
        if (unlocked && !string.IsNullOrEmpty(hoverSfxId))
            SoundManager.instance?.PlaySfx(hoverSfxId);
    }
}
