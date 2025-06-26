using UnityEngine.UI;
using UnityEngine;

public class OverHeat : MonoBehaviour
{
    [SerializeField, Header("プレイヤーの入力ステートを変更するためのスクリプト")]
    private InputPlayerShot _playerInput = default;
    [SerializeField, Header("オーバーヒートまでの最大値")]
    private float _maxHeatValue = 9;
    [SerializeField, Header("オーバーヒートのスライダー")]
    private Slider _heatSlider = default;
    [SerializeField, Header("オバヒ減算に乗算する値")]
    private float _substructionMultiplier = 1.0f;
    [SerializeField, Header("完全オーバーヒートした時の減算に乗算する値")]
    private float _overHeatSubstructionMultiplier = 2.0f;
    private float _tempMultiplier = 0.0f;
    private float _initHeatGage = 0;
    private bool _isOverHeating = false;
    //打つたびにプラス1してゲージに追加。
    //常にオーバーヒートゲージは減るがチャージショットはクールタイムもあるので基本オーバーヒートしない

    private void Start()
    {
        _heatSlider.maxValue = _maxHeatValue;
    }
    public void ShotCountPlus()
    {
        _initHeatGage++;
    }

    private void FixedUpdate()
    {
        if (_initHeatGage >= 0)
        {
            _initHeatGage -= Time.fixedDeltaTime * _substructionMultiplier;
            _heatSlider.value = _initHeatGage;
        }

        if(_initHeatGage >= _maxHeatValue && !_isOverHeating)
        {
            _isOverHeating = true;
            _playerInput.ShootState = ShootState.OverHeat;
            _tempMultiplier = _substructionMultiplier;
            _substructionMultiplier = _overHeatSubstructionMultiplier;
            _overHeatSubstructionMultiplier = _tempMultiplier;
        }else if(_initHeatGage <= 0 && _isOverHeating)
        {
            _playerInput.ShootState = ShootState.CanShoot;
            _tempMultiplier = _substructionMultiplier;
            _substructionMultiplier = _overHeatSubstructionMultiplier;
            _overHeatSubstructionMultiplier = _tempMultiplier;
            _isOverHeating = false;
        }
    }
}
