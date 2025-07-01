using UnityEngine.UI;
using UnityEngine;

public class OverHeat : MonoBehaviour
{
    [SerializeField, Header("プレイヤーの入力ステートを変更するためのスクリプト")]
    private InputPlayerShot _playerInput = default;
    [SerializeField, Header("オーバーヒートまでの最大値")]
    private float _maxHeatValue = 9;
    public float MaxHeatValue
    {
        get { return _maxHeatValue; }
    }
    [SerializeField, Header("オバヒ減算に乗算する値")]
    private float _substructionMultiplier = 1.0f;
    [SerializeField, Header("完全オーバーヒートした時の減算に乗算する値")]
    private float _overHeatSubstructionMultiplier = 2.0f;
    [SerializeField, Header("オバヒのアニメーション")]
    private Animator _overHeatAnimator = default;
    [SerializeField,Header("効果音再生")]
    private PlayerSEControlScript _seScript = default;
    private float _tempMultiplier = 0.0f;
    //現在のオバヒの値
    private float _initHeatGage = 0;
    public float InitHeatGageValue
    {
        get { return _initHeatGage; }
    }
    private bool _isOverHeating = false;
    //打つたびにプラス1してゲージに追加。
    //常にオーバーヒートゲージは減るがチャージショットはクールタイムもあるので基本オーバーヒートしない

    public void ShotCountPlus()
    {
        _initHeatGage++;
    }

    private void FixedUpdate()
    {
        if (_initHeatGage >= 0)
        {
            _initHeatGage -= Time.fixedDeltaTime * _substructionMultiplier;
        }

        if(_initHeatGage >= _maxHeatValue && !_isOverHeating)
        {
            _isOverHeating = true;
            _playerInput.ShootState = ShootState.OverHeat;
            _tempMultiplier = _substructionMultiplier;
            _substructionMultiplier = _overHeatSubstructionMultiplier;
            _overHeatSubstructionMultiplier = _tempMultiplier;
            _overHeatAnimator.SetTrigger("Start");
            _seScript.PlayTheOverHeat();
        }
        else if(_initHeatGage <= 0 && _isOverHeating)
        {
            _playerInput.ShootState = ShootState.CanShoot;
            _tempMultiplier = _substructionMultiplier;
            _substructionMultiplier = _overHeatSubstructionMultiplier;
            _overHeatSubstructionMultiplier = _tempMultiplier;
            _isOverHeating = false;
            _overHeatAnimator.ResetTrigger("Start");
            _overHeatAnimator.SetTrigger("Wait");
        }
    }
}
