using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform), typeof(CanvasGroup))]
public class AchievementTooltip : MonoBehaviour
{
    public static AchievementTooltip instance;

    [SerializeField] private TMP_Text conditionText;
    [SerializeField] private TMP_Text tmiText;
    [SerializeField] private GameObject divider; 
    
    [SerializeField] private RectTransform bounds;

    [SerializeField] private float gap = 8f;            // 칸과 툴팁 사이 간격
    [SerializeField] private float fadeDuration = 0.12f;
    
    [SerializeField] private float minWidth = 140f;
    [SerializeField] private float maxWidth = 320f;   // 이보다 길면 줄바꿈

    private VerticalLayoutGroup layout;

    private RectTransform rect;
    private CanvasGroup group;
    private Tween tween;
    private readonly Vector3[] corners = new Vector3[4];

    void Awake()
    {
        instance = this;
        rect  = (RectTransform)transform;
        group = GetComponent<CanvasGroup>();
        layout = GetComponent<VerticalLayoutGroup>();
        if (bounds == null) bounds = (RectTransform)rect.parent;

        group.alpha = 0f;
        group.blocksRaycasts = false;   // 툴팁이 마우스를 가로채면 Exit→Enter가 반복되며 깜빡임
        group.interactable   = false;
    }

    public void Show(string condition, string tmi, RectTransform target)
    {
        conditionText.text = condition;

        bool hasTmi = !string.IsNullOrEmpty(tmi);
        tmiText.text = hasTmi ? tmi : "";
        tmiText.gameObject.SetActive(hasTmi);           // 비활성화하면 레이아웃에서 빠져서 박스가 줄어듦
        if (divider) divider.SetActive(hasTmi);
        
        float textW = conditionText.GetPreferredValues(condition).x;
        if (hasTmi) textW = Mathf.Max(textW, tmiText.GetPreferredValues(tmi).x);
        float w = Mathf.Clamp(Mathf.Ceil(textW) + 1f + layout.padding.horizontal, minWidth, maxWidth);
        rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, w);
        LayoutRebuilder.ForceRebuildLayoutImmediate(rect);

        if (w >= maxWidth)
        {
            conditionText.ForceMeshUpdate();
            float lineW = conditionText.GetRenderedValues(true).x;
            if (hasTmi)
            {
                tmiText.ForceMeshUpdate();
                lineW = Mathf.Max(lineW, tmiText.GetRenderedValues(true).x);
            }
            w = Mathf.Clamp(Mathf.Ceil(lineW) + 1f + layout.padding.horizontal, minWidth, maxWidth);
            rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, w);
            LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
        }
        Vector2 size = rect.rect.size;

        // 2) 칸의 모서리를 bounds 좌표계로 변환 (0 = 왼쪽 아래, 2 = 오른쪽 위)
        target.GetWorldCorners(corners);
        Vector2 bl = bounds.InverseTransformPoint(corners[0]);
        Vector2 tr = bounds.InverseTransformPoint(corners[2]);
        Rect area  = bounds.rect;

        // 3) 위에 들어가면 위, 아니면 아래
        bool above = tr.y + gap + size.y <= area.yMax;
        rect.pivot = new Vector2(0.5f, above ? 0f : 1f);
        float y = above ? tr.y + gap : bl.y - gap;

        // 4) 가로는 칸 가운데 기준, 영역 밖으로 나가지 않게 보정
        float x = (bl.x + tr.x) * 0.5f;
        x = Mathf.Clamp(x, area.xMin + size.x * 0.5f, area.xMax - size.x * 0.5f);

        rect.position = bounds.TransformPoint(new Vector3(x, y, 0f));

        tween?.Kill();
        tween = group.DOFade(1f, fadeDuration).SetUpdate(true);
    }

    public void Hide()
    {
        tween?.Kill();
        tween = group.DOFade(0f, fadeDuration).SetUpdate(true);
    }

    void OnDisable()                     // 탭 전환·패널 닫힘 시 잔상 제거
    {
        tween?.Kill();
        if (group) group.alpha = 0f;
    }

    void OnDestroy()
    {
        if (instance == this) instance = null;
        tween?.Kill();
    }
}