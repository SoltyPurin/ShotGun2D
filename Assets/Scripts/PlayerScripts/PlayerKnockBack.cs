using UnityEngine;

public class PlayerKnockBack : MonoBehaviour
{
    //[Header("リジッドボディを設定")]
    //[SerializeField] private Rigidbody2D _rigidbody = default;
    [Header("プレイヤーのオブジェクト")]
    [SerializeField] private GameObject _playerObject = default;

    [Header("スクリプトを設定")]
    [SerializeField] private PlayerMove _playerMove = default;

    private bool _isKnockBacking = false;

    private Vector3 _minusDiretion = default;

    private float _powValue = default;

    private float _force = default;

    public void SetDirection(Vector3 direction,float chargeTime)
    {
        //現在見てる方向と逆の方向を出す
        _minusDiretion = (direction * -1).normalized;
        //チャージ時間の3乗を求める
        _powValue = Mathf.Pow(chargeTime, 4);
        //最低1からpowValueまでの間で線形補正を行い、チャージ値ごとの吹き飛ばしをなめらかに
        _force = Mathf.Lerp(1, _powValue, 0.5f);

        _isKnockBacking = true;
        //見てる方向と反対方向に力を加える
        //_rigidbody.AddForce(knockbackDirection * force,ForceMode2D.Impulse);
        //吹っ飛びが遅いためフワフワに見える
    }

    private void FixedUpdate()
    {
        if (!_isKnockBacking)
        {
            return;
        }
        KnockBacking();
    }

    private void KnockBacking()
    {
        //見てる方向と反対方向に力を加える

        transform.position += _minusDiretion * _force * Time.fixedDeltaTime;
        if(_force >= 0)
        {
            _force -= 0.1f;

        }
    }

}
