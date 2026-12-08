using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Graphic))]
public class UIVerticalGradient : BaseMeshEffect
{
    public Color top = Color.white;
    public Color bottom = Color.black;
    [Range(1, 64)] public int segments = 32;   // 가로 분할 수
    public bool smooth = true;                 // smoothstep 사용 (띠 경계에서 기울기 0)

    public override void ModifyMesh(VertexHelper vh)
    {
        if (!IsActive()) return;
        Rect r = graphic.rectTransform.rect;
        vh.Clear();                            // 스프라이트 없는 Image 전용
        var v = UIVertex.simpleVert;
        for (int i = 0; i <= segments; i++)
        {
            float k = i / (float)segments;     // 0 = 아래, 1 = 위
            float e = smooth ? k * k * (3f - 2f * k) : k;
            v.color = Color.Lerp(bottom, top, e);
            float y = Mathf.Lerp(r.yMin, r.yMax, k);
            v.position = new Vector3(r.xMin, y); vh.AddVert(v);
            v.position = new Vector3(r.xMax, y); vh.AddVert(v);
            if (i > 0)
            {
                int b = i * 2;
                vh.AddTriangle(b - 2, b, b + 1);
                vh.AddTriangle(b - 2, b + 1, b - 1);
            }
        }
    }
}
