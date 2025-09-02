using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReleaseSoul : MonoBehaviour
{
    [SerializeField, Header("生成するソウルのオブジェクト")]
    private GameObject _soulObject = default;
    [SerializeField, Header("何個ソウルを出すか")]
    private int _releaseSoulCount = 7;

    private SEManager _se = default;

    private readonly string SEMANAGER_TAG = "SEManager";

    private void Start()
    {
        _se = GameObject.FindWithTag(SEMANAGER_TAG).GetComponent<SEManager>();
    }
    public void ReleaseProtocol()
    {
        for (int i = 0; i <= _releaseSoulCount; i++)
        {
            Vector2 spawnPos = transform.position;
            spawnPos.x += i * 0.1f;
            Instantiate(_soulObject, spawnPos, Quaternion.identity);
        }
        _se.PlayStepOnSoulFloor();
        Destroy(this.gameObject);  
    }
}
