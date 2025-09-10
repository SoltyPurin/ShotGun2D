using UnityEngine;

public class EnedMovieScript : MonoBehaviour
{
    #region[ïœêîñº]
    //---GameObject,Script,Animatorìô---------------------------------
    [SerializeField, Header("É{ÉX")]
    private GameObject _boss = default;
    private GameObject _player = default;
    private GameObject _camera = default;

    private GameObject[] _enemyObjects = default;

    private BossJumpAtackShake _shake = default;
    private FollowingCameraToBurrel _cameraMove = default;
    protected SoulKeep _coinKeep = default;

    //---string------------------------------------------------
    private readonly string PLAYERTAGNAME = "Player";

    #endregion

    private void Start()
    {
        _player = GameObject.FindWithTag(PLAYERTAGNAME);
        _coinKeep = _player.GetComponent<SoulKeep>();

        _camera = GameObject.FindWithTag("MainCamera");
        _shake = _camera.GetComponent<BossJumpAtackShake>();

        _cameraMove = _camera.GetComponent<FollowingCameraToBurrel>();
        _cameraMove._isEnd = true;
    }
    public void MovieEnd()
    {
        _cameraMove._isBossWave = false;
        _coinKeep.AdditionCoin();
        _enemyObjects = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in _enemyObjects)
        {
            GameObject.Destroy(enemy);
        }
        Destroy(_boss);
    }

    public void BeShake()
    {
        _shake.ShakeStart();
    }

    public void FinShake()
    {
        _shake.ShakeEnd();
    }
}
