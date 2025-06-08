using UnityEngine;

/// <summary>
/// ウェーブ内に登場する敵に継承させるスクリプト
/// </summary>
public class WaveObj : MonoBehaviour
{
    /// <summary>
    /// オブジェクトの属性を設定。
    /// EXISENCEなら、死ぬまでウェーブ終了にならない。
    /// </summary>
    enum END_TYPE
    {
        NONE = 0,
        EXISTENCE, 
    }

    [SerializeField, Header("終了条件")]
    END_TYPE _endType = END_TYPE.NONE;

    /// <summary>
    /// オブジェクトの生存判定用メソッド
    /// </summary>
    /// <returns>生きてるならtrue,死んでるならfalse</returns>
    public bool IsEnd()
    {
        if(_endType == END_TYPE.EXISTENCE)
        {
            if (gameObject)
            {
                return false;
            }
        }

        return true;
    }
}
