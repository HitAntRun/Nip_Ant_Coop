using UnityEngine;
using UnityEngine.UI;

public class MuteSelector : MonoBehaviour
{
    [SerializeField] private Button offButton;
    [SerializeField] private Button onButton;
    [SerializeField] private ButtonHover offHover;
    [SerializeField] private ButtonHover onHover;
    [SerializeField] private EyeVolumeBar[] bars;

    private void Awake()
    {
        if (offButton != null) offButton.onClick.AddListener(() => Set(false));
        if (onButton != null) onButton.onClick.AddListener(() => Set(true));
    }

    private void OnEnable() => Refresh();

    private void Set(bool muted)
    {
        SoundManager.instance?.SetMuted(muted);
        PlayerPrefs.Save();
        Refresh();
    }

    private void Refresh()
    {
        bool muted = SoundManager.instance != null && SoundManager.instance.IsMuted;
        if (offHover != null) offHover.SetSelected(!muted);
        if (onHover != null) onHover.SetSelected(muted);
        if (bars == null) return;
        foreach (var b in bars) if (b != null) b.Refresh();
    }
}
