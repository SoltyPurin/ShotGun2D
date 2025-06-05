using UnityEngine;

public class ShootRange : MonoBehaviour
{
    [SerializeField] private PlayerAiming _playerAiming = default;

    [SerializeField] private int _segments = 60;
    [SerializeField] private float _angle = 90;

    //LookRotationで棒から扇状に
    public void ShotgunHitCheck(float chargeTime)
    {
        float radius = Mathf.Lerp(10f, 3f, chargeTime);
        float maxAngle = Mathf.Lerp(10f, 90f, chargeTime);

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radius);

        foreach (Collider2D hit in hits)
        {
            Vector2 directionToTarget = (hit.transform.position - transform.position).normalized;
            Vector2 forward = _playerAiming.Direction;
            float angle = Vector2.Angle(forward, directionToTarget);
            if (angle <= maxAngle / 2)
            {
                Debug.Log(hit);
                // ヒット処理（例：ダメージを与えるなど）
            }
        }
    }
}
