using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class TutorialController : MonoBehaviour
{
    public static TutorialController instance;
    
    [SerializeField] private string nextSceneName = SceneRouter.IngameScene;
    [SerializeField] private string nextStageId   = "Stage1_1";
    [SerializeField] private Fader fader;
    [SerializeField] private bool skipLoading = true;
    private MagnifierController magnifier;
    private HiddenContainer focusing;
    private bool transitioning;
    
    public enum Trigger { Continue, ReportAnt, Rotate, Magnify }

    [System.Serializable]
    public class Step
    {
        [TextArea] public string text;
        public string locKey;
        public Trigger trigger;
        public Sprite image;
        public string focusContainerId;
        public float focusEndDelay = 0.6f;
    }
    
    [System.Serializable]
    public class StageIntro
    {
        public string stageId;
        public List<Step> steps = new();
    }

    [SerializeField] private List<StageIntro> stageIntros = new();
    private bool isStageIntro = false;

    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private TMP_Text tutorialText;
    [SerializeField] private Image stepImage;
    [SerializeField] private List<Step> steps = new();

    private int index = -1;
    private bool waitingForAction = false;
    private bool showingHint = false;

    [Header("Stage Intro")]
    [SerializeField] private float stageIntroMinTime = 1.5f;   // 이 시간 동안은 클릭해도 안 넘어감 (대사 못 보고 넘기는 것 방지)
    private float stepShownAt;

    void Awake() { instance = this; }
    void OnDestroy() { if (instance == this) instance = null; }

    void OnEnable()  => LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
    void OnDisable() => LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;

    void OnLocaleChanged(Locale _)
    {
        if (showingHint || index < 0 || index >= steps.Count || tutorialText == null) return;
        tutorialText.text = Loc.Get(Loc.UI, steps[index].locKey, steps[index].text);
    }

    public bool IsBlocking =>
        enabled && index >= 0 && index < steps.Count && (!waitingForAction || showingHint);

    public Trigger CurrentTrigger =>
        (index >= 0 && index < steps.Count) ? steps[index].trigger : Trigger.Continue;

    IEnumerator Start()
    {
        while (GoalIntro.instance != null && GoalIntro.instance.IsShowing) yield return null;
        if (GameFlow.CurrentStage != "Tutorial")
        {
            var intro = stageIntros.Find(x => x.stageId == GameFlow.CurrentStage);
            if (intro != null && intro.steps.Count > 0)
            {
                steps = intro.steps;
                isStageIntro = true;
                Next();
                yield break;
            }

            if (tutorialPanel != null) tutorialPanel.SetActive(false);
            if (stepImage != null) stepImage.gameObject.SetActive(false);
            enabled = false;
            yield break;
        }
        Next();
    }

    void Next()
    {
        index++;
        waitingForAction = false;
        showingHint = false;
        if (index >= steps.Count) { EndTutorial(); return; }

        if (tutorialPanel != null) tutorialPanel.SetActive(true);
        if (tutorialText != null)  tutorialText.text = Loc.Get(Loc.UI, steps[index].locKey, steps[index].text);
        ShowStepImage(steps[index].image);
        BeginFocusIfNeeded(steps[index]);
        stepShownAt = Time.time;
    }

    void ShowStepImage(Sprite s)
    {
        if (stepImage == null) return;
        if (s != null)
        {
            stepImage.sprite = s;
            stepImage.rectTransform.sizeDelta = new Vector2(400, 400);
            stepImage.gameObject.SetActive(true);
        }
        else stepImage.gameObject.SetActive(false);
    }

    public void Advance()
    {
        if (index < 0 || index >= steps.Count) return;
        if (transitioning) return; 
        if (isStageIntro && Time.time - stepShownAt < stageIntroMinTime) return;

        if (showingHint)
        {
            showingHint = false;
            if (tutorialPanel != null) tutorialPanel.SetActive(false);
            if (stepImage != null) stepImage.gameObject.SetActive(false);
            return;
        }

        if (waitingForAction) return;

        if (steps[index].trigger == Trigger.Continue)
        {
            if (focusing != null)
            {
                StartCoroutine(FocusOutThenNext(steps[index].focusEndDelay));
                return;
            }
            Next();
        }
        else
        {
            if (tutorialPanel != null) tutorialPanel.SetActive(false);
            if (stepImage != null) stepImage.gameObject.SetActive(false);
            waitingForAction = true;
        }
    }

    public void ShowHint(string message)
    {
        if (index < 0 || index >= steps.Count) return;
        showingHint = true;
        if (tutorialPanel != null) tutorialPanel.SetActive(true);
        if (tutorialText != null) tutorialText.text = message;
        ShowStepImage(steps[index].image);
    }

    public void NotifyReportAnt() => Check(Trigger.ReportAnt);
    public void NotifyRotate()    => Check(Trigger.Rotate);
    public void NotifyMagnify()   => Check(Trigger.Magnify);

    void Check(Trigger t)
    {
        if (index < 0 || index >= steps.Count) return;
        if (!waitingForAction || showingHint) return;
        if (steps[index].trigger == t) Next();
    }

    public bool Allows(Trigger t)
    {
        if (!enabled) return true;
        if (index < 0 || index >= steps.Count) return true;
        if (showingHint) return false;
        if (!waitingForAction) return false;
        return steps[index].trigger == t;
    }

    void EndTutorial()
    {
        if (tutorialPanel != null) tutorialPanel.SetActive(false);
        if (stepImage != null) stepImage.gameObject.SetActive(false);
        
        if (isStageIntro)
        {
            enabled = false;
            return;
        }

        var mag = FindFirstObjectByType<MagnifierController>();
        if (mag != null && mag.IsSearchMode) mag.ToggleSearchMode();

        StartCoroutine(EndRoutine());
    }

    IEnumerator EndRoutine()
    {
        if (fader != null)
            yield return fader.FadeOut();

        if (skipLoading) SceneRouter.LoadDirect(nextSceneName, nextStageId);
        else             SceneRouter.Load(nextSceneName, nextStageId);
    }
    
    void BeginFocusIfNeeded(Step s)
    {
        if (string.IsNullOrEmpty(s.focusContainerId)) return;
        if (magnifier == null) magnifier = FindFirstObjectByType<MagnifierController>();

        foreach (var c in FindObjectsByType<HiddenContainer>(FindObjectsSortMode.None))
            if (c.Id == s.focusContainerId) { focusing = c; break; }

        if (focusing != null && magnifier != null)
            magnifier.BeginFocus(focusing.transform);
    }

    IEnumerator FocusOutThenNext(float delay)
    {
        transitioning = true;
        if (tutorialPanel != null) tutorialPanel.SetActive(false);
        if (stepImage != null) stepImage.gameObject.SetActive(false);

        focusing.Open();
        yield return new WaitForSeconds(delay);

        magnifier.EndFocus();
        focusing = null;
        transitioning = false;
        Next();
    }
}