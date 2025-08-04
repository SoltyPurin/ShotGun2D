using System.Collections;
using System.Collections.Generic;
//using UnityEditor.Rendering.LookDev;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ScoreUIManager : MonoBehaviour
{
    [SerializeField, Header("ウェーブマネージャー")]
    private WaveManager _waveManager = default;

    [SerializeField,Header("合計スコア表示テキスト")]
    private Text _totalScoreText = default;

    [SerializeField,Header("項目用テキスト")]
    private Text[] _itemText = new Text[3];

    [SerializeField, Header("スコア用テキスト、上からタイム、緋弾、コンボ")]
    private Text[] _scoreText = new Text[3];

    [SerializeField,Header("項目の中身")]
    private string[] _itemTextContent = new string[3] { "Time...", "Hits Taken...", "MaxCombo..." };

    [SerializeField,Header("スコアを表示する時間")]
    private float _scoreDisplayTime = 3.0f;

    [SerializeField, Header("フェードアウトのイメージ")]
    private Image _fadeImage = default;

    [SerializeField, Header("フェードアウトにかかる時間")]
    private float _fadeDuration = 1.0f;

    [SerializeField, Header("ウェーブ移行時のフェードインにかかる時間")]
    private float _fadeInDuration = 2f;

    [SerializeField, Header("スコアを表示しているときのアルファ値")]
    private float _scoreShowingAlphaValue = 125.0f;

    private PlayerMove _playerMove = default;


    private void Start()
    {
        GameObject playerObj = GameObject.FindWithTag("Player");
        _playerMove = playerObj.GetComponent<PlayerMove>();
        for(int i = 0; i < _itemText.Length; i++)
        {
            _itemText[i].text = " ";
        }
        _totalScoreText.text = " ";
    }

    /// <summary>
    /// ウェーブごとのスコア表示する
    /// </summary>
    /// <param name="time">時間のランク</param>
    /// <param name="damage">緋弾のランク</param>
    /// <param name="combo">コンボのランク</param>
    /// <param name="total">合計のランク</param>
    public void PopText(int time,int damage,int combo,string total)
    {
        if(_itemText == null)
        {
            return;
        }
        for (int i = 0; i < _itemText.Length; i++)
        {
            _itemText[i].text = _itemTextContent[i];
        }
        _scoreText[0].text = CalcRank(time);
        _scoreText[1].text = CalcRank(damage);
        _scoreText[2].text = CalcRank(combo);
        _totalScoreText.text = total;


        Color32 initColor = _fadeImage.color;

        initColor.a = (byte)_scoreShowingAlphaValue;

        _fadeImage.color = initColor;

        _playerMove.IsFadeing = true;

        StartCoroutine(HiddenText());
    }

    private string CalcRank(int score)
    {
        if (score >= 3)
        {
            return "S";
        }
        else if (score >= 2)
        {
            return "A";
        }
        else
        {
            return "B";
        }
    }
    public IEnumerator HiddenText()
    {
        yield return new WaitForSeconds(_scoreDisplayTime);
        for (int i = 0; i < _itemText.Length; i++)
        {
            _itemText[i].text = " ";
            _scoreText[i].text = " ";
        }
        _totalScoreText.text = " ";

        if (!_waveManager.IsBossWave)
        {
            StartCoroutine(FadeOut());
        }
    }

    /// <summary>
    /// ウェーブが変わった時にフェードアウトさせる
    /// </summary>
    /// <returns></returns>
    private IEnumerator FadeOut()
    {
        float elapsedTime = 0.0f;                 // 経過時間を初期化
        Color startColor = _fadeImage.color;       // フェードパネルの開始色を取得
        Color endColor = new Color(startColor.r, startColor.g, startColor.b, 1.0f); // フェードパネルの最終色を設定

        // フェードアウトアニメーションを実行
        while (elapsedTime < _fadeDuration)
        {
            elapsedTime += Time.deltaTime;                        // 経過時間を増やす
            float t = Mathf.Clamp01(elapsedTime / _fadeDuration);  // フェードの進行度を計算
            _fadeImage.color = Color.Lerp(startColor, endColor, t); // パネルの色を変更してフェードアウト
            yield return null;                                     // 1フレーム待機
        }

        _fadeImage.color = endColor;  // フェードが完了したら最終色に設定
        StartCoroutine(FadeIn());
    }

    /// <summary>
    /// ウェーブが変わった後にフェードインさせる
    /// </summary>
    /// <returns></returns>
    private IEnumerator FadeIn()
    {
        yield return new WaitForSeconds(_fadeInDuration);
        Debug.Log("フェードイン");
        float elapsedTime = 0.0f;                 // 経過時間を初期化
        Color startColor = _fadeImage.color;       // フェードパネルの開始色を取得
        Color endColor = new Color(startColor.r, startColor.g, startColor.b, 0f); // フェードパネルの最終色を設定

        // フェードアウトアニメーションを実行
        while (elapsedTime < _fadeDuration)
        {
            elapsedTime += Time.deltaTime;                        // 経過時間を増やす
            float t = Mathf.Clamp01(elapsedTime / _fadeDuration);  // フェードの進行度を計算
            _fadeImage.color = Color.Lerp(startColor, endColor, t); // パネルの色を変更してフェードアウト
            yield return null;                                     // 1フレーム待機
        }

        _fadeImage.color = endColor;  // フェードが完了したら最終色に設定
        _playerMove.IsFadeing = false;
    }
}
