using UnityEngine;
using DG.Tweening;

public class PlayerTrenble : MonoBehaviour
{
    [SerializeField, Header("—h‚ê‚éŠÔ")]
    private float _durationTime = 0.2f;
    [SerializeField, Header("—h‚ê‚Ì‹­‚³")]
    private float _trenblePower = 2;
    [SerializeField, Header("—h‚ê‚Ì×‚©‚³")]
    private int _vibrato = 50;
    [SerializeField, Header("—h‚ê‚é•ûŒü‚Ìƒoƒ‰ƒcƒL")]
    private float _randomness = 90;
    public void DamageTrenble()
    {
        transform.DOShakePosition(duration: _durationTime,        
        strength: _trenblePower,   
        vibrato: _vibrato,                
        randomness: _randomness,           
        snapping: false,
        fadeOut: true);

    }
}
