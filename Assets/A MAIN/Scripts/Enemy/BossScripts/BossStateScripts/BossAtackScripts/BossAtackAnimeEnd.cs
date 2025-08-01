using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossAtackAnimeEnd : BossColliderTriggerSW
{
    #region
    [SerializeField, Header("衝撃波のオブジェクト")]
    protected GameObject _shockWave;
    [SerializeField] private GameObject _jumpAtackArea;
    [SerializeField] private GameObject _camera;
    [SerializeField] private Sprite _bulletSprite;

    private BossJumpAtack _bossJumpAtack = default;
    private BossStateManagement _stateManagement = default;

    protected float[] _shockLangeList = { 0, 45, 90, 135, 180, -45, -90, -135 };
    protected Vector2 _jumpAtackWaveDirection;

    #endregion

    private void Start()
    {
        _stateManagement = GetComponent<BossStateManagement>();
        _bossJumpAtack = GetComponent<BossJumpAtack>();
    }

    //Animationの終了後にState遷移
    public void JumpAttackEnd()
    {

        _jumpAtackArea.SetActive(false);
        for (int i = 0; i < _shockLangeList.Length; i++)
        {
            _jumpAtackWaveDirection = (_stateManagement.Player.transform.position - transform.position).normalized;
            Vector2 rotatedDir = Quaternion.AngleAxis(_shockLangeList[i], Vector3.forward) * _jumpAtackWaveDirection;
            EnemyShotBullet shotBullet = Instantiate(_shockWave, transform.position, Quaternion.identity).GetComponent<EnemyShotBullet>();
            shotBullet.transform.localScale = new Vector3(3, 3, 1);
            SpriteRenderer shotRenderer = shotBullet.GetComponent<SpriteRenderer>();
            shotRenderer.sprite = _bulletSprite;
            shotBullet.DirectionSetting(rotatedDir);
        }
        _bossCollider.isTrigger = false;
        _stateManagement._currentState = BossStateManagement.BossState.Cooldown;
    }
    public void SpecialMoveEnd()
    {
        _bossCollider.isTrigger = false;
        _stateManagement._currentState = BossStateManagement.BossState.Cooldown;
    }
    public void StunEnd()
    {
        _stateManagement._currentState = BossStateManagement.BossState.Cooldown;
    }
}
