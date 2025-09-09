using UnityEngine;

public class EnedMovieScript : MonoBehaviour
{
    #region
    [SerializeField]
    private GameObject _boss = default;
    private BossJumpAtackShake _shake = default;
    private FollowingCameraToBurrel _cameraMove = default;
    protected SoulKeep _coinKeep = default;
    private readonly string PLAYERTAGNAME = "Player";
    private GameObject[] _enemyObjects = default;
    private GameObject[] _enemyObjects2 = default;
    private GameObject _player = default;
    private GameObject _camera = default;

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
        _coinKeep.AdditionCoin();
        _enemyObjects = GameObject.FindGameObjectsWithTag("Enemy");
        //_enemyObjects2 = GameObject.FindGameObjectsWithTag("Armor");
        foreach (GameObject enemy in _enemyObjects)
        {
            GameObject.Destroy(enemy);
        }
        //foreach (GameObject enemy2 in _enemyObjects2)
        //{
        //    GameObject.Destroy(enemy2);
        //}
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
