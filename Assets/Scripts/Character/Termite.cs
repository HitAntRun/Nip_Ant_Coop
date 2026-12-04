using System.Collections;
using TMPro;
using UnityEngine;

public class Termite : MonoBehaviour
{
    [Header("Report Fade")]
    [SerializeField] private float holdBeforeFade = 1f;
    [SerializeField] private float fadeDuration   = 0.5f;

    [Header("Escape (도망 흰개미 대시 연출)")]
    [SerializeField] private Sprite escapeSilhouette;
    public Sprite EscapeSilhouette => escapeSilhouette;

    private TermiteSpawnInfo info;
    private AntMonologue monologue;
    private bool dying;
    public bool IsDying => dying;
    public bool IsUntargetable
    {
        get
        {
            if (dying) return true;
            var ev = GetComponent<EvasiveTermite>();
            return ev != null && ev.IsEscaping;
        }
    }
    public event System.Action<Termite> Reported;

    void Awake() => monologue = GetComponent<AntMonologue>();

    public void Init(TermiteSpawnInfo i) => info = i;

    public void Judge()
    {
        if (dying) return;
        if (StageFlow.instance != null && StageFlow.instance.IsEnded) return;

        var col = GetComponentInChildren<Collider>();
        Vector3 fxPos = col != null ? col.bounds.center : transform.position;

        if (info != null && info.isReal)
        {
            // 도망 흰개미: 남은 도망 횟수가 있으면 이번 클릭은 도망만 하고 카운트하지 않음
            var evasive = GetComponent<EvasiveTermite>();
            if (evasive != null && evasive.TryEscape()) return;

            if (evasive != null && evasive.ReappearTime >= 0f)
                AchievementRules.OnEvasiveCaught(Time.time - evasive.ReappearTime);

            dying = true;

            foreach (var c in GetComponentsInChildren<Collider>(true))
                c.enabled = false;

            PixelFX.instance?.PlayFoundAtWorld(fxPos);
            SoundManager.instance?.PlaySfx("ant_found");
            InteractionPopup.instance?.ShowTermiteFound(monologue);
            AntCounter.instance?.AddFound();
            TutorialController.instance?.NotifyReportAnt();
            Reported?.Invoke(this);

            StartCoroutine(FadeOutAndDie());
        }
        else
        {
            PixelFX.instance?.PlayWrongAtWorld(fxPos);
            SoundManager.instance?.PlaySfx("ant_wrong");
            CameraShake.instance?.Shake();
            WarningVignette.instance?.Flash();
            InteractionPopup.instance?.ShowWrongTarget(monologue);
            if (GameFlow.CurrentStage != "Tutorial")
            {
                AntCounter.instance?.AddWrong();
            }
        }
    }

    private IEnumerator FadeOutAndDie()
    {
        yield return new WaitForSeconds(holdBeforeFade);

        if (monologue != null) monologue.FreezeForFade();

        var sprites = GetComponentsInChildren<SpriteRenderer>(true);
        var texts   = GetComponentsInChildren<TMP_Text>(true);

        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float a = 1f - Mathf.Clamp01(t / fadeDuration);

            foreach (var sr in sprites)
            {
                if (sr == null) continue;
                var c = sr.color;
                sr.color = new Color(c.r, c.g, c.b, a);
            }
            foreach (var tx in texts)
            {
                if (tx == null) continue;
                tx.alpha = a;
            }
            yield return null;
        }

        Destroy(gameObject);
    }
}