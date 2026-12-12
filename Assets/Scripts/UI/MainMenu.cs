using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject playPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject confirmPanel;
    [SerializeField] private GameObject achievementPanel;
    [SerializeField] private GameObject lorePanel;
    
    [Header("Play Panel")]
    [SerializeField] private GameObject continueButton;
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private string progressFormat = "진행중인 챕터: {0}";
    
    [Header("Flow")]
    [SerializeField] private string startStage = "Prologue";

    [Header("Animation")]
    [SerializeField] private GameObject confirmRoot;
    [SerializeField] private PanelPopup confirmPopup;

    [Header("Backdrop")]
    [SerializeField] private RectTransform menuBackdrop;
    [SerializeField] private float settingsBackdropWidth = 1500f;
    [SerializeField] private float achievementBackdropWidth = 2000f;
    [SerializeField] private float loreBackdropWidth = 2000f;
    [SerializeField] private float backdropTweenTime = 0.25f;
    private float defaultBackdropWidth = -1f;

    [Header("Title")]
    [SerializeField] private GameObject titleImage;

    public bool IsPlayOpen => playPanel != null && playPanel.activeSelf;

    private bool HasProgress => SaveManager.HasSave && GameFlow.LastStoryStage != startStage;
    
    private void Start()
    {
        Time.timeScale = 1f;

        if (menuBackdrop == null)
        {
            var go = GameObject.Find("MenuBackdrop");
            if (go != null) menuBackdrop = go.transform as RectTransform;
        }
        if (menuBackdrop != null) defaultBackdropWidth = menuBackdrop.sizeDelta.x;

        if (titleImage == null) titleImage = GameObject.Find("TitleImage");

        ShowMain();
    }
    
    private void Update()
    {
        // 디버그 스토리 점프 창이 열려 있거나 Shift+Esc(창 닫기)일 땐 메뉴 Esc 처리 안 함
        if (DebugStoryJump.IsOpen) return;
        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) return;

        if (!Input.GetKeyDown(KeyCode.Escape)) return;

        if (confirmRoot != null && confirmRoot.activeSelf) { CloseConfirm(); return; }

        if (playPanel != null && playPanel.activeSelf)     { ShowMain(); return; }
        if (settingsPanel != null && settingsPanel.activeSelf) { ShowMain(); return; }
        if (achievementPanel != null && achievementPanel.activeSelf) { ShowMain(); return; }
        if (lorePanel != null && lorePanel.activeSelf) { ShowMain(); return; }
    }
    
    void OnEnable()  { LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged; }
    void OnDisable() { LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged; }
    
    void OnLocaleChanged(Locale _)
    {
        if (playPanel != null && playPanel.activeSelf) RefreshPlayPanel();
    }

    public void ShowOnly(GameObject target)
    {
        if (mainPanel != null) mainPanel.SetActive(mainPanel == target);
        if (playPanel != null) playPanel.SetActive(playPanel == target);
        if(settingsPanel != null) settingsPanel.SetActive(settingsPanel == target);
        if (achievementPanel != null) achievementPanel.SetActive(achievementPanel == target);
        if (lorePanel != null) lorePanel.SetActive(lorePanel == target);

        bool settingsOpen    = settingsPanel != null && settingsPanel == target;
        bool achievementOpen = achievementPanel != null && achievementPanel == target;
        bool loreOpen        = lorePanel != null && lorePanel == target;

        float width = settingsOpen    ? settingsBackdropWidth
                    : achievementOpen ? achievementBackdropWidth
                    : loreOpen        ? loreBackdropWidth
                    : defaultBackdropWidth;
        UpdateBackdrop(width);
        if (titleImage != null) titleImage.SetActive(!(settingsOpen || achievementOpen || loreOpen));
    }

    private void UpdateBackdrop(float target)
    {
        if (menuBackdrop == null || defaultBackdropWidth < 0f) return;

        menuBackdrop.DOKill();
        DOTween.To(() => menuBackdrop.sizeDelta.x,
                   x => menuBackdrop.sizeDelta = new Vector2(x, menuBackdrop.sizeDelta.y),
                   target, backdropTweenTime)
               .SetTarget(menuBackdrop)
               .SetEase(Ease.OutQuad)
               .SetUpdate(true);
    }

    public void ShowMain()
    {
        ShowOnly(mainPanel);
    }
    
    public void ShowPlay()
    {
        ShowOnly(playPanel);
        RefreshPlayPanel();
    }

    public void ShowSettings()
    {
        ShowOnly(settingsPanel);
    }

    public void ShowAchievements()
    {
        ShowOnly(achievementPanel);
    }

    public void ShowLore()
    {
        ShowOnly(lorePanel);
    }
    
    public void RefreshPlayPanel()
    {
        bool has = HasProgress;

        if (continueButton != null) continueButton.SetActive(has);

        if (progressText != null)
        {
            progressText.gameObject.SetActive(has);
            if (has) progressText.text = string.Format(
                Loc.Get(Loc.UI, "progress", progressFormat), ProgressLabel());
        }
    }
    
    // 엔딩 진행 중이면 어떤 엔딩이든 "Ending" (언어 상관없이 영어 고정), 아니면 챕터 번호
    private static string ProgressLabel()
    {
        string stage = GameFlow.LastStoryStage;
        if (!string.IsNullOrEmpty(stage) && stage.StartsWith("End_"))
            return "Ending";
        return GameFlow.ChapterNumber.ToString("D2");
    }

    public void OnClickContinue()
    {
        SceneRouter.Load(SceneRouter.StoryScene, GameFlow.LastStoryStage);
    }
    
    public void OnClickNewGame()
    {
        if (HasProgress && confirmRoot != null)
        {
            OpenConfirm();
            return;
        }
        StartNewGame();
    }

    public void OnConfirmYes() { CloseConfirm(); StartNewGame(); }
    public void OnConfirmNo()  { CloseConfirm(); }
    
    private void OpenConfirm()
    {
        if (confirmRoot != null) confirmRoot.SetActive(true);
        confirmPopup?.Open();
    }

    private void CloseConfirm()
    {
        confirmPopup?.Close();
        if (confirmRoot != null) confirmRoot.SetActive(false);
    }
    
    private void StartNewGame()
    {
        SaveManager.StartNewGame(startStage);
        SceneRouter.Load(SceneRouter.StoryScene, startStage);
    }

    public void OnClickQuit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
