using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    [SerializeField,Header("リスポーンポイントを登録するリスト")]
    private List<GameObject> _respawnPoints = new List<GameObject>();

    //現在のリスポーンポイントのインデックス
    private int _currentRespawnIndex = 0; 

    [SerializeField, Header("プレイヤーのオブジェクト")]
    private GameObject _playerObject = default;

    private void FixedUpdate()
    {
        Debug.Log("現在のウェーブインデックスは" +  _currentRespawnIndex);
    }

    /// <summary>
    /// 現在のウェーブのインデックスを加算
    /// </summary>
    public void CountUp()
    {
        _currentRespawnIndex++;
    }

    /// <summary>
    /// リストに登録されているリスポーンポイントにリスポーンする
    /// </summary>
    public void Respawn()
    {
        Debug.Log("リスポーン");
        Vector2 respawnPoint = _respawnPoints[_currentRespawnIndex].transform.position;
        _playerObject.transform.position = respawnPoint;
    }
}
