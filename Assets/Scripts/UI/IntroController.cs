using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Settings;

// 게임 실행 시 한 번만 나오는 인트로: Hit And Run → 안내 문구 → 메인 화면
public class IntroController : MonoBehaviour
{
    [Header("Title")]
    [SerializeField] private CanvasGroup titleGroup;
    [SerializeField] private RectTransform hitText;
    [SerializeField] private float titleDuration = 2f;      // 페이드 포함 전체 시간
    [SerializeField] private float jumpDelay = 0.6f;
    [SerializeField] private float jumpHeight = 40f;
    [SerializeField] private float jumpAngle = 15f;         // 튀어오를 때 기울어지는 각도 (양수 = 반시계 방향)
    [SerializeField] private float jumpUpTime = 0.15f;
    [SerializeField] private float jumpDownTime = 0.35f;

    [Header("Hit VFX")]
    [SerializeField] private PixelFX hitFx;                 // 파편·링 모양은 PixelFX의 Found 프리셋에서 조절
    [SerializeField] private Vector2 hitFxPoint = new Vector2(0.75f, 0.35f); // Hit 글자 안에서 맞는 위치 (0,0 = 왼쪽 아래)
    [SerializeField] private float shakeStrength = 12f;     // 맞는 순간 글자 전체가 흔들리는 세기
    [SerializeField] private float shakeTime = 0.2f;
    [SerializeField] private string hitSfxId = "ingame_click"; // SFX_Library의 id

    [Header("Disclaimer")]
    [SerializeField] private CanvasGroup disclaimerGroup;
    [SerializeField] private TMP_Text disclaimerText;
    [SerializeField] private float disclaimerDuration = 4f; // 페이드 포함 전체 시간
    [SerializeField] private string disclaimerKey = "intro_disclaimer";
    [SerializeField, TextArea] private string disclaimerFallback =
        "이 게임은 허구이며,\n실제 인물, 단체, 인종, 사건과 무관합니다.";

    [Header("Common")]
    [SerializeField] private float fadeTime = 0.5f;
    [SerializeField] private float gap = 0.3f;
    [SerializeField] private string nextScene = "SC_Main";

    private void Awake()
    {
        titleGroup.alpha = 0f;
        disclaimerGroup.alpha = 0f;
    }

    private IEnumerator Start()
    {
        yield return LocalizationSettings.InitializationOperation;
        disclaimerText.text = Loc.Get(Loc.UI, disclaimerKey, disclaimerFallback);
        yield return null;   // 첫 프레임 끊김이 페이드에 섞이지 않게

        // 1. Hit And Run
        Sequence title = FadeInOut(titleGroup, titleDuration);
        title.Insert(jumpDelay,
            hitText.DOAnchorPosY(jumpHeight, jumpUpTime).SetRelative().SetEase(Ease.OutQuad));
        title.Insert(jumpDelay,
            hitText.DOLocalRotate(new Vector3(0f, 0f, jumpAngle), jumpUpTime).SetEase(Ease.OutQuad));
        title.Insert(jumpDelay + jumpUpTime,
            hitText.DOAnchorPosY(-jumpHeight, jumpDownTime).SetRelative().SetEase(Ease.OutBounce));
        title.Insert(jumpDelay + jumpUpTime,
            hitText.DOLocalRotate(Vector3.zero, jumpDownTime).SetEase(Ease.OutBounce));
        title.InsertCallback(jumpDelay, PlayHitFx);
        title.Insert(jumpDelay,
            ((RectTransform)titleGroup.transform).DOShakeAnchorPos(shakeTime, shakeStrength, 30));
        yield return title.WaitForCompletion();
        yield return new WaitForSeconds(gap);

        // 2. 안내 문구
        yield return FadeInOut(disclaimerGroup, disclaimerDuration).WaitForCompletion();

        // 3. 메인 화면
        SceneRouter.LoadDirect(nextScene);
    }

    // Overlay 캔버스라 월드 좌표가 곧 화면 좌표
    private void PlayHitFx()
    {
        if (!string.IsNullOrEmpty(hitSfxId)) SoundManager.instance?.PlayUiSfx(hitSfxId);

        if (hitFx == null) return;
        Rect r = hitText.rect;
        var local = new Vector3(Mathf.Lerp(r.xMin, r.xMax, hitFxPoint.x),
                                Mathf.Lerp(r.yMin, r.yMax, hitFxPoint.y), 0f);
        hitFx.PlayFound(hitText.TransformPoint(local));
    }

    private Sequence FadeInOut(CanvasGroup group, float duration)
    {
        float outAt = Mathf.Max(fadeTime, duration - fadeTime);
        return DOTween.Sequence()
            .Insert(0f, group.DOFade(1f, fadeTime))
            .Insert(outAt, group.DOFade(0f, fadeTime))
            .SetLink(gameObject);
    }
}
