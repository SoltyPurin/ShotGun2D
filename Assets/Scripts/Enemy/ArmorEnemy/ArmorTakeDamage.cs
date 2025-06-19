using UnityEngine;

public class ArmorTakeDamage : EnemyTakeDamage
{
    [Header("ガードしてるかの判断用にスクリプト設定")]
    [SerializeField] private ArmorKnockBack _armorKnockbackScript = default;
    [Header("ガードしたときに食らうダメージの乗算用数字")]
    [SerializeField] private float _guardMultiplier = 250;
    [SerializeField,Header("ガードしたときの最低ダメージ")]
    private float _guardMinDamage = 100;
    private float _damage = 0;
    public override void SetTakeDamege(float chargeTime,PlayerState state)
    {
        _damageTextObject.SetActive(true);
        if (state == PlayerState.Ultimate)
        {
            _hpUI.UpdateHP(0);
            _damageText.text = _enemyHP.ToString();
            StartCoroutine(DeathProtocol(2));
            return;
        }
        bool isGuard = _armorKnockbackScript.IsFromFlont;
        if (isGuard) 
        {
            _damage = chargeTime * _guardMultiplier;
            _damage = Mathf.Max(_damage, _guardMinDamage);
        }
        else
        {
            _damage = chargeTime * _damageMultiplier;
            _damage = Mathf.Max(_damage, _minDamage);
        }
        _enemyHP = (_enemyHP - (int)_damage);
        _damageText.text = _damage.ToString("F0");
        _hpUI.UpdateHP(_enemyHP);
        if (_enemyHP <= 0)
        {
            StartCoroutine(DeathProtocol(chargeTime));
        }
        StartCoroutine(DeActiveDamageText());

    }
}
