using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HiddenContainer : MonoBehaviour
{
    [SerializeField] private string containerId;
    [SerializeField] private SpriteRenderer body;
    [SerializeField] private Sprite closedSprite;
    [SerializeField] private Sprite openSprite;
    [SerializeField] private Transform antAnchor;
    [SerializeField] private Collider clickCollider;
    [SerializeField] private bool startOpen;
    
    [Header("Pop")]
    [SerializeField] private float popHeight = 0.5f;
    [SerializeField] private float popDuration = 0.25f;
    private Coroutine popRoutine;

    [Header("Layered")]
    [SerializeField] private SpriteRenderer backLayer;
    [SerializeField] private SpriteRenderer frontLayer;
    private bool Layered => backLayer != null && frontLayer != null;
    
    public string Id => containerId;
    public Transform AntAnchor => antAnchor != null ? antAnchor : transform;
    public bool IsOpen { get; private set; }

    private Termite hidden;

    public void ResetState()
    {
        IsOpen = startOpen;
        hidden = null;
        ApplyVisual(startOpen);
        StopPop();
        if (clickCollider) clickCollider.enabled = true;
    }

    public void SetHidden(Termite t)
    {
        hidden = t;
        t.gameObject.SetActive(false);
    }

    /// 숨겨둔 흰개미가 상자 밖으로 도망갈 때 참조 해제
    public void Release(Termite t)
    {
        if (hidden == t) hidden = null;
    }

    public void Open()
    {
        if (IsOpen) return;
        if (StageFlow.instance != null && StageFlow.instance.IsEnded) return;

        IsOpen = true;
        ApplyVisual(true);

        if (hidden != null)
        {
            hidden.gameObject.SetActive(true);
            if (popRoutine != null) StopCoroutine(popRoutine);
            popRoutine = StartCoroutine(Pop(hidden.transform));
        }
    }

    public void Close()
    {
        if(!IsOpen) return;
        if (StageFlow.instance != null && StageFlow.instance.IsEnded) return;
        if (hidden != null && hidden.IsDying) return;

        IsOpen = false;
        ApplyVisual(false);
        
        StopPop();
        if(hidden != null) hidden.gameObject.SetActive(false);
    }

    public void Toggle()
    {
        if (IsOpen) Close();
        else Open();
    }

    private void ApplyVisual(bool open)
    {
        if (Layered)
        {
            if (body)
            {
                body.sprite = closedSprite;
                body.enabled = !open;
            }
            backLayer.enabled = open;
            frontLayer.enabled = open;
        }
        else if (body)
        {
            body.sprite = open ? openSprite : closedSprite;
        }
    }
    
    private IEnumerator Pop(Transform ant)
    {
        ant.localPosition = Vector3.zero;
        float t = 0f;
        while (t < popDuration)
        {
            t += Time.deltaTime;
            float k = Mathf.Sin(Mathf.Clamp01(t / popDuration) * Mathf.PI);
            ant.localPosition = Vector3.up * popHeight * k;
            yield return null;
        }
        ant.localPosition = Vector3.zero;
        popRoutine = null;
    }
    
    private void StopPop()
    {
        if (popRoutine != null) { StopCoroutine(popRoutine); popRoutine = null; }
        if (hidden != null) hidden.transform.localPosition = Vector3.zero;
    }
}
