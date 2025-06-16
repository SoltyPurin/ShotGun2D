using UnityEngine;

/// <summary>
/// ウェーブ内に登場するギミックに継承させるスクリプト
/// </summary>
public class WaveGimmick : MonoBehaviour
{
    [SerializeField, Header("アニメータ")]
    private Animator _animator;

    /// <summary>
    /// ギミックの出現アニメーションの再生メソッド。
    /// 再生させたい場合、animator内でPopという名前のTriggerを作り、開始条件をそれに設定しておこう。
    /// </summary>
    public void GimmickPopAnm()
    {
        if (_animator != null)
        {
            _animator.SetTrigger("Pop");
        }
    }

    /// <summary>
    /// ギミックの消滅アニメーションの再生メソッド。
    /// 再生させたい場合、animator内でDestroyという名前のTriggerを作り、開始条件をそれに設定しておこう。
    /// </summary>
    public void GimmickDestroyAnm()
    {
        if( _animator != null)
        {
            _animator.SetTrigger("Destroy");
        }
    }
}
