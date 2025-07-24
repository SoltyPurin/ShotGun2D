using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using UnityEngine;
using UnityEngine.UI;

public class CoinUI : MonoBehaviour
{
    [SerializeField, Header("スクリプト取得")]
    private SoulKeep _coinScript = default;

    [SerializeField, Header("コインのカウンター")]
    private Text _coinText = default;

    [SerializeField, Header("VStockのカウンター")]
    private Text _stockText = default;

    [SerializeField, Header("ウルト発動可能UI")]
    private GameObject _canUltImage = default;

    [SerializeField, Header("スライダー")]
    private Slider[] sliders = new Slider[2];

    private const int NEEDUSEULTIMATECOIN = 10; //必殺技を使うのに必要なコインの枚数

    private void Start()
    {
        foreach (Slider slider in sliders)
        {
            slider.maxValue = NEEDUSEULTIMATECOIN;
        }
    }

    private void FixedUpdate()
    {
        _coinText.text = _coinScript.UseFullSoul.ToString();
        _stockText.text = _coinScript.VStock.ToString();
        if (_coinScript.UseFullSoul >= NEEDUSEULTIMATECOIN)
        {
            _canUltImage.SetActive(true);
        }
        else
        {
            _canUltImage.SetActive(false);
        }

        ChangeValue();
    }

    private void ChangeValue()
    {
        foreach (Slider slider in sliders)
        {
            slider.value = _coinScript.UseFullSoul;
        }
    }

}
