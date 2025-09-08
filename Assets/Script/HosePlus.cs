using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class HoseRope : MonoBehaviour
{
    [Header("Anchors")]
    public Transform startPoint;     // HoseRoot
    public Transform endPoint;       // NozzleHoseAnchor

    [Header("Curve")]
    [Range(2, 64)] public int segments = 16;   // 采样点
    [Range(0f, 0.4f)] public float slack = 0.12f; // 按长度的比例下垂
    public AnimationCurve sagShape = AnimationCurve.EaseInOut(0, 0, 1, 0); // 中间最大、两端为0
    public float radius = 0.03f;     // 软管半径(米)

    LineRenderer lr;
    Vector3[] pts;
    public Vector3[] Points => pts;  // 供 TubeRenderer 读取

    void Awake()
    {
        lr = GetComponent<LineRenderer>();
        lr.positionCount = segments;
        lr.useWorldSpace = true;
        lr.widthMultiplier = radius * 2f;
    }

    void LateUpdate()
    {
        if (!startPoint || !endPoint) return;
        if (pts == null || pts.Length != segments)
        {
            pts = new Vector3[segments];
            lr.positionCount = segments;
        }

        Vector3 a = startPoint.position;
        Vector3 b = endPoint.position;
        Vector3 ab = b - a;
        float len = ab.magnitude;
        if (len < 1e-5f) return;

        Vector3 dir = ab / len;

        // 取“与段方向正交”的重力分量作为下垂方向
        Vector3 g = Physics.gravity.sqrMagnitude > 0.01f ? Physics.gravity.normalized : Vector3.down;
        Vector3 sagDir = (g - Vector3.Dot(g, dir) * dir);   // 去掉平行分量
        if (sagDir.sqrMagnitude < 1e-4f)
        {
            // 与重力几乎平行时，造一个稳定的正交方向
            sagDir = Vector3.Cross(dir, Vector3.right);
            if (sagDir.sqrMagnitude < 1e-4f) sagDir = Vector3.Cross(dir, Vector3.forward);
        }
        sagDir.Normalize();

        for (int i = 0; i < segments; i++)
        {
            float t = (segments == 1) ? 0f : i / (segments - 1f);
            Vector3 p = Vector3.Lerp(a, b, t);

            // 中间最大、两端为0的下垂曲线（用正弦或自定义曲线）
            float mid = Mathf.Sin(Mathf.PI * t);                 // 0→1→0
            float shape = sagShape.Evaluate(t);                  // 可微调两端和中部权重
            float sag = len * slack * mid * shape;               // 按长度比例下垂
            p += sagDir * sag;

            pts[i] = p;
        }

        lr.widthMultiplier = radius * 2f;
        lr.SetPositions(pts);
    }
}
