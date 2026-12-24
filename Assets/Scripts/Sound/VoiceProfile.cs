using UnityEngine;

// 캐릭터 한 명(또는 여러 명)의 대사 보이스 설정.
// 화자 키(char_emil 등)가 먼저 맞으면 그 프로필을 쓰고, 없으면 초상화 이름으로 찾는다.
// 그래서 "??" 화자도 초상화(mr-soldier-portrait 등)로 알맞은 목소리가 나온다.
[CreateAssetMenu(fileName = "VP_", menuName = "Audio/Voice Profile")]
public class VoiceProfile : ScriptableObject
{
    [Tooltip("UI 테이블의 화자 키 (예: char_emil). 여러 개 가능")]
    public string[] speakerKeys;

    [Tooltip("화자 키가 없을 때(??) 초상화 이름으로 찾기 (예: Ole-portrait)")]
    public string[] portraits;

    [Tooltip("한 음절씩 잘라 둔 클립들. 랜덤으로 하나씩 재생")]
    public AudioClip[] syllables;

    [Range(0f, 1f)] public float volume = 0.3f;
    [Tooltip("1보다 작으면 낮고 느리게, 크면 높고 빠르게")]
    public float basePitch = 1f;
    public float pitchJitter = 0.03f;

    [Tooltip("말하는 글자(공백·문장부호 제외) 몇 개마다 한 음절을 낼지")]
    [Min(1)] public int everyNChars = 2;
}
