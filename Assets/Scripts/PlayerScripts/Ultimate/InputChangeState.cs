using UnityEngine;

public class InputChangeState : MonoBehaviour
{
    [SerializeField] private CoinKeep _coinKeep = default;
    [SerializeField] private PlayerStateManager _stateManager = default;
    private const int NEEDUSEULTIMATECOIN = 5; //必殺技を使うのに必要なコインの枚数
    private bool _canUseUltimate = false; //ウルトを使用可能か
    private readonly string USEULTIMATEBUTTON = "Ultimate";
    private bool _ultimateActive = false;
    public bool UltimateActive
    {
        set { _ultimateActive = value; }
    }


    private void Update()
    {
        if (_coinKeep.UsefullCoin >= NEEDUSEULTIMATECOIN)
        {
            _canUseUltimate = true;
        }
        else
        {
            _canUseUltimate = false;
        }

        if (Input.GetButtonDown(USEULTIMATEBUTTON))
        {
            if (!_ultimateActive && _canUseUltimate)
            {
                _stateManager.UltimateState();
                _ultimateActive = true;
            }
            else if (_ultimateActive)
            {
                _stateManager.NormalState();
                _ultimateActive = false;
            }
        }

        Debug.Log($"状態: {_stateManager.PlayerState} / ウルトアクティブ: {_ultimateActive}");
    }
}
