using UnityEngine;

public class SoulKeep : MonoBehaviour
{
    [SerializeField] private PlayerStateManager _stateManager = default;
    [SerializeField] private InputChangeState _changeState = default;
    [SerializeField, Header("効果音")]
    private PlayerSEControlScript _seScript = default;
    [SerializeField, Header("VStockの所持上限")]
    private const int VSTOCK_LIMIT = 3;

    [SerializeField,Header("ソウルのメーターを表示するスクリプト")]
    private SoulMeter _soulMeter = default;

    [SerializeField,Header("プラスカウントを表示するスクリプト")]
    private SoulCountUI _soulCountUI = default;

    [SerializeField, Header("プレイヤーアニメ管理")]
    private PlayerAnimation _playerAnimation = default;

    //vストックが3つあるかどうかを判断する
    private bool _isVStockMax = false;


    private const int ONE_VSTOCK_NEED_SOUL = 10; //Vストックが1つ溜まるのに必要なソウルの数
    private int _initPossesionSoul = 0;

    //ウルトを使用する際に使用するストック、ソウル10個で1つ
    private int _vStock = 0;

    public int VStock
    {
        get { return _vStock; }
    }

    /// <summary>
    /// 使用可能なソウル
    /// </summary>
    public int UseFullSoul
    {
        get { return _initPossesionSoul; }  
    }


    /// <summary>
    /// ウルトを使用可能になるためのソウルの数
    /// </summary>
    public int NeedUseUltimateCoin
    {
        get { return ONE_VSTOCK_NEED_SOUL; }
    }

    /// <summary>
    /// 所持ソウルが規定数を超えたらvストックを1個貯める
    /// </summary>
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            _initPossesionSoul += ONE_VSTOCK_NEED_SOUL;
        }

        if(_initPossesionSoul >= ONE_VSTOCK_NEED_SOUL)
        {
            _vStock++;
            if (_vStock < 3)
            {
                _vStock = Mathf.Clamp(_vStock, 0, VSTOCK_LIMIT);
                _initPossesionSoul = 0;
                _soulMeter.ResetMeter();
                _soulMeter.ActiveVStock();
            }
            else
            {
                _initPossesionSoul = 0;
                _soulMeter.ActiveVStock();
            }
        }
        if(_vStock <= VSTOCK_LIMIT)
        {
            _isVStockMax = false;
        }
        else
        {
            _isVStockMax = true;
        }

        //取得ソウルをカウンターに表示
        _soulMeter.SetCount(_initPossesionSoul);
    }

    public void AdditionCoin()
    {
        if (!_isVStockMax)
        {
            _initPossesionSoul++;
            _seScript.PlayGetSoulSE();
            _soulMeter.AddMeter(_initPossesionSoul);
            _playerAnimation.SoulGet();
            _soulCountUI.SoulPlus();
        }
    }

    public void ReduceCoin()
    {
        if (!this.gameObject.scene.isLoaded)
        {
            return;
        }

        if (!this.gameObject.activeInHierarchy)
        {
            return;
        }

        if (_vStock >= 1)
        {
            if(_initPossesionSoul >= 1)
            {
                _initPossesionSoul = 0;
            }
            else
            {
                _vStock--;
                _soulMeter.DeActiveVStock();
            }
        }
        else
        {
            _initPossesionSoul = 0;
        }
    }

    public void UseUltimate()
    {

        _vStock--;
        _soulMeter.DeActiveVStock();
        if(_vStock <=0 && _stateManager.PlayerState == PlayerState.Ultimate)
        {
            _stateManager.NormalState();
            _changeState.UltimateActive = false;
        }
    }
}
