using UnityEngine;

public class FollowingCameraToBurrel : MonoBehaviour
{
    #region
    [SerializeField] private GameObject _burrel = default;
    [SerializeField] private GameObject _player = default;
    private GameObject _boss = default;
    [SerializeField] private float _followSpeed = 2;
    [SerializeField] private float _bossFollowSpeed = 2;
    [SerializeField] private float _zoomFactor = 0.5f;
    [SerializeField] private float _maxSize = 20.0f;
    [SerializeField] private float _minSize = 10.0f;
    private float _zoomSpeed = 10.0f;

    private Camera _camera;
    internal bool _isBossWave = false;
    internal bool _isEnd = false;
    private bool _hasChange = false;
    #endregion
    private void Start()
    {
        _camera = GetComponent<Camera>();
    }
    private void FixedUpdate()
    {
        if (_isBossWave)
        {

            //    if (!_isEnd)
            //    {
            //        if (_boss == null)
            //        {
            //            _boss = GameObject.FindGameObjectWithTag("BossSprite");
            //            if (_boss == null)
            //            {
            //                return;
            //            }
            //        }
            //        Vector3 targetPosition = (_player.transform.position + _boss.transform.position) / 2f;
            //        targetPosition.z = transform.position.z;

            //        transform.position = Vector3.Lerp(transform.position, targetPosition, _followSpeed * Time.fixedDeltaTime);
            //        float distance = Vector3.Distance(_player.transform.position, _boss.transform.position);
            //        float targetSize = Mathf.Clamp(distance * _zoomFactor, _minSize, _maxSize);
            //        _camera.orthographicSize = Mathf.Lerp(_camera.orthographicSize, targetSize, Time.deltaTime * _zoomSpeed);
            //    }
            //    else if (_boss != null && !_hasChange)
            //    {
            //        transform.position = new Vector3(_boss.transform.position.x,
            //            _boss.transform.position.y,
            //            transform.position.z);
            //        _hasChange = true;

            //    }
            //    else
            //    {
            //        return;
            //    }

            //}
            //else
            //{
            //    Vector3 targetPosition = _burrel.transform.position;
            //    targetPosition.z = transform.position.z;

            //    transform.position = Vector3.Lerp(transform.position, targetPosition, _bossFollowSpeed * Time.fixedDeltaTime);
            //}

            if (_boss == null)
            {
                _boss = GameObject.FindGameObjectWithTag("BossSprite");
                if (_boss == null)
                {
                    return;
                }
            }
            Vector3 targetPosition = (_player.transform.position + _boss.transform.position) / 2f;
            targetPosition.z = transform.position.z;

            transform.position = Vector3.Lerp(transform.position, targetPosition, _followSpeed * Time.fixedDeltaTime);
            float distance = Vector3.Distance(_player.transform.position, _boss.transform.position);
            float targetSize = Mathf.Clamp(distance * _zoomFactor, _minSize, _maxSize);
            _camera.orthographicSize = Mathf.Lerp(_camera.orthographicSize, targetSize, Time.deltaTime * _zoomSpeed);
        }
        else
        {
            Vector3 targetPosition = _burrel.transform.position;
            targetPosition.z = transform.position.z;

            transform.position = Vector3.Lerp(transform.position, targetPosition, _bossFollowSpeed * Time.fixedDeltaTime);
        }
    }
}

