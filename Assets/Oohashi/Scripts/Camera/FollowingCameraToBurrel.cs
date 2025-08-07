using UnityEngine;

public class FollowingCameraToBurrel : MonoBehaviour
{
    [SerializeField] private GameObject _burrel = default;
    [SerializeField] private GameObject _player = default;
    [Header("ついてくるスピード")]
    [SerializeField] private float _followSpeed = 2;
    private GameObject _waveObject = default;
    private Wave _wave = default;

    private void FixedUpdate()
    {
        _waveObject = GameObject.FindGameObjectWithTag("CurrentWave");
        _wave = _waveObject.GetComponent<Wave>();
        //Vector3 targetPosition = _burrel.transform.position;
        //targetPosition.z = transform.position.z; // カメラのZ座標は固定

        //transform.position = Vector3.Lerp(transform.position, targetPosition, _followSpeed * Time.fixedDeltaTime);
        if (_wave._waveType != Wave.WaveType.Boss)
        {
            Vector3 targetPosition = _burrel.transform.position;
            targetPosition.z = transform.position.z; // カメラのZ座標は固定

            transform.position = Vector3.Lerp(transform.position, targetPosition, _followSpeed * Time.fixedDeltaTime);
        }
        else
        {
            Vector3 targetPosition = _burrel.transform.position;
        }
    }
}

