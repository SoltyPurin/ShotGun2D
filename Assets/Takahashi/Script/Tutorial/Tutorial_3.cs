using UnityEngine;
using UnityEngine.UI;
using System.Collections;

/// <summary>
/// 三番目のチュートリアル用のスクリプト
/// </summary>
public class Tutorial_3 : TutorialCountUpper
{
    private enum State
    {
        Tutorial,
        Transition,
    }
    private State _state = State.Tutorial;

    [SerializeField, Header("敵の数")]
    private int _enemyCount = 0;

    [SerializeField, Header("デコイ")]
    private GameObject _decoy = default;

    [SerializeField, Header("Slider")]
    private Slider _slider = default;

    [SerializeField, Header("チェックマーク")]
    private GameObject _check = default;

    [SerializeField, Header("達成から遷移にかかる時間")]
    private float _transitionTime = 2.0f;

    private CreateGround _createGround = default;

    private float _timer = 0.0f;
    private int _enemyCounter = 0;

    void Start()
    {
        //各種数値の初期化
        _enemyCounter = _enemyCount;
        _timer = 0.0f;   
        _slider.maxValue = _enemyCounter;
        _check.SetActive(false);
        _createGround = GetComponent<CreateGround>();
    }

    private void FixedUpdate()
    {
        //switchで状態遷移
        switch (_state)
        {
            case State.Tutorial:
                break;

            case State.Transition:
                Transition();
                break;
        }
    }

    /// <summary>
    /// 敵が死んだ時に値を増やし、スライダーを調整するメソッド
    /// </summary>
    public override void CountDown()
    {
        _enemyCounter--;
        _slider.value++;

        if(_enemyCounter <= 0)
        {
            _check.SetActive(true);
            _state = State.Transition;
        }
    }

    /// <summary>
    /// タスククリア後次のチュートリアルに遷移するまでを管理するメソッド
    /// </summary>
    private void Transition()
    {
        if (_timer >= _transitionTime)
        {
            _timer = 0.0f;
            _createGround.GenerateGroundTile();
            StartCoroutine(DecoyDestroy());
            return;
        }

        _timer += Time.deltaTime;
    }

    private IEnumerator DecoyDestroy()
    {
        yield return new WaitForSeconds(0.1f);
        Destroy(_decoy);
    }

}
