using UnityEngine;

public class CoinKeep : MonoBehaviour
{
    [SerializeField] private PlayerStateManager _stateManager = default;
    [SerializeField] private InputChangeState _changeState = default;
    [SerializeField, Header("コインドロップ")]
    private PlayerCoinDrop _playerCoinDrop = default;

    private const int NEEDUSEULTIMATECOIN = 10; //必殺技を使うのに必要なコインの枚数
    private int _usefulCoinCount = 0;
    //[SerializeField, Header("ウルト使用可能アイコン")]
    //private GameObject _ultCanUseObject = default;

    private void Start()
    {
        //_ultCanUseObject.SetActive(false);
    }
    public int UsefullCoin
    {
        get { return _usefulCoinCount; }  //使用可能なコイン
    }
    private int _totalGetCoins = 0; //ここまで入手した全コイン
    public int TotalGetCoins
    {
        get { return _totalGetCoins; }
    }

    public int NeedUseUltimateCoin
    {
        get { return NEEDUSEULTIMATECOIN; }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            _usefulCoinCount += NEEDUSEULTIMATECOIN;
        }
    }

    private void FixedUpdate()
    {
        //if(_usefulCoinCount>= NEEDUSEULTIMATECOIN)
        //{
        //    _ultCanUseObject.SetActive(true);
        //}
        //else
        //{
        //    _ultCanUseObject.SetActive(false);
        //}
    }
    public void AdditionCoin()
    {
        _totalGetCoins++;
        _usefulCoinCount++;
    }

    public void ReduceCoin()
    {
        if (_usefulCoinCount > 0)
        {
            _usefulCoinCount--;
            _playerCoinDrop.CoinDrop(3);
        }
    }

    public void UseUltimate()
    {

        _usefulCoinCount -= NEEDUSEULTIMATECOIN;
        if(_usefulCoinCount < NEEDUSEULTIMATECOIN && _stateManager.PlayerState == PlayerState.Ultimate)
        {
            Debug.Log("ノーマル切り替え");
            _stateManager.NormalState();
            _changeState.UltimateActive = false;
        }
    }
}
