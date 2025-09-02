using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SecondFormStart : MonoBehaviour
{
    [SerializeField]
    private NavMesh2DAgent _agent = default;
    [SerializeField]
    GameObject _secondEffect = default;
    [SerializeField]
    BossStateManagement _stateManagement = default;
    [SerializeField]
    private BossHP _bossHP = default;
    [SerializeField]
    private SpriteRenderer _bossSprite = default;
    public void ToBESecondForm()
    {
        _bossSprite.color = new Color(1, 0.47f, 0.47f);
        _bossHP._isInvincible = true;
        _stateManagement.enabled = false;
        _secondEffect.SetActive(true);
        _agent._moveSpeed = 15;

    }
}
