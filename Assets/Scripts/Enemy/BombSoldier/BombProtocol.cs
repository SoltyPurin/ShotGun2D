using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombProtocol : MonoBehaviour
{
    private bool _isBlowing = false;    //吹っ飛んでるかを判断
    public bool IsBlowing
    {
        set { _isBlowing = value; } //BombKnockBackから書き換える
    }

    [Header("爆発の力")]
    [SerializeField] private float _bombPower = 5f;
    [SerializeField,Header("爆発で敵に与えるダメージ")]
    private float _bombEnemyPower = 2f;
    [SerializeField, Header("爆発で弱点に与えるダメージ")]
    private float _weekDamage = 4;
    [Header("ダメージ処理を行うスクリプト")]
    [SerializeField] private BombTakeDamage _takeDamage = default;

    private PlayTheBombEffect _playTheBombEffect = default;

    private SEManager _playeTheSEManager = default;

    private readonly string PLAYERTAGNAME = "Player";

    private readonly string ENEMYTAGNAME = "Enemy";

    private readonly string BOSSTAGNAME = "Boss";


    private void Start()
    {
        GameObject effectManager = GameObject.FindWithTag("EffectManager");
        _playTheBombEffect = effectManager.GetComponent<PlayTheBombEffect>();
        GameObject seManager = GameObject.FindWithTag("SEManager");
        _playeTheSEManager = seManager.GetComponent<SEManager>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(PLAYERTAGNAME))
        {
            PlayerDamageKnockBack knockback = collision.gameObject.GetComponent<PlayerDamageKnockBack>();
            if (knockback != null)
            {
                Vector3 direction = (collision.transform.position- this.transform.position).normalized;
                knockback.SetDirection(direction, _bombPower,this.gameObject);
                _takeDamage.PlayerCollision();
                _playTheBombEffect.BombEffect(transform.position);
                _playeTheSEManager.PlayBombSound();
                BombCircleCheck();
            }
        }
        else
        {
            if (_isBlowing)
            {
                BombCircleCheck();
                _takeDamage.NormalDeath();
                _playTheBombEffect.BombEffect(transform.position);
                _playeTheSEManager.PlayBombSound();

            }
        }

        //bool canBomb = _isBlowing && (collision.gameObject.CompareTag(ENEMYTAGNAME) || collision.gameObject.CompareTag(BOSSTAGNAME));
        //if (canBomb)
        //{
        //}
    }

    public void BombCircleCheck()
    {
        float t = Mathf.Clamp01(_bombEnemyPower / 2f);
        float radius = Mathf.Lerp(10f, 3f, t);
        float maxAngle = Mathf.Lerp(5f, 90f, t);

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radius);

        foreach (Collider2D hit in hits)
        {
            if (hit.gameObject == this.gameObject) continue;
            Vector2 directionToTarget = (hit.transform.position - transform.position).normalized;
            Vector2 forward = Vector2.right;
            float angle = Vector2.Angle(forward, directionToTarget);
                GameObject hitObject = hit.gameObject;
            if (hit.gameObject.CompareTag("Bomb"))
            {
                BombTakeDamage bombTakedamage = hitObject.GetComponent<BombTakeDamage>();
                bombTakedamage.NormalDeath();
            }
            else if (hit.gameObject.CompareTag("WeekPoint"))
            {
                EnemyKnockBack knockback = hitObject.GetComponent<EnemyKnockBack>();
                EnemyTakeDamage takeDamage = hitObject.GetComponent<EnemyTakeDamage>();
                if (takeDamage != null)
                {
                    knockback.SetDirectionAndForce((Vector2)transform.position, _bombEnemyPower);
                    takeDamage.SetExplosionDamgage(_weekDamage);
                }
            }
            else
            {
                EnemyKnockBack knockback = hitObject.GetComponent<EnemyKnockBack>();
                EnemyTakeDamage takeDamage = hitObject.GetComponent<EnemyTakeDamage>();
                if (takeDamage != null)
                {
                    knockback.SetDirectionAndForce((Vector2)transform.position, _bombEnemyPower);
                    takeDamage.SetExplosionDamgage(_bombEnemyPower);
                }
                else if (knockback != null)
                {
                    knockback.SetDirectionAndForce((Vector2)transform.position, _bombEnemyPower);

                }

            }
        }
    
    }


    private void OnDrawGizmos()
    {
        float t = Mathf.Clamp01(_bombEnemyPower / 2f);
        float radius = Mathf.Lerp(10f, 3f, t);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);

    }

}
