using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 빌보드(LateUpdate에서 회전을 덮어씀) 이후에 흔들림 회전을 적용하기 위해 늦게 실행
[DefaultExecutionOrder(100)]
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

    [Header("Hint Shake")]
    [SerializeField] private Transform shakeTarget;          // 비우면 body 기준
    [SerializeField] private float shakeAngle = 6f;          // 면의 법선(로컬 Z) 기준 회전 각도(도)
    [SerializeField] private float shakeDuration = 0.35f;
    [SerializeField] private Vector2 shakeInterval = new Vector2(1.2f, 2.2f);

    private bool interacted;
    private Coroutine hintRoutine;
    private Quaternion shakeBaseRot;
    private float hintAngle;
    private bool hintBillboard;

    private Transform ShakeTarget =>
        shakeTarget != null ? shakeTarget : (body != null ? body.transform : transform);
    
    public string Id => containerId;
    public Transform AntAnchor => antAnchor != null ? antAnchor : transform;
    public bool IsOpen { get; private set; }

    private Termite hidden;

    public void ResetState()
    {
        IsOpen = startOpen;
        hidden = null;
        interacted = false;
        StopHint();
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

        interacted = true;
        StopHint();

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
    
    // 남은 시간이 경고 구간(화면이 붉어지는 시점)에 들어오면,
    // 한 번도 열지 않은 상자 중 개미가 들어있는 상자를 흔들어 힌트를 준다.
    private void Update()
    {
        bool want = ShouldHint();
        if (want && hintRoutine == null) hintRoutine = StartCoroutine(HintShake());
        else if (!want && hintRoutine != null) StopHint();
    }

    private bool ShouldHint()
    {
        if (interacted || IsOpen) return false;
        if (hidden == null) return false;   // 도망가서 Release되면 자동으로 멈춤
        if (StageFlow.instance != null && StageFlow.instance.IsEnded) return false;

        var timer = GameTimer.instance;
        if (timer == null || timer.IsUnlimited) return false;  // 튜토리얼 제외
        return timer.Remaining <= timer.WarningThreshold;
    }

    private IEnumerator HintShake()
    {
        var tr = ShakeTarget;
        shakeBaseRot = tr.localRotation;
        hintAngle = 0f;
        hintBillboard = tr.GetComponent<Billboard>() != null || tr.GetComponent<YBillboard>() != null;

        // 여러 상자가 동시에 흔들리지 않도록 시작 시점을 랜덤하게
        yield return new WaitForSeconds(Random.Range(0f, shakeInterval.x));

        while (true)
        {
            for (float t = 0f; t < shakeDuration; t += Time.deltaTime)
            {
                float damp = 1f - t / shakeDuration;
                hintAngle = Mathf.Sin(t * 60f) * shakeAngle * damp;   // 실제 적용은 LateUpdate
                yield return null;
            }
            hintAngle = 0f;
            yield return new WaitForSeconds(Random.Range(shakeInterval.x, shakeInterval.y));
        }
    }

    // 스프라이트 면에 수직인 로컬 Z축으로 회전 → 면 밖으로 나가지 않음
    private void LateUpdate()
    {
        if (hintRoutine == null) return;
        var tr = ShakeTarget;
        var roll = Quaternion.AngleAxis(hintAngle, Vector3.forward);

        if (hintBillboard)
            tr.rotation = tr.rotation * roll;          // 빌보드가 이번 프레임에 정한 회전 위에 덧붙임
        else
            tr.localRotation = shakeBaseRot * roll;
    }

    private void StopHint()
    {
        if (hintRoutine == null) return;
        StopCoroutine(hintRoutine);
        hintRoutine = null;
        hintAngle = 0f;
        if (!hintBillboard) ShakeTarget.localRotation = shakeBaseRot;   // 빌보드는 다음 프레임에 알아서 복구됨
    }

    private void StopPop()
    {
        if (popRoutine != null) { StopCoroutine(popRoutine); popRoutine = null; }
        if (hidden != null) hidden.transform.localPosition = Vector3.zero;
    }
}
