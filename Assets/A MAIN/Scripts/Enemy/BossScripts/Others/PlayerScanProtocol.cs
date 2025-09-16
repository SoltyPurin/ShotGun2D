using UnityEngine;

public class PlayerScanProtocol : MonoBehaviour
{
    [SerializeField]
    private BossWaveCreate _waveCreate;

    private GameObject _camera = default;

    private FollowingCameraToBurrel _cameraMove = default;

    private bool _createSW = true;


    private void Start()
    {
        _camera = GameObject.FindGameObjectWithTag("MainCamera");
        _cameraMove = _camera.GetComponent<FollowingCameraToBurrel>();

    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && _createSW)
        {
            _waveCreate._waveSW = true;
            _createSW = false;
            this.enabled = false;
            _cameraMove._isMovie = true;
        }
    }

}
