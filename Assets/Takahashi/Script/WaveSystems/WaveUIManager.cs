using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
///ウェーブ中に出てくるUIのアニメーションや文言を管理するクラス
/// </summary>
public class WaveUIManager : MonoBehaviour
{
    [SerializeField, Header("表示用テキスト")]
    private Text[] _waveTexts = new Text[2];

    [SerializeField, Header("テキストのアニメータ")]
    private Animator[] _animators = new Animator[2];
    [SerializeField, Header("フェードのアニメータ")]
    private Animator _fadeAnimator = default;

    public void PopText(string text, int count)
    {
        _waveTexts[count].text = text;
        _animators[count].SetTrigger("Pop");
    }

    /// <summary>
    /// ランクを表示する
    /// </summary>
    /// <param name="rank">ランク(S,A,B)</param>
    public void PopRank(string rank)
    {
        _waveTexts[2].text += "You're Score Is... " + rank;
        _animators[0].SetTrigger("Pop");
    }

    public void ReMoveRank()
    {
        _waveTexts[2].text = " ";
    }

    public void TextChange(string text, int count)
    {
        _waveTexts[count].text = text;
    }

    public void HiddenText(int count)
    {
        _animators[count].SetTrigger("Hidden");
    }

    public void FadeOutImage()
    {
        _fadeAnimator.SetTrigger("FadeOut");
    }

    public void FadeInImage()
    {
        _fadeAnimator.SetTrigger("FadeIn");
    }
}
