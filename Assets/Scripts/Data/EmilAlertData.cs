using System.Collections.Generic;
using UnityEngine;

public enum EmilAlertType { TermiteEscaped, TimeLow, LastOne, WrongStreak, LongSearch }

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
    }

    public List<Entry> entries = new List<Entry>();
    public Entry Find(EmilAlertType t) => entries.Find(e => e.type == t);
}