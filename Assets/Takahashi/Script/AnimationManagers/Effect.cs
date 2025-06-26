using UnityEngine;

/// <summary>
/// 敵死亡時に出現するエフェクトのアニメーションなどを管理するクラス
/// </summary>
public class Effect : MonoBehaviour
{
    [SerializeField, Header("アニメーター")]
    private Animator _animator = default;

    //アニメーション開始用メソッド（使わない）
    public void StartAnim()
    {
        _animator.SetTrigger("Start");
    }

    //自身を消滅させるためのメソッド
    public void DestroyThis()
    {
        Destroy(this.gameObject);
    }
}
