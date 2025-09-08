using UnityEngine;

public class SimpleHose : MonoBehaviour
{
    [Header("Anchors")]
    public Transform startPoint;   // HoseRoot（瓶身端）
    public Transform endPoint;     // NozzleHoseAnchor（喷头端）

    [Header("Look")]
    public float radius = 0.03f;   // 软管半径(米，世界单位)
    public float smooth = 0.0f;    // 0=不平滑，0.05~0.1 可稍微平滑

    Vector3 posTarget; Quaternion rotTarget; Vector3 scaleTarget;

    void LateUpdate()
    {
        if (!startPoint || !endPoint) return;

        Vector3 a = startPoint.position;
        Vector3 b = endPoint.position;
        Vector3 dir = b - a;
        float len = dir.magnitude;
        if (len < 1e-5f) return;

        // 位置/朝向（世界）
        posTarget = (a + b) * 0.5f;
        rotTarget = Quaternion.FromToRotation(Vector3.up, dir.normalized);

        // —— 关键：按父级缩放做补偿 ——
        Vector3 parentScale = Vector3.one;
        if (transform.parent) parentScale = transform.parent.lossyScale;

        float worldRad = radius;
        scaleTarget = new Vector3(
            (worldRad * 2f) / Mathf.Max(parentScale.x, 1e-6f), // 直径 → local
            (len * 0.5f) / Mathf.Max(parentScale.y, 1e-6f),    // 高度的一半 → local
            (worldRad * 2f) / Mathf.Max(parentScale.z, 1e-6f)
        );

        if (smooth > 0f)
        {
            transform.position = Vector3.Lerp(transform.position, posTarget, Time.deltaTime / smooth);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotTarget, Time.deltaTime / smooth);
            transform.localScale = Vector3.Lerp(transform.localScale, scaleTarget, Time.deltaTime / smooth);
        }
        else
        {
            transform.position = posTarget;
            transform.rotation = rotTarget;
            transform.localScale = scaleTarget;
        }
    }
}
