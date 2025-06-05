using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShootShape : MonoBehaviour
{
    [SerializeField] private LineRenderer _lenderer = default;

    public void FanShape(Vector3 direction,float chargeTime)
    {
        float maxAngle = Mathf.Lerp(10f, 90f, chargeTime);
        float radius = Mathf.Lerp(10f, 3f, chargeTime); // ※これはチャージが増えると射程短くなる書き方。逆にするなら10f, 3fの順番を逆に
        int segments = 10; // 線の数（LineRendererの頂点数）
        float angleStep = maxAngle / (segments - 1);
        float startAngle = -maxAngle / 2f;
        Vector3 forward = direction.normalized;
        _lenderer.positionCount = segments;
        _lenderer.SetPosition(0, transform.position);
        for (int i = 0; i < segments; i++)
        {
            float angle = startAngle + angleStep * i;
            Quaternion rot = Quaternion.AngleAxis(angle, Vector3.forward);
            Vector3 point = transform.position + (rot * forward * radius);
            _lenderer.SetPosition(i, point);
        }
    }
}
