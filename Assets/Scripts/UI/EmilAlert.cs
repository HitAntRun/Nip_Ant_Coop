using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 인게임 에밀 반응 알림 (왼쪽 위). SC_Ingame 캔버스에만 배치
public class EmilAlert : MonoBehaviour
{
    public static EmilAlert instance { get; private set; }

    [SerializeField] private EmilAlertData data;
    [SerializeField] private RectTransform box;
    [SerializeField] private CanvasGroup group;
    [SerializeField] private Image face;
    [SerializeField] private TMP_Text label;

    [Header("Size")]
    [SerializeField] private float rightPadding = 28f;
    [SerializeField] private float minWidth = 220f;

    [Header("Motion")]
    [SerializeField] private float inTime = 0.3f;
    [SerializeField] private float holdTime = 2f;
    [SerializeField] private float outTime = 0.25f;
    [SerializeField] private float charInterval = 0.03f;
    [SerializeField] private int maxQueue = 2;
    [SerializeField] private string sfxId = "";

    [Header("Triggers")]
    [SerializeField] private float longSearchTime = 15f;   // 이 시간 동안 못 찾으면 LongSearch
    [SerializeField] private int wrongStreakCount = 3;     // 연속 잘못 신고 횟수
    [SerializeField] private float stageStartDelay = 0.3f; // 확대 설명이 있었을 때 확대가 풀리는 연출을 기다릴 시간

    private readonly Queue<(string text, Sprite face, float hold)> queue = new Queue<(string, Sprite, float)>();
    private readonly Dictionary<EmilAlertType, float> lastTime = new Dictionary<EmilAlertType, float>();
    private Vector2 shownPos;
    private Sequence seq;
    private bool playing;
    private bool playingProp;
    private float lastFoundElapsed;   // GameTimer.Elapsed 기준 (인트로·일시정지 중엔 안 늘어남)
    private int wrongStreak;

    void Awake()
    {
        instance = this;
        shownPos = box.anchoredPosition;
        HideImmediate();
    }

    void OnDestroy()
    {
        if (instance == this) instance = null;
        seq?.Kill();
    }

    void Update()
    {
        var timer = GameTimer.instance;
        if (timer == null || timer.IsUnlimited || IsBlocked) return;

        if (timer.Elapsed - lastFoundElapsed >= longSearchTime)
        {
            lastFoundElapsed = timer.Elapsed;   // 계속 못 찾으면 다시 longSearchTime 뒤에
            Say(EmilAlertType.LongSearch);
        }
    }

    // 스테이지 시작 대사: stage intro(확대 설명)가 끝난 뒤에 띄움 (GameTimer.Begin에서 호출)
    public void SayStageStart() => StartCoroutine(StageStartRoutine());

    private IEnumerator StageStartRoutine()
    {
        var tc = TutorialController.instance;
        bool hadIntro = false;

        // TutorialController가 꺼질 때까지 대기
        // (intro 없는 스테이지는 1프레임 뒤, Stage2_1은 확대가 풀린 뒤에 꺼짐)
        while (tc != null && tc.enabled)
        {
            if (tc.IsBlocking) hadIntro = true;
            yield return null;
        }

        if (hadIntro && stageStartDelay > 0f)
            yield return new WaitForSeconds(stageStartDelay);

        Say(EmilAlertType.StageStart);
    }

    // AntCounter.AddFound에서 호출
    public void NotifyFound(int remaining, bool endless)
    {
        wrongStreak = 0;
        if (GameTimer.instance != null) lastFoundElapsed = GameTimer.instance.Elapsed;
        if (!endless && remaining == 1) Say(EmilAlertType.LastOne);
    }

    // AntCounter.AddWrong에서 호출
    public void NotifyWrong()
    {
        if (++wrongStreak < wrongStreakCount) return;
        wrongStreak = 0;
        Say(EmilAlertType.WrongStreak);
    }

