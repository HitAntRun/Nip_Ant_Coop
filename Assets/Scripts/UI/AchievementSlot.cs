using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class AchievementSlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text nameText;

    [Header("Locked")]
    [SerializeField] private Sprite lockedIcon;
    [SerializeField] private Color lockedColor = Color.white;
    [SerializeField] private string lockedNameKey = "ach_locked";
    [SerializeField] private string lockedNameFallback = "???";

    [Header("Orb (메인화면용, 비우면 무시)")]
    [SerializeField] private Image orb;
    [SerializeField] private GameObject lockedEyes;
    [SerializeField] private Sprite orbUnlocked;
    [SerializeField] private Sprite orbLocked;

    [Header("Name Color (메인화면용)")]
    [SerializeField] private bool tintName = false;
    [SerializeField] private Color nameUnlockedColor = new Color32(0xEF, 0xEF, 0xEF, 0xFF);
    [SerializeField] private Color nameLockedColor   = new Color32(0x5E, 0x5E, 0x5E, 0xFF);

    private AchievementData data;
    private bool unlocked;

    public void Bind(AchievementData d, bool isUnlocked)
    {
        data = d;
        unlocked = isUnlocked;
        icon.sprite   = unlocked ? d.icon : lockedIcon;
        icon.color = unlocked ? Color.white : lockedColor;
        nameText.text = unlocked ? d.Name : Loc.Get(Loc.UI, lockedNameKey, lockedNameFallback);

        if (orb != null)
            orb.sprite = unlocked ? orbUnlocked : orbLocked;

        if (lockedEyes != null)              // 메인화면용 프리팹에서만 아이콘 ↔ 눈 전환
        {
            lockedEyes.SetActive(!unlocked);
            icon.gameObject.SetActive(unlocked);
        }

        if (tintName)
            nameText.color = unlocked ? nameUnlockedColor : nameLockedColor;
    }

    public void OnPointerEnter(PointerEventData e)
    {
        if (data == null) return;
        AchievementTooltip.instance?.Show(
            data.Tooltip,
            unlocked ? data.Tmi : null,
            (RectTransform)transform);
    }

    public void OnPointerExit(PointerEventData e) => AchievementTooltip.instance?.Hide();
}