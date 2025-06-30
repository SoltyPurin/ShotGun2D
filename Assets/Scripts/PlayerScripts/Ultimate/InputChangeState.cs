using UnityEngine;
using UnityEngine.InputSystem;

public class InputChangeState : MonoBehaviour
{
    [SerializeField, Header("モードチェンジエフェクトのオブジェクト")]
    private GameObject _toNormal = default;
    [SerializeField]
    private GameObject _toUlt = default;

    [SerializeField, Header("エフェクトのアニメータ")]
    private Animator _toNormalAnim = default;
    [SerializeField]
    private Animator _toUltAnim = default;

    [SerializeField, Header("ウルト中のオーラ")]
    private GameObject _ultAura = default;

    [SerializeField, Header("ウルト可能かどうかのオーラ")]
    private GameObject _canUltAura = default;

    [SerializeField, Header("ウルトフラッシュ")]
    private Animator _flashAnimator = default;

    [SerializeField, Header("効果音")]
    private PlayerSEControlScript _seScript = default;

    [SerializeField, Header("スクリプト取得")] 
    private CoinKeep _coinKeep = default;
    [SerializeField] 
    private PlayerStateManager _stateManager = default;

    private const int NEEDUSEULTIMATECOIN = 10; //必殺技を使うのに必要なコインの枚数
    private bool _canUseUltimate = false; //ウルトを使用可能か
    private readonly string USEULTIMATEBUTTON = "Ultimate";
    private bool _ultimateActive = false;
    private bool _isLeftTriggerPressed = false;
    public bool UltimateActive
    {
        set { _ultimateActive = value; }
    }

    private void Start()
    {
        if(_ultAura != null)
        {
            _ultAura.SetActive(false);
        }

        if(_canUltAura != null)
        {
            _canUltAura.SetActive(false);
        }
    }

    private void Update()
    {
        if (_coinKeep.UsefullCoin >= NEEDUSEULTIMATECOIN)
        {
            if (!_canUseUltimate)
            {
                _flashAnimator.SetTrigger("Flash");
                _seScript.PlayCanUseUltSound();
            }
            _canUseUltimate = true;

            if (!_canUltAura.activeInHierarchy && !_ultimateActive)
            {
                _canUltAura.SetActive(true);
            }
        }
        else if(_canUseUltimate)
        {
            _canUseUltimate = false;
            _ultimateActive = false;
            _canUltAura.SetActive(false);
            ToNormalAnimation();
        }
        float leftTriggerValue = Gamepad.current.leftTrigger.ReadValue();
        bool isLeftTriggerInput = leftTriggerValue >= 0.9f;
        if ((Input.GetButtonDown(USEULTIMATEBUTTON) || isLeftTriggerInput) && !_isLeftTriggerPressed)
        {
            _isLeftTriggerPressed = true;
            if (!_ultimateActive && _canUseUltimate)
            {
                _stateManager.UltimateState();
                _ultimateActive = true;
                ToUltAnimation();
            }
            else if (_ultimateActive)
            {
                _stateManager.NormalState();
                _ultimateActive = false;
                ToNormalAnimation();
            }

        }
        if (!isLeftTriggerInput)
        {
            _isLeftTriggerPressed = false;
        }

    }

    public void ToNormalAnimation()
    {
        if (_toNormal == null) return;
        _toNormal.transform.position = this.transform.position;
        _toNormalAnim.SetTrigger("Change");
        _ultAura.SetActive(false);
    }

    public void ToUltAnimation()
    {
        if(_toUlt == null) return;
        _toUlt.transform.position = this.transform.position;
        _toUltAnim.SetTrigger("Change");
        _ultAura.SetActive(true);
        _canUltAura.SetActive(false);
    }
}
