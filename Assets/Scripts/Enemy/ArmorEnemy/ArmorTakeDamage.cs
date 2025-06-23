using UnityEngine;

public class ArmorTakeDamage : EnemyTakeDamage
{
    [Header("ガードしてるかの判断用にスクリプト設定")]
    [SerializeField] private ArmorKnockBack _armorKnockbackScript = default;
    [Header("ガードしたときに食らうダメージの乗算用数字")]
    [SerializeField] private float _guardMultiplier = 250;
    [SerializeField, Header("ガード時のエフェクト")]
    private Animator _guardEffect = default;

    [SerializeField,Header("ガードしたときの最低ダメージ")]
    private float _guardMinDamage = 100;
    private float _damage = 0;
    public override void SetTakeDamege(float chargeTime,PlayerState state)
    {
        if (state == PlayerState.Ultimate)
        {
            _hpUI.UpdateHP(0);
            StartCoroutine(DeathProtocol(2));
            return;
        }
        bool isGuard = _armorKnockbackScript.IsFromFlont;
        if (isGuard) 
        {
            _damage = chargeTime * _guardMultiplier;
            _damage = Mathf.Max(_damage, _guardMinDamage);
            _guardEffect.SetTrigger("Damage");
        }
        else
        {
            _damage = chargeTime * _damageMultiplier;
            _damage = Mathf.Max(_damage, _minDamage);
            _damageAnimator.SetTrigger("Damage");
            
        }
        _enemyHP = (_enemyHP - (int)_damage);
        _hpUI.UpdateHP(_enemyHP);
        if (_enemyHP <= 0)
        {
            StartCoroutine(DeathProtocol(chargeTime));
        }

    }
}
