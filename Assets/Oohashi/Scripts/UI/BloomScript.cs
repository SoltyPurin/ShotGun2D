using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class BloomScript : MonoBehaviour
{
    //SoftKnee
    [SerializeField, Header("ポストプロセス")]
    private PostProcessVolume _postProcess = default;

    private Bloom _bloom = default;

    [SerializeField, Header("ブルームの強さ")]
    private float _strangthBloomValue = 1;

    private float _originStrangthBloomValue = default;
    [SerializeField, Header("ブルームを小さくする値")]
    private float _decBloomEffectValue = 0.05f;

    private bool _canSizeDownUltEffect = false;

    private Color32 _ultColor = new Color (0, 233, 255);

    private Color32 _criticalColor = new Color(255, 226, 0);

    private void Start()
    {
        _postProcess.profile.TryGetSettings<Bloom>(out _bloom);
        _originStrangthBloomValue = _strangthBloomValue;
    }

    /// <summary>
    /// ウルト撃った時のチェレンコフ光を表示
    /// </summary>
    public void UseUltimate()
    {
        _bloom.clamp.value = 2;
        _bloom.color.value = _ultColor;
        _bloom.softKnee.value = _strangthBloomValue;
        _canSizeDownUltEffect = true;
    }

    public void UseCritical()
    {
        _bloom.clamp.value = 2;
        _bloom.color.value = _criticalColor;
        _bloom.softKnee.value = _strangthBloomValue;
        _canSizeDownUltEffect = true;
    }

    private void FixedUpdate()
    {
        Debug.Log(_strangthBloomValue);
        if (_canSizeDownUltEffect)
        {
            _bloom.softKnee.value = _strangthBloomValue;
            _strangthBloomValue -= _decBloomEffectValue;
            if(_strangthBloomValue <= 0)
            {
                _bloom.clamp.value = 0;
                _bloom.softKnee.value = 0;
                _canSizeDownUltEffect = false;
            }
        }
        else
        {
            _strangthBloomValue = _originStrangthBloomValue;
        }
    }
}
