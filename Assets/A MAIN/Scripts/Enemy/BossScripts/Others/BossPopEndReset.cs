using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossPopEndReset : MonoBehaviour
{
    #region[変数名]
    //---GameObject,Script,Animator等---------------------------------
    [SerializeField, Header("ボスのState管理")]
    private BossStateManagement _stateManagement = default;
    [SerializeField, Header("ボスのHP管理")]
    private BossHP _bossHP = default;

    private FollowingCameraToBurrel _cameraMove = default;
    private GameObject _camera = default;

    #endregion

    private void Start()
    {
        _camera = GameObject.FindGameObjectWithTag("MainCamera");
        _cameraMove = _camera.GetComponent<FollowingCameraToBurrel>();
    }

    public void PopEndReset()
    {
        _bossHP._isInvincible = false;
        _stateManagement.enabled = true;
        _cameraMove._isMovie = false;
    }
}
