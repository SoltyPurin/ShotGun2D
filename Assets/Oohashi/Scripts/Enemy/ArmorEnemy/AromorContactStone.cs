using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AromorContactStone : EnemyContactStone
{
    [SerializeField, Header("通常のアーマーのステートを取得")]
    private ArmorMove _armorMove = default;

    [SerializeField,Header("中ボスアーマーの被弾スクリプト(雑魚はここに登録しない)")]
    private MediumArmorTakeDamage _mediumTakeDamage = default;

    [SerializeField,Header("アーマーの被弾スクリプト(中ボスはここに登録しない)")]
    private ArmorTakeDamage _armorTakeDamage = default;

    private PlayTheBombEffect _playTheBombEffect = default;
    private SEManager _seManager = default;


    private void Start()
    {
        GameObject effectManager = GameObject.FindWithTag("EffectManager");
        _playTheBombEffect = effectManager.GetComponent<PlayTheBombEffect>();
        GameObject seManagerObject = GameObject.FindWithTag("SEManager");
        _seManager = seManagerObject.GetComponent<SEManager>();
        _counter = GameObject.FindWithTag("ComboCounter").GetComponent<ComboCounter>();
    }

    public override void ContactStoneMethod(GameObject collision)
    {
        base.ContactStoneMethod(collision);
        if(_armorMove.InitState == ArmorState.Rush)
        {
            if (_armorTakeDamage != null)
            {
                _armorTakeDamage.ContactStoneMethod();
            }
            else
            {
                _mediumTakeDamage.ContactStoneMethod();
            }
            _armorMove.ContactWithSomethingDuring();
            _playTheBombEffect.BreakEffect(transform.position);
            _seManager.PlayRoadKill();
            _counter.ComboPlus();
            Destroy(collision.gameObject);
        }
        Destroy(collision.gameObject);
    }
}
