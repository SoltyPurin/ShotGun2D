using UnityEngine;

public class PlayerKnockBack : MonoBehaviour
{
    [Header("リジッドボディを取得")]
    [SerializeField] private Rigidbody2D _rigidbody = default;

    public void KnockBack(Vector3 direction)
    {
        //現在見てる方向と逆の方向を出す
        Vector3 knockbackDirection = direction * -1;
        //見てる方向と反対方向に力を加える
        _rigidbody.AddForce(knockbackDirection,ForceMode2D.Impulse);
    }
}
