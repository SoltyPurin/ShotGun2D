using UnityEngine;

public class BulletPool : MonoBehaviour
{
    [Header("銃弾のオブジェクト登録")]
    [SerializeField] private GameObject _bullet = default;
    [Header("銃弾の飛ぶ方向を計算するスクリプトを登録")]
    [SerializeField] private CulcBulletDirection _culcbulletDirection = default;
    private const int POOLBULLETLIMIT = 100; //プールで用意する最大銃弾量、100では足りないので要調整
    //プール用配列を用意
    [SerializeField] private GameObject[] _bulletPool = new GameObject[POOLBULLETLIMIT];
    private bool _isPlus = false;
    private void Awake()
    {
        for (int i = 0; i < POOLBULLETLIMIT; i++)//銃弾を生成してプールに登録
        {
            //生成しつつGameObject型のobjに登録
            GameObject obj = Instantiate(_bullet, transform.position, Quaternion.identity);
            obj.SetActive(false);//最初は非表示
            _bulletPool[i] = obj;//配列に登録
        }
    }

    public void ActiveBullet(Vector3 direction, Vector3 position, float chargeValue)
    {
        int bulletCount = 5;
        int activated = 0;
        for (int i = 0; i < _bulletPool.Length && activated < bulletCount; i++)
        {
            GameObject bullet = _bulletPool[i];
            if (!bullet.activeInHierarchy)
            {
                bullet.transform.position = position;
                bullet.SetActive(true);

                if (bullet.TryGetComponent(out Bullet bulletScript))
                {
                    bulletScript.ChargeTime = chargeValue;
                    Vector3 modifiedDir = _culcbulletDirection.CulcDirection(direction, chargeValue, _isPlus);
                    _isPlus = !_isPlus;
                    bulletScript.Init(modifiedDir, position);
                }

                activated++;
            }
        }
        ////foreach文で銃弾をアクティブ化して飛ばす
        //foreach (GameObject bullet in _bulletPool)
        //{
        //    //アクティブじゃなければ実行
        //    if (!bullet.activeInHierarchy)
        //    {
        //        bullet.transform.position = transform.position; // 発射位置をプレイヤーの場所にする
        //        bullet.SetActive(true);//アクティブにする

        //        //銃弾についてるスクリプトを取得できたら
        //        if (bullet.TryGetComponent(out Bullet bulletScript))
        //        {
        //            //方向計算スクリプトに情報を渡す
        //            direction = _culcbulletDirection.CulcDirection(direction, chargeValue, _isPlus);
        //            _isPlus = !_isPlus;
        //            bulletScript.Init(direction,position); // 向きをセット
        //        }
        //        break;
        //    }
        //}
    }

    public void ActiveUltBullet(Vector3 direction, Vector3 position, float chargeValue)
    {
        int bulletCount = 100;
        int activated = 0;
        for (int i = 0; i < _bulletPool.Length && activated < bulletCount; i++)
        {
            GameObject bullet = _bulletPool[i];
            if (!bullet.activeInHierarchy)
            {
                bullet.transform.position = position;
                bullet.SetActive(true);

                if (bullet.TryGetComponent(out Bullet bulletScript))
                {
                    bulletScript.ChargeTime = chargeValue;
                    Vector3 modifiedDir = _culcbulletDirection.CulcDirection(direction, chargeValue, _isPlus);
                    _isPlus = !_isPlus;
                    bulletScript.Init(modifiedDir, position);
                }

                activated++;
            }
        }


    }
}
