using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UIElements;

public class BulletShape : MonoBehaviour
{
    [SerializeField, Header("Å‘åË’ö‚ğæ‚é‚½‚ß‚ÌƒXƒNƒŠƒvƒg")]
    private ShootRange _shootRange = default;
    [SerializeField, Header("e’e‚ÌƒŒƒ“ƒ_ƒ‰[‚Ì”z—ñ“o˜^")]
    private LineRenderer[] _rendererArray = new LineRenderer[5];//ü‚Ì”‚¾‚¯“o˜^
    [SerializeField, Header("e’e‚ÌFƒ}ƒeƒŠƒAƒ‹")]
    private Material _growMaterial = default;
    public void BulletShapeMethod(Vector3 direction, float chargeTime)
    {

        float t = Mathf.Clamp01(chargeTime / 2f);
        float radius = Mathf.Lerp(8, 2.5f, t);
        float maxAngle = Mathf.Lerp(15f, 85f, t);
        float angleStep = maxAngle/ (_rendererArray.Length - 1);
        float halfAngle = maxAngle / 2f;

        for (int i = 0; i < _rendererArray.Length; i++)
        {
            float angle = -halfAngle + angleStep * i;
            LineRenderer lr = _rendererArray[i];
            Quaternion rotation = Quaternion.FromToRotation(Vector3.right, direction);
            Vector3 localDirection = Quaternion.Euler(0, 0, angle) * Vector3.right;
            Vector3 end = localDirection * radius;

            Vector3 start = Vector3.zero;

            lr.material = _growMaterial;
            lr.startColor = new Color(1f, 1f, 1f, 1f);
            lr.endColor = new Color(1f, 1f, 1f, 0f);
            lr.positionCount = 2;
            lr.SetPosition(0, start);
            lr.SetPosition(1, end);
            lr.enabled = true;
        }

        StartCoroutine(HideLinesAfterSeconds(0.2f));
    }

    private IEnumerator HideLinesAfterSeconds(float sec)
    {
        yield return new WaitForSeconds(sec);
        foreach (var lr in _rendererArray)
        {
            lr.enabled = false;
        }
    }
}
