using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 1つのウェーブに出現するオブジェクトを管理するクラスで、オブジェクトと出現タイミングを設定できる。
/// 終端に無を設定し時間を長めに取ると次ウェーブまでのインターバルに利用できる。
/// 使う際には空オブジェクトにこれをアタッチし、子オブジェクトに敵を配置する。
/// </summary>
public class Wave : MonoBehaviour
{
    [System.Serializable]
    private struct ObjData
    {
        public int _generateFrame; //オブジェクトが出現するまでの時間
        public WaveObj _waveObj; //WaveObjを継承した敵を設定
    }

    [SerializeField, Header("オブジェクトの格納場所")]
    private List<ObjData> _objList;

    private int _nowObj = 0;
    private int _frame = 0;
    private bool _waveEnd = false;

    private void Start()
    {
        ObjSetFalse();
    }

    private void FixedUpdate()
    {
        ObjSetTrue();
    }

    /// <summary>
    /// 全オブジェクトの無効化メソッド
    /// </summary>
    private void ObjSetFalse()
    {
        for(int i = 0; i < _objList.Count; i++)
        {
            if (_objList[i]._waveObj)
            {
                _objList[i]._waveObj.gameObject.SetActive(false);
            }
        }
    }

    /// <summary>
    /// オブジェクトの有効化用メソッド
    /// </summary>
    private void ObjSetTrue()
    {
        //オブジェクトが存在しない、もしくはウェーブ終了が有効ならリターン
        if(_objList.Count <= 0 || _waveEnd)
        {
            return;
        }

        _frame++;

        //generateFrame以上の時間が経ったらオブジェクトを有効化
        while(_frame >= _objList[_nowObj]._generateFrame)
        {
            if (_objList[_nowObj]._waveObj)
            {
                _objList[_nowObj]._waveObj.gameObject.SetActive(true);
                _objList[_nowObj]._waveObj.PopAnim();
            }

            NextObj();

            if (_waveEnd)
            {
                break;
            }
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
            ++_nowObj;
            _frame = 0;
        }
        else
        {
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