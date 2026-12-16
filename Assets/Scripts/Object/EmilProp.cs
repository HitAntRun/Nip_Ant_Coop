using UnityEngine;

public class EmilProp : MonoBehaviour
{
    private const string ClickLayer = "Ant";

    [SerializeField] private EmilAlertType type = EmilAlertType.PropCarcass;
    public EmilAlertType Type => type;

    private void Awake()
    {
        var sr = GetComponentInChildren<SpriteRenderer>();
        if (sr == null || sr.sprite == null)
        {
            Debug.LogWarning($"[EmilProp] 스프라이트를 찾을 수 없음: {name}", this);
            return;
        }

        var area = new GameObject("ClickArea") { layer = LayerMask.NameToLayer(ClickLayer) };
        area.transform.SetParent(sr.transform, false);

        var b = sr.sprite.bounds;
        var col = area.AddComponent<BoxCollider>();
        col.isTrigger = true;
        col.center = b.center;
        col.size = new Vector3(b.size.x, b.size.y, 0.2f);
    }
}
