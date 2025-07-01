using UnityEngine;

public class FollowingCameraToBurrel : MonoBehaviour
{
    [SerializeField] private GameObject _burrel = default;
    [Header("ついてくるスピード")]
    [SerializeField] private float _followSpeed = 2;
    private void FixedUpdate()
    {
        Vector3 targetPosition = _burrel.transform.position;
        targetPosition.z = transform.position.z; // カメラのZ座標は固定

        transform.position = Vector3.Lerp(transform.position, targetPosition, _followSpeed * Time.fixedDeltaTime);
    }
}

