using System.Collections.Generic;


[System.Serializable]
public class DialogueData
{
    public string storyId;
    public string startNodeId;
    public string background;
    public string nextScene;
    public string nextStage;
    public int chapterNumber;
    public string location;
    public int day;
    public string summary;
    public bool hideChapterHeader;
    public bool hideLogButton;
    public List<DialogueNode> nodes = new List<DialogueNode>();
    public string bgm;
    public bool skipLoading;
    public StageBranch stageBranch;
}

[System.Serializable]
public class DialogueNode
{
    public string id;
    public string locKey;
    public string speaker;
    public string text;
    public string portrait;
    public float portraitBrightness = 1f;
    public string next;
    public string jumpTo;
    public bool endHere;
    public List<Choice> choices = new List<Choice>();
    public List<ActorState> actors = new List<ActorState>();
    public bool shake;
    public bool noVoice;      // true면 이 대사는 보이스·타자음 없이 글자만 나옴
    public string bgm;
    public string sfx;
    public bool keepSfx;
    public string location;
    public int day;
    
    // CutScene
    public string mode;
    public string bg;
    public bool fadeBreak;
    public bool fade;
    public bool flash;
    public bool shutter;
    public bool centerText;
    public float hold = -1f;
    public bool scroll;
    public bool fullscreenBg;
    public bool glitch;
    
    // Item Spotlight
    public string item;
}

[System.Serializable]
public class Choice
{
    public string text;
    public string next;
    public string nextStage;
    public string nextScene;
}

[System.Serializable]
public class ActorState
{
    public string id;
    public string sprite;
    public float brightness = 1f;
    public string slot;
    public bool fadeIn;
    public bool flip;
    public int wiggle;
    public string wiggleTo;
}

[System.Serializable]
public class StageBranch
{
    public string checkStage;
    public string clearedStage;
    public string failedStage;
}