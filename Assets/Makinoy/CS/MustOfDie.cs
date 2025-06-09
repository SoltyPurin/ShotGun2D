
using UnityEngine;

public class MustOfDie : MonoBehaviour
{
    [SerializeField] private GameObject _player;
    [SerializeField] private GameObject _gage;

    private int _gageCount;

    void Update()//必殺技の使用可能ストック
    {
        _gageCount = _player.GetComponent<CoinKeep>()._usefulCoinCount;
        if (_gageCount >= 5)
        {
            _gage.SetActive(true);
        }
        else if(_gage.activeSelf==true&&_gageCount<5)
        {
            _gage.SetActive(false);
        }
    }
}
