using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EvasiveTermite : MonoBehaviour
{
    [SerializeField] private float flinchTime    = 0.15f;
    [SerializeField] private float vanishTime    = 0.2f;
    [SerializeField] private float reappearDelay = 0.3f;
    [SerializeField] private string escapeSfx    = "termite_escape";

    private List<Vector3> hops;
    private int index;
    private Transform mapRoot;
    private Vector3 baseScale;
    private HiddenContainer box;
    private Sprite silhouette;

    public bool IsEscaping { get; private set; }
    public float ReappearTime { get; private set; } = -1f;   // 마지막으로 다시 나타난 시각 (재빠른 눈 업적용)
    public bool HasEscapeLeft => hops != null && index < hops.Count;

    public void Init(List<Vector3> positions, Transform root, float scale, HiddenContainer container, Sprite dashSilhouette)
    {
        hops = positions;
        mapRoot = root;
        baseScale = Vector3.one * scale;
        box = container;
        silhouette = dashSilhouette;
    }

    public bool TryEscape()
    {
        if (IsEscaping) return true;
        if (!HasEscapeLeft) return false;
        StartCoroutine(EscapeRoutine());
        return true;
    }

    private IEnumerator EscapeRoutine()
    {
        IsEscaping = true;
        SetColliders(false);

        if (box != null) { box.Release(GetComponent<Termite>()); box = null; }

        var cam = Camera.main;
        Vector3 fromScreen = cam != null ? cam.WorldToScreenPoint(Center()) : Vector3.zero;
        SoundManager.instance?.PlaySfx(escapeSfx);

        Vector3 s0 = transform.localScale;
        yield return Lerp(flinchTime, t =>
        {
            float k = 0.25f * Mathf.Sin(t * Mathf.PI);
            transform.localScale = Vector3.Scale(s0, new Vector3(1f + k, 1f - k, 1f));
        });

        yield return Lerp(vanishTime, t => transform.localScale = Vector3.Lerp(s0, Vector3.zero, t));
        SetVisible(false);

        if (transform.parent != mapRoot) transform.SetParent(mapRoot, false);
        transform.localPosition = hops[index++];
        transform.localScale = baseScale;
        Vector3 toScreen = cam != null ? cam.WorldToScreenPoint(Center()) : Vector3.zero;

        yield return TermiteDashFx.Get(silhouette).Play(toScreen.x >= fromScreen.x);
        EmilAlert.instance?.Say(EmilAlertType.TermiteEscaped);

        yield return new WaitForSeconds(reappearDelay);
        SetVisible(true);
        SetColliders(true);
        ReappearTime = Time.time;
        IsEscaping = false;
    }

    private Vector3 Center()
    {
        var col = GetComponentInChildren<Collider>(true);
        return col != null ? col.bounds.center : transform.position;
    }

    private void SetColliders(bool on)
    {
        foreach (var c in GetComponentsInChildren<Collider>(true)) c.enabled = on;
    }

    private void SetVisible(bool on)
    {
        foreach (var r in GetComponentsInChildren<Renderer>(true)) r.enabled = on;
    }

    private static IEnumerator Lerp(float dur, System.Action<float> step)
    {
        for (float t = 0f; t < dur; t += Time.deltaTime) { step(t / dur); yield return null; }
        step(1f);
    }
}
