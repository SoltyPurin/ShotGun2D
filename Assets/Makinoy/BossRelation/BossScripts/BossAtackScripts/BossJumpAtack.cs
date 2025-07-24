using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class BossJumpAtack : MonoBehaviour
{
    [SerializeField,Header("Boss©g‚Ì“–‚½‚è”»’è")]
    internal CircleCollider2D _bossCollider;

    public void JumpAtackToPlayer()
    {
        _bossCollider.isTrigger = true;
    }

}
