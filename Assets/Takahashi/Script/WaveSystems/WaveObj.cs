using UnityEngine;

/// <summary>
/// ウェーブ内に登場する敵に継承させるスクリプト
/// </summary>
public class WaveObj : MonoBehaviour
{
    [SerializeField, Header("アニメータ")]
    private Animator _animator;
    /// <summary>
    /// オブジェクトの生存判定用メソッド
    /// </summary>
    /// <returns>生きてるならtrue,死んでるならfalse</returns>
    public bool IsEnd()
    {       
        if (gameObject)
        {
            return false;
        }

        return true;
    }

    public void PopAnim()
    {
        if(_animator == null)
        {
            return;
        }

        _animator.SetTrigger("Pop");
    }
}
