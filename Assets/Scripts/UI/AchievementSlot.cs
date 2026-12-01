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

    private AchievementData data;
    private bool unlocked;

    public void Bind(AchievementData d, bool isUnlocked)
    {
        data = d;
        unlocked = isUnlocked;
        icon.sprite   = unlocked ? d.icon : lockedIcon;
        icon.color = unlocked ? Color.white : lockedColor;
        nameText.text = unlocked ? d.Name : Loc.Get(Loc.UI, lockedNameKey, lockedNameFallback);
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