using UnityEngine;

public class CoinKeep : MonoBehaviour
{

    public int _usefulCoinCount = 0;
    private int _getCoinCount = 0;
    private int _needToSpecial = 5;
    private bool _usefulSpecial = false;
    private GameObject _getNameItem;


    private void Update()
    {
        if(_usefulCoinCount >= _needToSpecial)
        {
            _usefulSpecial=true;
        }
        
        if (_usefulSpecial && Input.GetKeyDown(KeyCode.H))//必殺技使用
        {
            _usefulCoinCount -= _needToSpecial;
            print(_usefulCoinCount);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)//コイン取得
    {
        _getNameItem = collision.gameObject;
        if (_getNameItem.name == "_coin")
        {
            _getCoinCount++;
            _usefulCoinCount++;
            collision.gameObject.SetActive(false);
            print(_getCoinCount);
            print(_usefulCoinCount);
        }
    }
}
