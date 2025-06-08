using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ウェーブを管理するクラス
/// </summary>
public class WaveManager : MonoBehaviour
{
    [SerializeField, Header("ウェーブリスト")]
    private List<Wave> _waveList;

    [SerializeField, Min(0), Header("ウェーブの番号")]
    private int _waveIndex = 0;

    private  List<Wave> _cloneList = new List<Wave>();
    private int _cloneIndex = 0;
    private bool _listEnd = false;

    #region シングルトン化
    [HideInInspector]
    public static WaveManager _instance;

    private void Awake()
    {
        if(_instance == null)
        {
            _instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    #endregion

    private void Start()
    {
        _cloneList.Clear();
        StartWave(_cloneIndex);
    }

    private void FixedUpdate()
    {
        WaveDelete();
    }

    /// <summary>
    /// ウェーブを開始する用のメソッド
    /// </summary>
    /// <param name="index">index番目のウェーブを複製しcloneListに格納する。</param>
    private void StartWave(int index)
    {
        _cloneList.Add((Wave)Instantiate(_waveList[index]));
    }

    /// <summary>
    /// ウェーブの削除判定、及び次ウェーブ移行判定用のメソッド
    /// </summary>
    private void WaveDelete()
    {
        for(int i = 0; i < _cloneList.Count; i++)
        {
            //ウェーブが終了可能だった場合、ウェーブを削除する。
            if(_cloneList[i] && _cloneList[i].IsDelete())
            {
                Destroy(_cloneList[i].gameObject);
            }
        }

        //ウェーブがリストに存在しない、あるいは全て終わった場合リターン
        if(_waveList.Count <= 0 || IsEnd())
        {
            return;
        }

        //ウェーブ終了可能なら次のウェーブへ
        if (_cloneList[_cloneIndex].IsEnd())
        {
            NextWave();
        }
    }

    /// <summary>
    /// ウェーブ移行用メソッド
    /// </summary>
    private void NextWave()
    {
        //ウェーブがまだ残っているなら次のウェーブへ
        if(_waveIndex < (_waveList.Count - 1))
        {
            _waveIndex++;
            _cloneIndex++;
            StartWave(_waveIndex);
        }
        //残っていないなら終了
        else
        {
            _listEnd = true;
        }
    }

    /// <summary>
    /// 終了判定用メソッド
    /// </summary>
    /// <returns>_listEndの値をそのまま返す</returns>
    public bool IsEnd()
    {
        return _listEnd;
    }
}
