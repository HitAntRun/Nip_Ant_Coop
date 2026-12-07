using UnityEngine;

public static class AchievementRules
{
    static bool InGame => GameFlow.CurrentStage != "Tutorial";

    // MagnifierController.gunStageId와 같은 값 (총 모드 스테이지)
    const string GunStageId = "Stage5_2";

    // "Stage3_1" → 3
    static int StageChapter
    {
        get
        {
            string s = GameFlow.CurrentStage;
            return s.StartsWith("Stage") && s.Length > 5 && char.IsDigit(s[5]) ? s[5] - '0' : 0;
        }
    }

    static void Unlock(string id) => AchievementStore.Unlock(id);

    // ── 신고 ──
    public static void OnTermiteFound(AntCounter c, TitleTable titles)
    {
        if (!InGame) return;
        Unlock("first_report");
        if (GameFlow.CurrentStage == GunStageId && c.Found >= 10) Unlock("slayer");   // 총 모드에서만
        CheckTitles(c, titles);
    }

    public static void OnWrongReport(AntCounter c, TitleTable titles)
    {
        if (!InGame) return;
        Unlock("first_mistake");
        CheckTitles(c, titles);
    }

    // ── 칭호: 저장된 누적값 + 지금 스테이지 진행분으로 실시간 계산 ──
    static void CheckTitles(AntCounter c, TitleTable t)
    {
        if (t == null || t.tiers == null || t.tiers.Length == 0) return;
        string s = GameFlow.CurrentStage;
        int found = GameFlow.TotalTermitesFound - GameFlow.TermitesFoundIn(s) + c.Found;
        int wrong = GameFlow.TotalWrongReports  - GameFlow.WrongReportsIn(s) + c.Wrong;
        float acc = found + wrong == 0 ? 0f : (float)found / (found + wrong);

        TitleTier cur = t.CurrentTitle(found, acc);
        if (cur != t.tiers[0])                 Unlock("first_title");      // 뉴비를 벗어남
        if (cur == t.hiddenTier)               Unlock("title_suspicious");
        if (cur == t.tiers[t.tiers.Length - 1]) Unlock("title_king");
    }

    // ── 스테이지 종료 ──
    public static void OnStageFinished(AntCounter c, GameTimer timer)
    {
        if (!InGame || c == null || timer == null) return;
        float remain = timer.Remaining;
        bool allFound = c.Total > 0 && c.Found >= c.Total;   // Stage5(무한 모드)는 Total=0이라 자동 제외

        if (allFound && c.Wrong == 0)                                      Unlock("stage_perfect");
        if (allFound && StageChapter >= 3 && remain >= timer.TotalTime * 0.5f) Unlock("cheetah");
        if (allFound && remain <= 15f)                                     Unlock("close_call");
        if (c.Found == 0 && remain <= 0f)                                  Unlock("nobody_there");
    }

    // ── 기타 ──
    public static void OnObjectInteract()       { if (InGame) Unlock("curious"); }
    public static void OnEvasiveCaught(float sinceReappear)
    {
        if (InGame && sinceReappear <= 10f) Unlock("quick_eye");
    }
    public static void OnStoryLoaded(int chapterNumber)
    {
        if (chapterNumber >= 2) Unlock("chapter1_clear");
    }
    public static void OnCreditsStarted(string endingId)   // "End_A" / "End_B"
    {
        AchievementStore.MarkEndingSeen(endingId);
        Unlock("ending_any");
        if (AchievementStore.HasSeenEnding("End_A") && AchievementStore.HasSeenEnding("End_B"))
            Unlock("ending_all");

        LoreRules.OnEndingSeen(endingId);
    }
}