using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EyeVolumeBar : MonoBehaviour
{
    public enum Channel { Bgm, Sfx }

    [SerializeField] private Channel channel;
    [SerializeField] private Image[] eyes;
    [SerializeField] private Sprite openSprite;
    [SerializeField] private Sprite closedSprite;
    [SerializeField] private Button minusButton;
    [SerializeField] private Button plusButton;
    [SerializeField] private TMP_Text valueText;

    private int level;
    private int Steps => eyes.Length;

    private void Awake()
    {
        if (minusButton != null) minusButton.onClick.AddListener(() => SetLevel(level - 1));
        if (plusButton != null) plusButton.onClick.AddListener(() => SetLevel(level + 1));

        for (int i = 0; i < eyes.Length; i++)
        {
            int idx = i;
            var btn = eyes[i] != null ? eyes[i].GetComponent<Button>() : null;
            if (btn != null) btn.onClick.AddListener(() => SetLevel(idx + 1 == level ? idx : idx + 1));
        }
    }

    private void OnEnable() => Refresh();
    private void OnDisable() => PlayerPrefs.Save();

    public void Refresh()
    {
        var sm = SoundManager.instance;
        float v01 = sm == null ? 0.8f : (channel == Channel.Bgm ? sm.GetBgmVolume() : sm.GetSfxVolume());
        level = Mathf.RoundToInt(v01 * Steps);
        Draw();
    }

    private void SetLevel(int v)
    {
        level = Mathf.Clamp(v, 0, Steps);
        var sm = SoundManager.instance;
        if (sm != null)
        {
            float v01 = (float)level / Steps;
            if (channel == Channel.Bgm) sm.SetBgmVolume(v01);
            else sm.SetSfxVolume(v01);
        }
        Draw();
    }

    private void Draw()
    {
        bool muted = SoundManager.instance != null && SoundManager.instance.IsMuted;

        for (int i = 0; i < eyes.Length; i++)
        {
            if (eyes[i] == null) continue;
            eyes[i].sprite = (!muted && i < level) ? openSprite : closedSprite;
            var b = eyes[i].GetComponent<Button>();
            if (b != null) b.interactable = !muted;
        }

        if (minusButton != null) minusButton.interactable = !muted;
        if (plusButton != null) plusButton.interactable = !muted;

        if (valueText != null) valueText.text = muted ? "—" : $"{level}/{Steps}";
    }
}
