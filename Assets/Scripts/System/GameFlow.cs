using System.Collections.Generic;
using System.Linq;

public static class GameFlow
{
    
    static Dictionary<string, int> termitesFound = new Dictionary<string, int>();
    private static Dictionary<string, int> wrongReports = new Dictionary<string, int>();
    static Dictionary<string, int> termiteTotals = new Dictionary<string, int>();
    private static int chapterNumber = 0;
    private static string location = "";

    public static int TotalTermitesFound => termitesFound.Values.Sum();
    public static int TotalWrongReports => wrongReports.Values.Sum();
    
    public static int WrongReportsIn(string stageId)
        => wrongReports.TryGetValue(stageId, out var n) ? n : 0;
    
    static string currentStage = "Prologue";
    static int day = 1;

    public static string CurrentStage
    {
        get => currentStage;
        set => currentStage = value;
    }
    
    public static string LastStoryStage { get; set; } = "Prologue";

    static string chapterStoryId = "Prologue";
    // 해당 스테이지를 끝까지 플레이해 기록이 남았는지 (0마리여도 true)
    public static bool HasStageRecord(string stageId)
        => termitesFound.ContainsKey(stageId) || termiteTotals.ContainsKey(stageId);

    public static int TermitesFoundIn(string stageId)
            => termitesFound.TryGetValue(stageId, out var n) ? n : 0;

    public static void RecordTermites(string stageId, int found)
    {
        termitesFound[stageId] = found;
        SaveManager.MarkDirty();
    }
    
    public static void SetTermites(Dictionary<string, int> src)
        => termitesFound = src != null ? new Dictionary<string, int>(src) : new Dictionary<string, int>();
    
    public static void RecordTotal(string stageId, int total)
    {
        termiteTotals[stageId] = total;
        SaveManager.MarkDirty();
    }
    
    public static void SetTotals(Dictionary<string, int> src)
        => termiteTotals = src != null ? new Dictionary<string, int>(src) : new Dictionary<string, int>();

    public static Dictionary<string, int> CopyTotals()
        => new Dictionary<string, int>(termiteTotals);

    public static bool IsAllFound(string stageId)
        => termiteTotals.TryGetValue(stageId, out var total)
           && total > 0
           && TermitesFoundIn(stageId) >= total;
    
    public static float ReportAccuracy
    {
        get
        {
            int tries = TotalTermitesFound + TotalWrongReports;
            return tries == 0 ? 0f : (float)TotalTermitesFound / tries;
        }
    }

    public static void RecordWrong(string stageId, int wrong)
    {
        wrongReports[stageId] = wrong;
        SaveManager.MarkDirty();
    }

    public static void SetWrong(Dictionary<string, int> src)
        => wrongReports = src != null ? new Dictionary<string, int>(src) : new Dictionary<string, int>();

    public static Dictionary<string, int> CopyWrong()
        => new Dictionary<string, int>(wrongReports);

    public static Dictionary<string, int> CopyTermites()
        => new Dictionary<string, int>(termitesFound);
    
    public static string ChapterStoryId
    {
        get => chapterStoryId;
        set { if (chapterStoryId == value) return; chapterStoryId = value; SaveManager.MarkDirty(); }
    }

    public static int ChapterNumber
    {
        get => chapterNumber;
        set
        {
            if (chapterNumber == value) return;
            chapterNumber = value;
            SaveManager.MarkDirty();
        }
    }

    public static string Location
    {
        get => location;
        set
        {
            if (location == value) return;
            location = value;
            SaveManager.MarkDirty();
        }
    }

    public static int Day
    {
        get => day;
        set { if (day == value) return; day = value; SaveManager.MarkDirty(); }
    }
}
