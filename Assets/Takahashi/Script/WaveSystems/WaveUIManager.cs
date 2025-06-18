using UnityEngine;
using UnityEngine.UI;

public class WaveUIManager : MonoBehaviour
{
    [SerializeField, Header("表示用テキスト")]
    private Text _waveText = default;

    [SerializeField, Header("テキストのアニメータ")]
    private Animator _animator = default;
    [SerializeField, Header("フェードのアニメータ")]
    private Animator _fadeAnimator = default;
    public void PopText(string text)
    {
        _waveText.text = text;
        _animator.SetTrigger("Pop");
    }

    public void TextChange(string text)
    {
        _waveText.text = text;
    }

    public void HiddenText()
    {
        _animator.SetTrigger("Hidden");
    }

    public void FadeOutImage()
    {
        _fadeAnimator.SetTrigger("FadeOut");
    }
}