    private bool IsBlocked =>
        GameFlow.CurrentStage == "Tutorial" ||
        (StageFlow.instance != null && StageFlow.instance.IsEnded) ||
        (TutorialController.instance != null && TutorialController.instance.IsBlocking);

    public void Say(EmilAlertType type)
    {
        if (!TryPick(type, out var line)) return;
        queue.Enqueue(line);
        while (queue.Count > maxQueue) queue.Dequeue();   // 밀리면 오래된 것부터 버림

        if (playingProp) { seq?.Kill(); playing = false; }
        if (!playing) PlayNext();
    }

    public void SayProp(EmilAlertType type)
    {
        if (playing && !playingProp) return;
        if (!TryPick(type, out var line)) return;

        seq?.Kill();
        playingProp = true;
        Play(line);
    }

    private bool TryPick(EmilAlertType type, out (string text, Sprite face, float hold) line)
    {
        line = default;
        if (IsBlocked || data == null) return false;
        var e = data.Find(type, GameFlow.CurrentStage);
        if (e == null || e.keys.Count == 0) return false;

        // 같은 종류가 cooldown 안에 또 오면 무시 (도망 연속 클릭 등)
        if (lastTime.TryGetValue(type, out float t) && Time.time - t < e.cooldown) return false;
        lastTime[type] = Time.time;

        int i = Random.Range(0, e.keys.Count);
        string fb = i < e.fallbacks.Count ? e.fallbacks[i] : "";
        line = (Loc.Get(Loc.UI, e.keys[i], fb), e.face, e.hold > 0f ? e.hold : holdTime);
        return true;
    }

    // 스테이지 종료 시 호출: 종료 대사와 겹치지 않게
    public void Clear()
    {
        queue.Clear();
        seq?.Kill();
        playing = false;
        playingProp = false;
        HideImmediate();
    }

    private Vector2 HiddenPos() => shownPos + Vector2.left * (box.sizeDelta.x + shownPos.x + 100f);

    private void HideImmediate()
    {
        box.anchoredPosition = HiddenPos();
        group.alpha = 0f;
        group.blocksRaycasts = false;
    }

    private void PlayNext()
    {
        playingProp = false;
        if (queue.Count == 0 || IsBlocked) { playing = false; return; }
        Play(queue.Dequeue());
    }

    private void Play((string text, Sprite face, float hold) line)
    {
        playing = true;

        var (text, sprite, hold) = line;
        if (face != null) { face.sprite = sprite; face.enabled = sprite != null; }
        label.text = text;
        label.maxVisibleCharacters = 0;
        FitWidth();
        if (!string.IsNullOrEmpty(sfxId)) SoundManager.instance?.PlayUiSfx(sfxId);

        Vector2 hidden = HiddenPos();
        box.anchoredPosition = hidden;
        int count = label.textInfo.characterCount;

        // SetUpdate(true) 안 씀 → 일시정지(timeScale 0) 중엔 같이 멈춤
        seq = DOTween.Sequence().SetLink(gameObject)
            .Append(box.DOAnchorPos(shownPos, inTime).SetEase(Ease.OutBack))
            .Join(group.DOFade(1f, inTime))
            .Append(DOVirtual.Float(0f, 1f, Mathf.Max(0.01f, count * charInterval),
                    k => label.maxVisibleCharacters = Mathf.CeilToInt(k * count))
                .SetEase(Ease.Linear))
            .AppendInterval(hold)
            .Append(box.DOAnchorPos(hidden, outTime).SetEase(Ease.InQuad))
            .Join(group.DOFade(0f, outTime))
            .OnComplete(PlayNext);
    }

    private void FitWidth()
    {
        label.ForceMeshUpdate();
        var lr = label.rectTransform;
        float textW = label.GetPreferredValues(label.text).x;
        lr.sizeDelta = new Vector2(textW, lr.sizeDelta.y);
        float w = Mathf.Max(minWidth, lr.anchoredPosition.x + textW + rightPadding);
        box.sizeDelta = new Vector2(w, box.sizeDelta.y);
    }
}