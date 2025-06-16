using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CoinUI : MonoBehaviour
{
    [SerializeField] private CoinKeep _coinScript = default;
    [SerializeField] private Text _coinText = default;
    [SerializeField] private GameObject _canUltImage = default;
    private const int NEEDUSEULTIMATECOIN = 10; //必殺技を使うのに必要なコインの枚数

    private void FixedUpdate()
    {
        _coinText.text = _coinScript.UsefullCoin.ToString();
        if(_coinScript.UsefullCoin >= NEEDUSEULTIMATECOIN)
        {
            _canUltImage.SetActive(true);
        }
        else
        {
            _canUltImage.SetActive(false);
        }
    }
}
