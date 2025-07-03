using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class UltBloom : MonoBehaviour
{
    //SoftKnee
    [SerializeField, Header("ポストプロセス")]
    private PostProcessVolume _postProcess = default;

    private Bloom _ultUsingBloom = default;

    [SerializeField, Header("ブルームの強さ")]
    private float _strangthBloomValue = 1;

    [SerializeField, Header("ブルームを小さくする値")]
    private float _decBloomEffectValue = 0.05f;

    private bool _canSizeDownUltEffect = false;

    private void Start()
    {
        _postProcess.profile.TryGetSettings<Bloom>(out _ultUsingBloom);
    }

    /// <summary>
    /// ウルト撃った時のチェレンコフ光を表示
    /// </summary>
    public void UseUltimate()
    {
        _ultUsingBloom.softKnee.value = _strangthBloomValue;
        _canSizeDownUltEffect = true;
    }

    private void FixedUpdate()
    {
        if (_canSizeDownUltEffect)
        {
            _ultUsingBloom.softKnee.value = _strangthBloomValue;
            _strangthBloomValue -= _decBloomEffectValue;
            if(_strangthBloomValue <= 0)
            {
                _ultUsingBloom.softKnee.value = 0;
                _canSizeDownUltEffect = false;
                _strangthBloomValue = 1;
            }
        }
    }
}
