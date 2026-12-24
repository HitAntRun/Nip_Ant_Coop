using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance { get; private set; }

    public const string BgmVolumeKey = "Audio.BGM";
    public const string SfxVolumeKey = "Audio.SFX";
    public const string MuteKey = "Audio.Mute";
    private const string BgmParam = "BGMVolume";
    private const string SfxParam = "SFXVolume";

    [Header("Mixer")]
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private AudioMixerGroup bgmGroup;
    [SerializeField] private AudioMixerGroup sfxGroup;

    [Header("BGM")]
    [SerializeField] private BgmDatabase bgmDatabase;
    [SerializeField] private float fadeDuration = 1.0f;
    [SerializeField] private string[] keepBgmScenes = { SceneRouter.LoadingScene };
    private int lastClaimFrame = -1;
    public const string BgmNone = "none";
    
    [Header("SFX")]
    [SerializeField] private SfxLibrary sfxLibrary;
    [SerializeField] private int sfxSourceCount = 8;

    [Header("Typing SFX")] 
    [SerializeField] private AudioClip typingClip;
    [SerializeField, Range(0f, 1f)] private float typingVolume = 0.3f;
    [SerializeField] private float typingPitchJitter = 0.08f;
    [SerializeField] private float typingMinInterval = 0.035f;

    [Header("Character Voice")]
    [Tooltip("캐릭터별 대사 보이스. 맞는 프로필이 없으면 위의 Typing Clip이 재생됨")]
    [SerializeField] private VoiceProfile[] voiceProfiles;
    private Dictionary<string, VoiceProfile> voiceBySpeaker;
    private Dictionary<string, VoiceProfile> voiceByPortrait;
    private readonly Dictionary<VoiceProfile, ShuffleBag<AudioClip>> voiceBags = new Dictionary<VoiceProfile, ShuffleBag<AudioClip>>();

    private AudioSource bgmSource;
    private AudioSource[] sfxSources;
    private AudioSource typingSource;
    private AudioSource uiSource;
    private float lastTypingTime = -999f;

    private BgmPlaylist currentPlaylist;
    private ShuffleBag<AudioClip> bag;
    private Coroutine bgmRoutine;
    private Coroutine stopRoutine;
    private Coroutine speedRoutine;
    private bool bgmPaused;
    
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void BootStrap() => EnsureExists();

    public static void EnsureExists()
    {
        if (instance != null) return;
        var prefab = Resources.Load<GameObject>("SoundManager");
        Instantiate(prefab);
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        bgmSource = gameObject.AddComponent<AudioSource>();
        bgmSource.playOnAwake = false;
        bgmSource.loop = false;
        bgmSource.spatialBlend = 0f;
        bgmSource.outputAudioMixerGroup = bgmGroup;

        sfxSources = new AudioSource[Mathf.Max(1, sfxSourceCount)];
        typingSource = gameObject.AddComponent<AudioSource>();
        typingSource.playOnAwake = false;
        typingSource.spatialBlend = 0f;
        typingSource.outputAudioMixerGroup = sfxGroup;
        
        uiSource = gameObject.AddComponent<AudioSource>();
        uiSource.playOnAwake = false;
        uiSource.spatialBlend = 0f;
        uiSource.outputAudioMixerGroup = sfxGroup; 
        
        for (int i = 0; i < sfxSources.Length; i++)
        {
            var s = gameObject.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.spatialBlend = 0f;
            s.outputAudioMixerGroup = sfxGroup;
            sfxSources[i] = s;
        }
        
        SetMuted(IsMuted);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        SetBgmVolume(GetBgmVolume());
        SetSfxVolume(GetSfxVolume());
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            instance = null;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (System.Array.IndexOf(keepBgmScenes, scene.name) >= 0) return;
        StartCoroutine(StopBgmIfUnclaimed());
    }

    private IEnumerator StopBgmIfUnclaimed()
    {
        int frameAtLoad = Time.frameCount;
        yield return null;

        if (lastClaimFrame >= frameAtLoad) yield break;
        if (bgmRoutine == null && !bgmSource.isPlaying) yield break;
        
        StopBgm();
    }

    public void PlayBgm(BgmPlaylist playlist, bool restartIfSame = false)
    {
        if (speedRoutine != null) { StopCoroutine(speedRoutine); speedRoutine = null; }
        bgmSource.pitch = 1f;
        
        lastClaimFrame = Time.frameCount;
        if (stopRoutine != null) { StopCoroutine(stopRoutine); stopRoutine = null; }
        
        if (playlist == null || playlist.Clips == null || playlist.Clips.Length == 0)
        {
            StopBgm();
            return;
        }

        if (!restartIfSame && currentPlaylist == playlist && bgmRoutine != null) return;

        currentPlaylist = playlist;
        bag = new ShuffleBag<AudioClip>(playlist.Clips, playlist.avoidRepeatOnRefill);
        
        if(bgmRoutine != null) StopCoroutine(bgmRoutine);
        bgmRoutine = StartCoroutine(BgmLoop());
    }
    
    public void PlayBgmById(string id, bool restartIfSame = false)
    {
        if (string.IsNullOrEmpty(id)) { KeepBgm(); return; }

        lastClaimFrame = Time.frameCount;

        if (id == BgmNone) { StopBgm(); return; }

        if (bgmDatabase == null)
        {
            Debug.LogWarning("[SoundManager] BgmDatabase가 연결되지 않음");
            return;
        }

        var playlist = bgmDatabase.Get(id);
        if (playlist == null)
        {
            Debug.LogWarning($"[SoundManager] BGM '{id}' 를 DB에서 못 찾음");
            return;
        }

        PlayBgm(playlist, restartIfSame);
    }

    public void StopBgm(bool fade = true)
    {
        if (speedRoutine != null) { StopCoroutine(speedRoutine); speedRoutine = null; }
        bgmSource.pitch = 1f;
        
        if (bgmRoutine != null) { StopCoroutine(bgmRoutine); bgmRoutine = null; }
        currentPlaylist = null;

        if (stopRoutine != null) StopCoroutine(stopRoutine);
        if (fade) stopRoutine = StartCoroutine(FadeOutAndStop());
        else bgmSource.Stop();
    }

    public void KeepBgm() => lastClaimFrame = Time.frameCount;

    public void SkipBgm()
    {
        if (currentPlaylist != null) bgmSource.Stop();
    }

    public void SetBgmPaused(bool paused)
    {
        bgmPaused = paused;
        if(paused) bgmSource.Pause();
        else bgmSource.UnPause();
    }

    private IEnumerator BgmLoop()
    {
        if(bgmSource.isPlaying) yield return FadeTo(0f, fadeDuration);
        bgmSource.Stop();

        if (currentPlaylist.Clips.Length == 1)
        {
            bgmSource.clip = currentPlaylist.Clips[0];
            bgmSource.loop = true;
            bgmSource.volume = 0f;
            bgmSource.Play();
            yield return FadeTo(currentPlaylist.volume, fadeDuration);
            yield break;
        }
        
        bgmSource.loop = false;

        while (true)
        {
            AudioClip clip = bag.Next();
            if (clip == null) yield break;

            bgmSource.clip = clip;
            bgmSource.volume = 0f;
            bgmSource.Play();
            yield return FadeTo(currentPlaylist.volume, fadeDuration);

            while (bgmSource.isPlaying || bgmPaused)
                yield return null;

            float gap = currentPlaylist.gapBetweenTracks;
            if (gap > 0f) yield return new WaitForSecondsRealtime(gap);
        }
    }

    public void PlayTyping()
    {
        if (typingClip == null || typingSource == null) return;
        if (Time.unscaledTime - lastTypingTime < typingMinInterval) return;
        lastTypingTime = Time.unscaledTime;

        typingSource.pitch = 1f + Random.Range(-typingPitchJitter, typingPitchJitter);
        typingSource.PlayOneShot(typingClip, typingVolume);
    }

    public void StopTyping()
    {
        if (typingSource != null) typingSource.Stop();
    }

    // ------------------------------------------------------------- 캐릭터 보이스

    // 화자 키(char_emil 등)로 먼저 찾고, 없으면 초상화 이름으로 찾는다. 둘 다 없으면 null(기존 타자음).
    public VoiceProfile GetVoice(string speakerKey, string portrait)
    {
        if (voiceBySpeaker == null) BuildVoiceMaps();

        if (!string.IsNullOrEmpty(speakerKey) && voiceBySpeaker.TryGetValue(speakerKey.Trim(), out var v)) return v;
        if (!string.IsNullOrEmpty(portrait) && voiceByPortrait.TryGetValue(portrait.Trim(), out v)) return v;
        return null;
    }

    private void BuildVoiceMaps()
    {
        voiceBySpeaker = new Dictionary<string, VoiceProfile>();
        voiceByPortrait = new Dictionary<string, VoiceProfile>();
        if (voiceProfiles == null) return;

        foreach (var p in voiceProfiles)
        {
            if (p == null) continue;
            if (p.speakerKeys != null)
                foreach (var k in p.speakerKeys)
                    if (!string.IsNullOrEmpty(k)) voiceBySpeaker[k.Trim()] = p;
            if (p.portraits != null)
                foreach (var k in p.portraits)
                    if (!string.IsNullOrEmpty(k)) voiceByPortrait[k.Trim()] = p;
        }
    }

    // 프로필의 음절 중 하나를 랜덤으로(같은 음절 연속 없이) 재생. 프로필이 없으면 기존 타자음.
    public void PlayVoice(VoiceProfile v)
    {
        if (v == null || v.syllables == null || v.syllables.Length == 0) { PlayTyping(); return; }
        if (typingSource == null) return;
        if (Time.unscaledTime - lastTypingTime < typingMinInterval) return;
        lastTypingTime = Time.unscaledTime;

        if (!voiceBags.TryGetValue(v, out var bag))
        {
            bag = new ShuffleBag<AudioClip>(v.syllables, true);
            voiceBags[v] = bag;
        }

        var clip = bag.Next();
        if (clip == null) return;

        typingSource.pitch = v.basePitch + Random.Range(-v.pitchJitter, v.pitchJitter);
        typingSource.PlayOneShot(clip, v.volume);
    }
    
    private IEnumerator FadeTo(float target, float dur)
    {
        float start = bgmSource.volume;
        if (dur <= 0f) { bgmSource.volume = target; yield break; }

        float t = 0f;
        while (t < dur)
        {
            t += Time.unscaledDeltaTime;
            bgmSource.volume = Mathf.Lerp(start, target, t / dur);
            yield return null;
        }
        bgmSource.volume = target;
    }
    
    private IEnumerator FadeOutAndStop()
    {
        yield return FadeTo(0f, fadeDuration);
        bgmSource.Stop();
    }
    
    public void SetBgmSpeed(float target, float dur = 0.5f)
    {
        if (speedRoutine != null) StopCoroutine(speedRoutine);
        speedRoutine = StartCoroutine(SpeedTo(target, dur));
    }

    // 매 프레임 호출용: 목표 속도를 1초에 최대 0.5씩 따라감
    public void SetBgmSpeedImmediate(float target)
    {
        if (speedRoutine != null) { StopCoroutine(speedRoutine); speedRoutine = null; }
        bgmSource.pitch = Mathf.MoveTowards(bgmSource.pitch, target, Time.deltaTime * 0.5f);
    }

    IEnumerator SpeedTo(float target, float dur)
    {
        float start = bgmSource.pitch, t = 0f;
        while (t < dur)
        {
            t += Time.unscaledDeltaTime;
            bgmSource.pitch = Mathf.Lerp(start, target, t / dur);
            yield return null;
        }
        bgmSource.pitch = target;
        speedRoutine = null;
    }
    
    public void PlaySfx(string id)
    {
        if (sfxLibrary == null) return;
        var e = sfxLibrary.Find(id);
        if (e == null || e.clips == null || e.clips.Length == 0) return;

        var clip = e.clips[Random.Range(0, e.clips.Length)];
        var src = GetFreeSfxSource();
        src.pitch = Random.Range(e.pitchRange.x, e.pitchRange.y);
        src.PlayOneShot(clip, e.volume);
    }
    
    public void PlayUiSfx(string id)
    {
        if (sfxLibrary == null || uiSource == null) return;
        var e = sfxLibrary.Find(id);
        if (e == null || e.clips == null || e.clips.Length == 0) return;

        uiSource.pitch = Random.Range(e.pitchRange.x, e.pitchRange.y);
        uiSource.PlayOneShot(e.clips[Random.Range(0, e.clips.Length)], e.volume);
    }

    public void StopAllSfx()
    {
        if (sfxSources == null) return;
        for(int i = 0; i < sfxSources.Length; i++)
            if(sfxSources[i] != null) sfxSources[i].Stop();
    }
    private AudioSource GetFreeSfxSource()
    {
        for (int i = 0; i < sfxSources.Length; i++)
            if (!sfxSources[i].isPlaying) return sfxSources[i];
        return sfxSources[0];
    }
    
    public void SetBgmVolume(float v01) => ApplyVolume(BgmParam, BgmVolumeKey, v01);
    public void SetSfxVolume(float v01) => ApplyVolume(SfxParam, SfxVolumeKey, v01);
    public bool IsMuted => PlayerPrefs.GetInt(MuteKey, 0) == 1;
    public float GetBgmVolume() => PlayerPrefs.GetFloat(BgmVolumeKey, 0.8f);
    public float GetSfxVolume() => PlayerPrefs.GetFloat(SfxVolumeKey, 0.8f);

    private void ApplyVolume(string param, string key, float v01)
    {
        v01 = Mathf.Clamp01(v01);
        PlayerPrefs.SetFloat(key, v01);
        if (mixer != null)
            mixer.SetFloat(param, v01 <= 0.0001f ? -80f : Mathf.Log10(v01) * 20f);
    }

    public void SetMuted(bool muted)
    {
        PlayerPrefs.SetInt(MuteKey, muted ? 1 : 0);
        AudioListener.volume = muted ? 0f : 1f;
    }

}
