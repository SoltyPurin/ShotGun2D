using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossPopEndReset : MonoBehaviour
{
    [SerializeField]
    private BossStateManagement _stateManagement = default;
    [SerializeField]
    private BossHP _bossHP = default;

    public void PopEndReset()
    {
        _bossHP._isInvincible = false;
        _stateManagement.enabled = true;

    }
}
