using UnityEngine;

public class InputChangeState : MonoBehaviour
{
    [SerializeField] private CoinKeep _coinKeep = default;
    private const int NEEDUSEULTIMATECOIN = 5; //必殺技を使うのに必要なコインの枚数
    private bool _canUseUltimate = false; //ウルトを使用可能か
    private readonly string USEULTIMATEBUTTON = "Ultimate";


    private void FixedUpdate()
    {
        if (_coinKeep.UsefullCoin >= NEEDUSEULTIMATECOIN)
        {
            _canUseUltimate = true;
        }
        else
        {
            _canUseUltimate = false;
        }
        bool canUsingUltimate = _canUseUltimate && Input.GetButtonDown(USEULTIMATEBUTTON);

        if (canUsingUltimate)//必殺技使用
        {
            _coinKeep.UseUltimate(NEEDUSEULTIMATECOIN);
        }
    }

}
