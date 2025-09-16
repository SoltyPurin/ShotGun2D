using UnityEngine;

public class EnedMovieScript : MonoBehaviour
{
    #region[変数名]
    //---GameObject,Script,Animator等---------------------------------
    [SerializeField, Header("ボス")]
    private GameObject _boss = default;
    private GameObject _player = default;
    private GameObject _camera = default;

    private GameObject[] _enemyObjects = default;

    private Animator _cameraAnimator = default;
    [SerializeField, Header("ボスのState管理")]
    private BossStateManagement _stateManagement = default;
    [SerializeField, Header("ボスのHP管理")]
    private BossHP _bossHP = default;
    private BossJumpAtackShake _shake = default;
    private FollowingCameraToBurrel _cameraMove = default;
    private SoulKeep _coinKeep = default;
    private PlayerStateManager _playerStateManager = default;

    //---string------------------------------------------------
    private readonly string PLAYERTAGNAME = "Player";

    #endregion

    private void Start()
    {
        _player = GameObject.FindWithTag(PLAYERTAGNAME);
        _coinKeep = _player.GetComponent<SoulKeep>();


        _camera = GameObject.FindWithTag("MainCamera");
        _cameraAnimator=_camera.GetComponent<Animator>();
        _cameraAnimator.SetTrigger("BossPop");
        _shake = _camera.GetComponent<BossJumpAtackShake>();

        _cameraMove = _camera.GetComponent<FollowingCameraToBurrel>();
        _cameraMove._isEnd = true;
    }

    public void PopEndReset()
    {
        _bossHP._isInvincible = false;
        _stateManagement.enabled = true;
        _cameraMove._isMovie = false;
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
