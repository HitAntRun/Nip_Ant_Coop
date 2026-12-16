using System.Collections.Generic;
using UnityEngine;

public enum EmilAlertType
{
    TermiteEscaped, TimeLow, LastOne, WrongStreak, LongSearch, StageStart,
    PropBottle, PropDropping, PropSnack, PropCarcass
}

[CreateAssetMenu(fileName = "EmilAlertData", menuName = "Termite/Emil Alert Data")]
public class EmilAlertData : ScriptableObject
{
    [System.Serializable]
    public class Entry
    {
        public EmilAlertType type;
        public List<string> keys = new List<string>();              // UIDataTable 키
        [TextArea] public List<string> fallbacks = new List<string>(); // 키 없을 때 표시
        public Sprite face;                                        // 에밀 표정
        public float cooldown = 3f;                                // 같은 종류 연속 방지
        public string stageId = "";   // 비우면 모든 스테이지. "Stage1"처럼 앞부분 일치
        public float hold = 0f;       // 0이면 EmilAlert의 기본 holdTime 사용
    }

    public List<Entry> entries = new List<Entry>();
    // 해당 스테이지에 맞는 Entry 중 stageId가 가장 긴 것 (빈 stageId = 공통)
    public Entry Find(EmilAlertType t, string stage)
    {
        Entry best = null;
        int bestLen = -1;
        foreach (var e in entries)
        {
            if (e.type != t) continue;
            string id = e.stageId ?? "";
            if (id.Length > 0 && (string.IsNullOrEmpty(stage) || !stage.StartsWith(id))) continue;
            if (id.Length > bestLen) { best = e; bestLen = id.Length; }
        }
        return best;
    }
}