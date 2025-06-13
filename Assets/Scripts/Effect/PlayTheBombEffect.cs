using UnityEngine;

public class PlayTheBombEffect : MonoBehaviour
{
    [SerializeField, Header("爆発のエフェクト登録")]
    private ParticleSystem _bombParticle = default;
    [SerializeField, Header("爆発のエフェクトのオブジェクトを登録")]
    private GameObject _bombEffectObject = default;

    public void BombEffect(Vector2 bombPosition)
    {
        _bombEffectObject.transform.position = bombPosition;
        _bombParticle.Play();
    }
}
