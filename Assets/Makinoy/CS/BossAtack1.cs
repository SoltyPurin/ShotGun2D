using UnityEngine;

public class BossAtack1 : MonoBehaviour
{
    [SerializeField] private GameObject _fallAtackaria;
    [SerializeField] private GameObject _player;
    private Animator _bossAnimation;
    private float _playerPos;
    private float _bossPos;
    private float _distance;
    private float _fallAtackDis = 5.8f;

    private void Start()
    {
        _bossAnimation = gameObject.GetComponent<Animator>();
    }

    private void Update()
    {
        DistanceMinus();
        FallAtack();
    }

    private void DistanceMinus()
    {
        _playerPos = _player.transform.position.x;
        _bossPos = gameObject.transform.position.x;
        _distance = Mathf.Abs(_bossPos - _playerPos);
    }

    private void FallAtack()
    {
        if (_distance <= _fallAtackDis)
        {
            _fallAtackaria.SetActive(true);
            _bossAnimation.SetBool("_fallAtackBool", true);
        }
        else if (_distance > _fallAtackDis && _fallAtackaria.activeSelf == true)
        {
            _fallAtackaria.SetActive(false);
            _bossAnimation.SetBool("_fallAtackBool", false);
        }
    }
}