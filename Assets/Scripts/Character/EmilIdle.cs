using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

[RequireComponent(typeof(Image))]
public class EmilIdle : MonoBehaviour
{
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite blinkSprite;

    [SerializeField] private Vector2 blinkInterval = new Vector2(2f, 5f);
    [SerializeField] private float blinkDuration = 0.12f;
    [Range(0f, 1f)]
    [SerializeField] private float doubleBlinkChance = 0.2f;

    private Image image;
    private Sprite expression;
    private bool blinking;
    private Tween blinkTimer;
    private bool playing;

    private void Awake()
    {
        image = GetComponent<Image>();
        if (!normalSprite) normalSprite = image.sprite;
    }

    public void Play()
    {
        Stop();
        playing = true;
        ScheduleBlink();
    }

    public void Stop()
    {
        playing = false;
        blinkTimer?.Kill();
        blinkTimer = null;
        blinking = false;
        expression = null;
        Refresh();
    }

    public void SetExpression(Sprite sprite)
    {
        expression = sprite;
        blinking = false;
        Refresh();
    }

    public void ClearExpression() => SetExpression(null);

private void ScheduleBlink()
    {
        blinkTimer?.Kill();
        if (!playing) return;
        float wait = Random.Range(blinkInterval.x, blinkInterval.y);
        blinkTimer = DOVirtual.DelayedCall(wait, () => Blink(Random.value < doubleBlinkChance), true);
    }

    private void Blink(bool again)
    {
        if (expression != null || !blinkSprite) { ScheduleBlink(); return; }

        blinking = true;
        Refresh();
        blinkTimer = DOVirtual.DelayedCall(blinkDuration, () =>
        {
            blinking = false;
            Refresh();
            if (again)
                blinkTimer = DOVirtual.DelayedCall(blinkDuration * 1.5f, () => Blink(false), true);
            else
                ScheduleBlink();
        }, true);
    }

    private void Refresh()
    {
        if (!image) return;
        if (expression != null)   image.sprite = expression;
        else if (blinking)        image.sprite = blinkSprite;
        else if (normalSprite)    image.sprite = normalSprite;
    }

    private void OnDisable() => Stop();
}
