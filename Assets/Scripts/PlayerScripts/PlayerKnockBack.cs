using UnityEngine;

public class PlayerKnockBack : MonoBehaviour
{
    //[Header("リジッドボディを設定")]
    //[SerializeField] private Rigidbody2D _rigidbody = default;
    [Header("プレイヤーのオブジェクト")]
    [SerializeField] private GameObject _playerObject = default;

    [Header("スクリプトを設定")]
    [SerializeField] private PlayerMove _playerMove = default;

    private bool _isKnockBacking = false; //ノックバック中か

    private Vector3 _minusDiretion = default; //見てる方向とは逆方向を入れる

    private float _powValue = default; //チャージ時間の乗数を入れる

    private float _force = default; //線形補正した値を入れる

    private bool _isInputLeftStick = false; //左スティックを入力してるかどうか

    private readonly string ENEMYTAG = "Enemy";
    private readonly string ENEMYBULLETTAG = "EnemyBullet";
    public bool IsInputLeftStick
    {
        set { _isInputLeftStick = value; }
    }

    public void SetDirection(Vector3 direction,float chargeTime)
    {
        //現在見てる方向と逆の方向を出す
        _minusDiretion = (direction * -1).normalized;
        //チャージ時間の3乗を求める
        _powValue = Mathf.Pow(chargeTime, 4.5f);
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

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(ENEMYTAG))
        {
            Rigidbody2D rigidBody = collision.rigidbody;
            float magnitude = rigidBody.velocity.magnitude;
            _minusDiretion = (this.transform.position - collision.transform.position ).normalized;
            //チャージ時間の3乗を求める
            _powValue = Mathf.Pow(magnitude, 4.5f);
            //最低1からpowValueまでの間で線形補正を行い、チャージ値ごとの吹き飛ばしをなめらかに
            _force = Mathf.Lerp(1, _powValue, 0.5f);
            _isKnockBacking = true;
        }
        if (collision.gameObject.CompareTag(ENEMYBULLETTAG))
        {
            EnemyShotBullet bullet = collision.gameObject.GetComponent<EnemyShotBullet>();
            float magnitude = bullet.GetCurrentSpeed();
            _minusDiretion = (this.transform.position - collision.transform.position).normalized;
            _powValue = Mathf.Pow(magnitude, 1.5f);
            //最低1からpowValueまでの間で線形補正を行い、チャージ値ごとの吹き飛ばしをなめらかに
            _force = Mathf.Lerp(1, _powValue, 0.5f);
            _isKnockBacking = true;
            Destroy(collision.gameObject);
        }
    }

    private void KnockBacking()
    {
        //見てる方向と反対方向に力を加える

        transform.position += _minusDiretion * _force * Time.fixedDeltaTime;
        switch (_isInputLeftStick)
        {
            case true:
                if (_force >= 0)
                {
                    _force -= 0.2f;
                }
                else
                {
                    _isKnockBacking = false;
                }

                break;

            case false:
                if (_force >= 0)
                {
                    _force -= 0.1f;

                }
                else
                {
                    _isKnockBacking = false;
                }
                break;
        }
    }

}
