using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class EmilMonologue : MonoBehaviour
{
    [SerializeField] private Image dotTrail;
    [SerializeField] private Sprite[] buildUpFrames;
    [SerializeField] private Image growImage;
    [SerializeField] private Sprite[] growFrames;
    [SerializeField] private RectTransform textBubble;
    [SerializeField] private TMP_Text lineText;
    [SerializeField] private bool keepTrail = true;

    [SerializeField] private Vector4 textPadding = new Vector4(22f, 32f, 22f, 16f);
    [SerializeField] private float maxTextWidth = 300f;
    [SerializeField] private float pixelScale = 2.5f;

    [SerializeField] private float startDelay = 0.4f;
    [SerializeField] private float frameInterval = 0.18f;
    [SerializeField] private float charInterval = 0.04f;
    [SerializeField] private float holdTime = 3f;
    [SerializeField] private float repeatInterval = 5f;
    [SerializeField] private bool loop = true;

    [SerializeField] private EmilIdle emilIdle;
    [SerializeField] private Sprite[] lineExpressions;

    [SerializeField] private string[] lineKeys = { "emil_mono_0", "emil_mono_1", "emil_mono_2" };
    [SerializeField, TextArea] private string[] fallbackLines =
    {
        "흰개미들이 어디있을까?",
        "아빠의 복수를 꼭...",
        "마을이 안전해야하는데...",
    };

    private Sequence seq;
    private int lastIndex = -1;

    private void Awake() => HideAll();

    public void Play()
    {
        Stop();
        if (lineKeys == null || lineKeys.Length == 0 || !dotTrail || !textBubble || !lineText) return;
        PlayCycle(startDelay);
    }

    private void PlayCycle(float delay)
    {
        string line = PickLine();
        Sprite face = (lineExpressions != null && lastIndex < lineExpressions.Length)
            ? lineExpressions[lastIndex] : null;

        seq = DOTween.Sequence().SetUpdate(true);
        seq.AppendInterval(delay);

        AppendFrames(dotTrail, buildUpFrames);
        seq.AppendCallback(() =>
        {
            lineText.text = line;
            lineText.maxVisibleCharacters = 0;
            FitBubbleToText(line);
            ShowFlatLine();
        });
        seq.AppendInterval(frameInterval);

        seq.AppendCallback(() =>
        {
            if (growImage) growImage.gameObject.SetActive(false);
            if (!keepTrail) dotTrail.gameObject.SetActive(false);
            textBubble.localScale = Vector3.one;
            textBubble.gameObject.SetActive(true);
            lineText.ForceMeshUpdate();
            if (emilIdle && face) emilIdle.SetExpression(face);
        });
        seq.AppendInterval(frameInterval);

        seq.Append(DOVirtual.Float(0f, 1f, Mathf.Max(0.01f, line.Length * charInterval), t =>
        {
            int count = lineText.textInfo.characterCount;
            lineText.maxVisibleCharacters = Mathf.CeilToInt(t * count);
        }).SetEase(Ease.Linear));

        seq.AppendInterval(holdTime);

        seq.AppendCallback(() =>
        {
            textBubble.gameObject.SetActive(false);
            ShowFlatLine();
            if (emilIdle) emilIdle.ClearExpression();
        });
        seq.AppendInterval(frameInterval);
        seq.AppendCallback(() => { if (growImage) growImage.gameObject.SetActive(false); });

        AppendFramesReversed(dotTrail, buildUpFrames);

        if (loop)
            seq.OnComplete(() => PlayCycle(repeatInterval));
    }

    private string PickLine()
    {
        int idx = Random.Range(0, lineKeys.Length);
        if (lineKeys.Length > 1 && idx == lastIndex)
            idx = (idx + 1 + Random.Range(0, lineKeys.Length - 1)) % lineKeys.Length;
        lastIndex = idx;

        string fallback = (fallbackLines != null && idx < fallbackLines.Length) ? fallbackLines[idx] : "";
        return Loc.Get(Loc.UI, lineKeys[idx], fallback);
    }

    private void FitBubbleToText(string line)
    {
        RectTransform lineRect = lineText.rectTransform;
        lineText.margin = Vector4.zero;
        lineText.alignment = TextAlignmentOptions.Center;
        lineRect.anchorMin = Vector2.zero;
        lineRect.anchorMax = Vector2.one;
        lineRect.offsetMin = new Vector2(textPadding.x, textPadding.w);
        lineRect.offsetMax = new Vector2(-textPadding.z, -textPadding.y);

        Vector2 pref = lineText.GetPreferredValues(line, maxTextWidth, 0f);
        float w = Mathf.Ceil(Mathf.Min(pref.x, maxTextWidth)) + textPadding.x + textPadding.z;
        float h = Mathf.Ceil(pref.y) + textPadding.y + textPadding.w;
        textBubble.sizeDelta = new Vector2(w, h);
    }

    private void ShowFlatLine()
    {
        if (!growImage || growFrames == null || growFrames.Length == 0) return;

        Image bubbleImage = textBubble.GetComponent<Image>();
        growImage.sprite = growFrames[0];
        growImage.type = Image.Type.Sliced;
        if (bubbleImage) growImage.pixelsPerUnitMultiplier = bubbleImage.pixelsPerUnitMultiplier;

        RectTransform g = growImage.rectTransform;
        g.anchorMin = textBubble.anchorMin;
        g.anchorMax = textBubble.anchorMax;
        g.pivot = textBubble.pivot;

        float tile = 32f * pixelScale;
        Vector2 size = textBubble.sizeDelta;
        g.sizeDelta = new Vector2(size.x, tile);

        float bubbleCenter = (2f * pixelScale + size.y - 8f * pixelScale) * 0.5f;
        float lineCenter = 13f * pixelScale;

        float bubbleBottom = textBubble.anchoredPosition.y - textBubble.pivot.y * size.y;
        float lineBottom = bubbleBottom + bubbleCenter - lineCenter;
        g.anchoredPosition = new Vector2(textBubble.anchoredPosition.x, lineBottom + g.pivot.y * tile);

        growImage.gameObject.SetActive(true);
    }

    private void AppendFrames(Image target, Sprite[] frames)
    {
        if (!target || frames == null) return;
        foreach (Sprite frame in frames)
        {
            Sprite f = frame;
            seq.AppendCallback(() =>
            {
                target.gameObject.SetActive(true);
                target.sprite = f;
            });
            seq.AppendInterval(frameInterval);
        }
    }

    private void AppendFramesReversed(Image target, Sprite[] frames)
    {
        if (!target || frames == null) return;
        for (int i = frames.Length - 1; i >= 0; i--)
        {
            Sprite f = frames[i];
            seq.AppendCallback(() =>
            {
                target.gameObject.SetActive(true);
                target.sprite = f;
            });
            seq.AppendInterval(frameInterval);
        }
        seq.AppendCallback(() => target.gameObject.SetActive(false));
    }

    public void Stop()
    {
        seq?.Kill();
        seq = null;
        DOTween.Kill(this);
        HideAll();
        if (emilIdle) emilIdle.ClearExpression();
    }

    private void HideAll()
    {
        if (dotTrail) dotTrail.gameObject.SetActive(false);
        if (growImage) growImage.gameObject.SetActive(false);
        if (textBubble) textBubble.gameObject.SetActive(false);
    }

    private void OnDestroy() => Stop();
}
