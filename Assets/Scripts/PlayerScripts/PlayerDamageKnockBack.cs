using UnityEngine;

public class PlayerDamageKnockBack : MonoBehaviour
{
    private Vector2 _contactNormal = default;

    [Header("吹き飛ぶ力")]
    [SerializeField] private float _force = 2;
    [SerializeField, Header("ステート管理のスクリプト")]
    private PlayerStateManager _playerState = default;
    [SerializeField, Header("レバブルのスクリプト")] private ControllerVibelation _viblration = default;
    private float _originForce = default;//吹き飛ぶ力を保存する
    [SerializeField, Header("コインのスクリプト登録")]
    private CoinKeep _coinKeep = default;
    [SerializeField, Header("コライダー登録")]
    private CircleCollider2D _collider = default;

    private bool _isKnockBacking = false; //ノックバック中かを確認する

    private readonly string ENEMYBULLETTAGNAME = "EnemyBullet";//敵のタグの名前
    private readonly string FALLHOLETAGNAME = "Hole";

    private void Start()
    {
        _originForce = _force;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Stone"))
        {
            return;
        }else if (collision.gameObject.CompareTag("Bomb"))
        {
            return;
        }
        else if (collision.gameObject.CompareTag(FALLHOLETAGNAME))
        {
            transform.SetParent(collision.gameObject.transform);
            transform.localPosition = new Vector3(0, 0, 0);
            _coinKeep.ReduceCoin();
            return;
        }
        else if (collision.gameObject.CompareTag(ENEMYBULLETTAGNAME))
        {
            _coinKeep.ReduceCoin();
            SetDirection(_contactNormal, _force, collision.gameObject);
            _viblration.ViblartionSettingLeftAndRight((Vector2)collision.gameObject.transform.position);
            Destroy(collision.gameObject);
        }
        else
        {
            _contactNormal = collision.contacts[0].normal;
            _coinKeep.ReduceCoin();
            SetDirection(_contactNormal, _force, collision.gameObject);
            _viblration.ViblartionSettingLeftAndRight((Vector2)collision.gameObject.transform.position);
        }
    }

    /// <summary>
    /// 爆発でノックバックするスクリプト
    /// </summary>
    /// <param name="direction">吹き飛ぶ方向</param>
    /// <param name="power">吹き飛ぶ力</param>
    public void SetDirection(Vector3 direction, float power,GameObject collision)
    {
        //ノックバック中でなければ処理
            if (!_isKnockBacking)
            {
            _isKnockBacking = true;
                //チャージ時間の乗を求める
                float powValue = Mathf.Pow(power, 5f);
                //最低1からpowValueまでの間で線形補正を行い、チャージ値ごとの吹き飛ばしをなめらかに
                _force = Mathf.Lerp(3, powValue, 0.5f);
                _contactNormal = direction;
                _viblration.ViblartionSettingLeftAndRight((Vector2)collision.gameObject.transform.position);
            //見てる方向と反対方向に力を加える
            //吹っ飛びが遅いためフワフワに見える
        }
        else
        {
            _isKnockBacking = true;
            _force = 1;
            Vector2 randomOffset = Random.insideUnitCircle.normalized * 0.2f;
            Vector2 newDirection = ((Vector2)direction + randomOffset).normalized;
            _contactNormal = newDirection;
        }
    }


    public void Fall()
    {
        _force = 0;
    }

    public void ResetForce()
    {
        _force = 2f;
    }

    private void FixedUpdate()
    {
        if (_isKnockBacking)
        {
            transform.position += (Vector3)_contactNormal * _force * Time.fixedDeltaTime;
            Debug.Log("方向は" + _contactNormal + "力は" + _force);
            _playerState.KnockBackingState();
            _force -= 0.5f;
            //_collider.isTrigger = true;
            if (_force <= 0)
            {
                _force = _originForce;
                //_collider.isTrigger = false;
                _isKnockBacking = false;
                _playerState.NormalState();
            }
        }
    }
}
