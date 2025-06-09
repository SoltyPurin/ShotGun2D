using UnityEngine;

public class CoinKeep : MonoBehaviour
{

    private int _usefulCoinCount = 0;
    public int UsefullCoin
    {
        get { return _usefulCoinCount; }  //使用可能なコイン
    }
    private int _totalGetCoins = 0; //ここまで入手した全コイン
    public int TotalGetCoins
    {
        get { return _totalGetCoins; }
    }
    public void AdditionCoin()
    {
        _totalGetCoins++;
        _usefulCoinCount++;
    }

    public void ReduceCoin()
    {
        _usefulCoinCount--;
    }

    public void UseUltimate(int useCoinValue)
    {
        _usefulCoinCount -= useCoinValue;
    }
}
