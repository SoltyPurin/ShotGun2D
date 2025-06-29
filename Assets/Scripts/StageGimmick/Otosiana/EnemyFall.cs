using System.Collections;
using System.Collections.Generic;
using Unity.Loading;
using UnityEngine;

public class EnemyFall : MonoBehaviour
{
    private readonly string PLAYERTAGNAME = "Player";
    private readonly string ENEMYBULLETNAME = "EnemyBullet";
    [SerializeField, Header("ギミックが湧くスクリプト")]
    private WaveGimmickSpawn _waveGimmick = default;


    private void OnCollisionEnter2D(Collision2D collision)
    {
        bool cantFallObject = collision.gameObject.CompareTag(ENEMYBULLETNAME) || collision.gameObject.CompareTag(PLAYERTAGNAME);
        if (!cantFallObject)
        {
            FallMethod(collision.gameObject);
        }
    }

    private void FallMethod(GameObject collision)
    {
        EnemyKnockBack enKnockback = collision.gameObject.GetComponent<EnemyKnockBack>();
        if (enKnockback.CanKnockBack)
        {
            enKnockback.Fall();
            collision.gameObject.transform.position = this.gameObject.transform.position;
            Animator animator = collision.gameObject.GetComponent<Animator>();
            animator.enabled = true;
            animator.SetTrigger("Fall");
            if (collision.gameObject.CompareTag("Stone"))
            {
                StartCoroutine(StoneDestroy(collision.gameObject));
            }
            else if (collision.gameObject.CompareTag("Boss"))
            {
                EnemyTakeDamage takeDamage = collision.gameObject.GetComponent<EnemyTakeDamage>();
                _waveGimmick.StartCoroutine("RespawnFallHole");
                BossFallToCliffAndHole bossFall = collision.gameObject.GetComponent<BossFallToCliffAndHole>();
                bossFall.StartCoroutine("HoleFallMethod");
                takeDamage.FallDamage();
            }
            else
            {
                EnemyTakeDamage takeDamage = collision.gameObject.GetComponent<EnemyTakeDamage>();
                takeDamage.FallDamage();
            }
        }

        if(collision.CompareTag("Armor") || collision.CompareTag("MediumArmor"))
        {
            enKnockback.Fall();
            collision.gameObject.transform.position = this.gameObject.transform.position;
            Animator animator = collision.gameObject.GetComponent<Animator>();
            animator.enabled = true;
            animator.SetTrigger("Fall");

            ArmorMove armorMove = collision.gameObject.GetComponent<ArmorMove>();
            if(armorMove != null)
            {
                armorMove.ContactWithSomethingDuring();
                RushArmorCollisionHole(armorMove,collision.gameObject);
            }
        }
    }

    private void RushArmorCollisionHole(ArmorMove armorMove,GameObject collision)
    {
        if(armorMove.InitState == ArmorState.Rush)
        {
            ArmorTakeDamage takeDamage = collision.gameObject.GetComponent<ArmorTakeDamage>();
            if(takeDamage != null)
            {
                takeDamage.FallDamage();
            }
        }
    }

    private IEnumerator StoneDestroy(GameObject hitObject)
    {
        yield return new WaitForSecondsRealtime(1);
        Destroy(hitObject.gameObject);
    }
}
