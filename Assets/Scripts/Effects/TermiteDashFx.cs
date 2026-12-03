using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TermiteDashFx : MonoBehaviour
{
    private static TermiteDashFx inst;

    [SerializeField] private float dashTime   = 0.9f;
    [SerializeField] private float height     = 600f;
    [SerializeField] private float dimAlpha   = 0.45f;
    [SerializeField] private float dimFade    = 0.2f;
    [SerializeField] private float bobHeight  = 14f;
    [SerializeField] private float bobSpeed   = 20f;
    [SerializeField] private float ghostLag   = 0.06f;
    [SerializeField] private float shakeTime  = 0.2f;
    [SerializeField] private float shakePower = 0.08f;
    [SerializeField] private int   sortingOrder = 450;

    private static readonly float[] GhostAlpha = { 0.35f, 0.2f, 0.1f };

    private Sprite sprite;
    private RectTransform canvasRect, root, body;
    private Image dim, bodyImg;
    private RectTransform[] ghosts;
    private Image[] ghostImgs;

    public static TermiteDashFx Get(Sprite s)
    {
        if (inst == null)
        {
            inst = new GameObject("TermiteDashFx").AddComponent<TermiteDashFx>();
            inst.Build();
        }
        if (s != null) inst.SetSprite(s);
        return inst;
    }

    void OnDestroy() { if (inst == this) inst = null; }

    private void Build()
    {
        var canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;
        var scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        canvasRect = (RectTransform)transform;

        root = NewRect("Root", canvasRect);
        Stretch(root);

        dim = NewRect("Dim", root).gameObject.AddComponent<Image>();
        Stretch(dim.rectTransform);
        dim.color = new Color(0, 0, 0, 0);
        dim.raycastTarget = false;

        ghosts = new RectTransform[GhostAlpha.Length];
        ghostImgs = new Image[GhostAlpha.Length];
        for (int i = GhostAlpha.Length - 1; i >= 0; i--)
        {
            ghosts[i] = NewRect("Ghost" + i, root);
            ghostImgs[i] = Setup(ghosts[i], new Color(1, 1, 1, GhostAlpha[i]));
        }
        body = NewRect("Silhouette", root);
        bodyImg = Setup(body, Color.white);

        root.gameObject.SetActive(false);
    }

    private static Image Setup(RectTransform rt, Color c)
    {
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        var img = rt.gameObject.AddComponent<Image>();
        img.color = c;
        img.raycastTarget = false;
        img.preserveAspect = true;
        return img;
    }

    private void SetSprite(Sprite s)
    {
        if (sprite == s) return;
        sprite = s;
        bodyImg.sprite = s;
        foreach (var g in ghostImgs) g.sprite = s;
    }

    public IEnumerator Play(bool leftToRight)
    {
        if (sprite == null)
        {
            Debug.LogWarning("TermiteDashFx: 실루엣 스프라이트가 없음 (Termite 프리팹의 Escape Silhouette 확인)");
            yield break;
        }

        float aspect = sprite.rect.width / sprite.rect.height;
        Vector2 size = new Vector2(height * aspect, height);
        body.sizeDelta = size;
        foreach (var g in ghosts) g.sizeDelta = size;

        Vector3 flip = new Vector3(leftToRight ? -1f : 1f, 1f, 1f);
        body.localScale = flip;
        foreach (var g in ghosts) g.localScale = flip;

        Canvas.ForceUpdateCanvases();
        float half = canvasRect.rect.width * 0.5f + size.x;
        float from = leftToRight ? -half : half, to = -from;

        root.gameObject.SetActive(true);
        CameraShake.instance?.Shake(shakeTime, shakePower);

        float total = dashTime + ghostLag * ghosts.Length;
        for (float t = 0f; t < total; t += Time.deltaTime)
        {
            float fade = Mathf.Clamp01(Mathf.Min(t, total - t) / dimFade);
            dim.color = new Color(0, 0, 0, dimAlpha * fade);

            Place(body, from, to, t / dashTime, t);
            for (int i = 0; i < ghosts.Length; i++)
                Place(ghosts[i], from, to, (t - ghostLag * (i + 1)) / dashTime, t);
            yield return null;
        }

        root.gameObject.SetActive(false);
    }

    private void Place(RectTransform rt, float from, float to, float p, float time)
    {
        p = Mathf.Clamp01(p);
        float e = p * p * (3f - 2f * p);
        rt.anchoredPosition = new Vector2(Mathf.Lerp(from, to, e),
                                          Mathf.Abs(Mathf.Sin(time * bobSpeed)) * bobHeight);
    }

    private static RectTransform NewRect(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    private static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }
}
