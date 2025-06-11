using UnityEngine;

public class BossAtack1 : MonoBehaviour
{
    [SerializeField] private GameObject _fallAtackArea;
    [SerializeField] private GameObject _player;
    private Animator _bossAnimater;
    private float _playerPos;
    private float _bossPos;
    private float _distance;
    private float _fallAtackDis = 5.8f;

    private bool _fallAtack = false;

    private void Start()
    {
        _bossAnimater = GetComponent<Animator>();
    }
    private void Update()
    {
        DistanceMinus();
        FallAtack();
    }

    private void DistanceMinus()//プレイヤーとの距離測定
    {
        _playerPos = _player.transform.position.x;
        _bossPos = gameObject.transform.position.x;
        _distance = Mathf.Abs(_bossPos - _playerPos);
    }

    private void FallAtack()//地ならし攻撃
    {
        if(_bossAnimater.GetBool("_isFallDemo")==false)
        _fallAtackArea.transform.position = new Vector2(transform.position.x,
            transform.position.y - 1);

        if (_fallAtackArea.activeSelf == true)
        {
            _fallAtack = true;
        }

        if (_distance <= _fallAtackDis)
        {
            _fallAtackArea.SetActive(true);
            _bossAnimater.SetBool("_isFallDemo", true);
        }
        else if (_distance > _fallAtackDis && _fallAtack)
        {
            _fallAtackArea.SetActive(false);
            _bossAnimater.SetBool("_isFallDemo", false);
        }
    }

}