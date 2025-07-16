using System.Collections;
using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

public class EnemyCountAndCreateTime : MonoBehaviour
{
    [SerializeField, Header("基準時間、ボス戦前を30秒と仮定して設定")]
    private float _expectedClearTime = 30f;

    [SerializeField, Header("基準となる敵数（例：ボス前は24体）")]
    private int _referenceEnemyCount = 24;


    //敵一体を殺すのにかかると思われる時間
    private float _baseTimePerEnemy = 0;

    //今回のウェーブの基準時間
    private float _baseTime = 0;

    public void EnemyCount(int count)
    {

        Debug.Log("今回のSランク時間は" + _baseTime);
    }


}
