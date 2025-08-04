using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// 1つのウェーブに出現するオブジェクトを管理するクラスで、オブジェクトと出現タイミングを設定できる。
/// 使う際には空オブジェクトにこれをアタッチし、子オブジェクトに敵を配置、その敵をリストに追加しよう。
/// </summary>
public class Wave : MonoBehaviour
{
    #region structs
    [System.Serializable]
    private struct GimmickData
    {
        public int _generateFrame; //ギミックが出現するまでの時間
        public WaveGimmick _waveGimmick; //WaveGimmickを継承したギミックを設定
    }

    [System.Serializable]
    private struct ObjData
    {
        public int _generateFrame; //オブジェクトが出現するまでの時間
        public WaveObj _waveObj; //WaveObjを継承した敵を設定
    }
    #endregion

    public enum WaveType
    {
        Normal,
        Boss,
    }

    public enum Difficulty
    {
        Easy = 3,
        Normal = 2,
        Hard = 1
    }

    [Header("ウェーブの属性")]
    public WaveType _waveType = WaveType.Normal;

    [SerializeField, Header("ギミックの格納場所")]
    private List<GimmickData> _gimmickList;

    [SerializeField, Header("敵の格納場所")]
    private List<ObjData> _objList;

    [SerializeField, Header("ウェーブの難易度")]
    private Difficulty _difficulty = Difficulty.Easy;

    EnemyCountAndCreateTime _counter = default;

    //その他変数
    private int _nowGimmick = 0;
    private int _nowObj = 0;
    private int _gimmickFrame = 0;
    private int _objFrame = 0;
    private bool _gimmickSet = false;
    private bool _waveEnd = false;

    private void Start()
    {
        _gimmickFrame = 0;
        _objFrame = 0;
        ObjSetFalse();
        GameObject count = GameObject.FindWithTag("WaveScore");
        if ((count != null))
        {
            _counter = count.GetComponent<EnemyCountAndCreateTime>();
        }
        if (_counter != null)
        {
            _counter.EnemyCount(_objList.Count, (int)_difficulty);
        }
    }

    private void FixedUpdate()
    {
        GimmickSetTrue();
    }

    /// <summary>
    /// 全オブジェクトの無効化メソッド
    /// </summary>
    private void ObjSetFalse()
    {
        //ギミックを一旦全て無効化
        for(int i = 0; i < _gimmickList.Count; i++)
        {
            if (_gimmickList[i]._waveGimmick)
            {
                _gimmickList[i]._waveGimmick.gameObject.SetActive(false);
            }
        }

        //敵を一旦全て無効化
        for(int i = 0; i < _objList.Count; i++)
        {
            if (_objList[i]._waveObj != null )
            {
                _objList[i]._waveObj.gameObject.SetActive(false);
            }
        }
    }

    /// <summary>
    /// ギミックの有効化用メソッド
    /// </summary>
    private void GimmickSetTrue()
    {
        //ギミックが無い、もしくは有効化完了したら敵の有効化へ
        if(_gimmickList.Count <= 0 || _gimmickSet)
        {
            //敵の有効化メソッドを実行
            ObjSetTrue();
            return;
        }

        _gimmickFrame++;

        //generateFrame分時間が経ったら有効化して次へ
        while(_gimmickFrame >= _gimmickList[_nowGimmick]._generateFrame)
        {
            //リスト内にギミックが存在するなら、ギミックを出現させる。
            if (_gimmickList[_nowGimmick]._waveGimmick != null)
            {
                _gimmickList[_nowGimmick]._waveGimmick.gameObject.SetActive(true);
                _gimmickList[_nowGimmick]._waveGimmick.GimmickPopAnm();
            }

            //次のギミックへ移動
            NextGimmick();

            if (_gimmickSet)
            {
                break;
            }
        }
    }

    /// <summary>
    /// 敵の有効化用メソッド
    /// </summary>
    private void ObjSetTrue()
    {
        //オブジェクトが存在しない、もしくはウェーブ終了が有効ならリターン
        if(_objList.Count <= 0 || _waveEnd)
        {
            return;
        }

        _objFrame++;

        //generateFrame以上の時間が経ったらオブジェクトを有効化
        while(_objFrame >= _objList[_nowObj]._generateFrame)
        {
            //リスト内に敵が存在するなら出現させる。
            if (_objList[_nowObj]._waveObj != null)
            {
                _objList[_nowObj]._waveObj.gameObject.SetActive(true);
                _objList[_nowObj]._waveObj.PopAnim();
            }

            //次のギミックへ移動
            NextObj();

            if (_waveEnd)
            {
                break;
            }
        }
    }

    /// <summary>
    /// 次有効化するギミックの位置に遷移するメソッド
    /// </summary>
    private void NextGimmick()
    {
        if(_nowGimmick < (_gimmickList.Count - 1))
        {
            //指標を変更
            _nowGimmick++;
            _gimmickFrame = 0;
        }
        else
        {
            //ギミックセット完了を通達
            _gimmickSet = true;
        }
    }

    /// <summary>
    /// 次に有効化するオブジェクトの位置に遷移するメソッド
    /// </summary>
    private void NextObj()
    {
        //次のリストの位置に移動しframeの値を初期化
        if(_nowObj < (_objList.Count - 1))
        {
            //指標を変更
            ++_nowObj;
            _objFrame = 0;
        }
        else
        {
            //敵配置完了を通達
            _waveEnd = true;
        }
    }

    /// <summary>
    /// ウェーブが終了できるかどうかの判定をするメソッド
    /// </summary>
    /// <returns>全てのオブジェクトが有効なら終了</returns>
    public bool IsEnd()
    {
        for(int i = 0; i < _objList.Count; ++i)
        {
            if (_objList[i]._waveObj != null)
            {
                if (!_objList[i]._waveObj.IsEnd())
                {
                    return false;
                }
            }
        }
        if(_counter != null)
        {
            _counter.TimerStop();
        }

        return _waveEnd;
    }

    /// <summary>
    /// 全てのオブジェクトが消えたかどうかの判定用メソッド
    /// </summary>
    /// <returns>オブジェクトがまだ存在するならfalse,しなかったらtrue</returns>
    public bool IsDelete()
    {
        for(int i = 0; i < _objList.Count; i++)
        {
            if (_objList[i]._waveObj != null)
            {
                return false;
            }
        }

        return true;
    }
}