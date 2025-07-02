using UnityEngine;

public class PlayTheBombEffect : MonoBehaviour
{
    [SerializeField, Header("爆発のエフェクト登録")]
    private ParticleSystem _bombParticle = default;
    [SerializeField, Header("爆発のエフェクトのオブジェクトを登録")]
    private GameObject _bombEffectObject = default;
    [SerializeField,Header("砕ける岩のエフェクト登録")]
    private ParticleSystem _breakStoneParticle = default;
    [SerializeField, Header("砕ける岩のエフェクトのオブジェクト登録")]
    private GameObject _breakStoneObject = default;


    public void BombEffect(Vector2 bombPosition)
    {
        _bombEffectObject.transform.position = bombPosition;
        _bombParticle.Play();
    }

    public void BreakEffect(Vector2 breakPosition)
    {
        _breakStoneObject.transform.position = breakPosition;
        _breakStoneParticle.Play();
    }
}
