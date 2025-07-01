using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MediumArmorTakeDamage : ArmorTakeDamage
{
    [SerializeField, Header("岩で喰らうダメージ")]
    private float _stoneTakeDamage = 700;
    [SerializeField, Header("ウルトで喰らうダメージ")]
    private float _ultDamage = 1500;
    [SerializeField, Header("落下で喰らうダメージ")]
    private float _fallTakeDamage = 700;
    [SerializeField, Header("ステージに戻るスクリプト")]
    private BossFallToCliffAndHole _bossFall = default;

    public override void SetTakeDamege(float chargeTime, PlayerState state)
    {
        if (state == PlayerState.Ultimate)
        {
            _damage = _ultDamage;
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

    public override void ContactStoneMethod()
    {
        _damage = _stoneTakeDamage;
        _enemyHP = (_enemyHP - (int)_damage);
        _hpUI.UpdateHP(_enemyHP);
        if (_enemyHP <= 0)
        {
            StartCoroutine(DeathProtocol(1));
        }
    }

    public override void FallDamage()
    {
        _enemyMove.EnemyState = EnemyState.fall;
        _enemyHP -= (int)_fallTakeDamage;
        _playTheSEManager.PlayDropSound();
        _bossFall.StartCoroutine("HoleFallMethod");
        _hpUI.UpdateHP(_enemyHP);
        StartCoroutine(ReturnStage());
        if (_enemyHP <= 0)
        {
            StartCoroutine(DeathProtocol(1));
        }
    }

    private IEnumerator ReturnStage()
    {
        yield return new WaitForSeconds(2);
        _enemyMove.EnemyState = EnemyState.move;
        this.transform.position = new Vector2(0, 10);

    }

}
