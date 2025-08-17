using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveTransitionAnim : MonoBehaviour
{
    #region 【変数】
    [SerializeField, Header("ウェーブの数を取得するためのスクリプト")]
    private WaveManager _waveManager = default;

    [SerializeField, Header("ウェーブ遷移のステートを監視するスクリプト")]
    private WaveTransition _waveTransition = default;

    [SerializeField, Header("アニメーター")]
    private Animator _animator = default;

    [SerializeField,Header("複製した白玉を入れるリスト")]
    private List<GameObject> _ballLists = new List<GameObject>();

    [SerializeField, Header("カメラ")]
    private GameObject _camera = default;

    //一回のウェーブ遷移で一回だけコルーチンを走らせる
    private bool _isTransitionRunning = false;

    // 立ち上がり検出用
    private bool _wasWaveChangeMoment = default;

    private Coroutine _runningRoutine;    // 実行中ハンドル

    #endregion

    #region【定数】
    private readonly string FIRST = "First";

    private readonly string SECOND = "Second";

    private readonly string THIRD = "Third";

    private readonly string FOURTH = "Fourth";

    private readonly string FIFTH = "Fifth";

    private readonly string SIXTH = "Sixth";
    #endregion

    private void FixedUpdate()
    {
        //this.transform.position = Vector2.zero;
        bool now = _waveTransition.IsWaveChangeMoment;
        if (!_wasWaveChangeMoment && now)
        {
            int idx = _waveManager.WaveIndex;
            TransitionAnim(idx);
        }

        _wasWaveChangeMoment = now;
    }

    private void TransitionAnim(int newIndex)
    {
        if (_isTransitionRunning)
        {
            return;
        }

        _runningRoutine = StartCoroutine(TriggerReset(newIndex));

        }

    private IEnumerator TriggerReset(int curIndex)
    {
        _isTransitionRunning = true;
        for(int i =0; i < _ballLists.Count; i++)
        {
            _ballLists [i].gameObject.SetActive(true);
        }
        try
        {
            yield return null;
            switch(curIndex)
            {
                case 1:
                    _animator.SetTrigger(FIRST);
                    break;

                case 2:
                    _animator.SetTrigger(SECOND);
                    break;

                case 3:
                    _animator.SetTrigger(THIRD);
                    break;

                case 4:
                    _animator.SetTrigger(FOURTH);
                    break;

                case 5:
                    _animator.SetTrigger(FIFTH);
                    break;

                case 6:
                    _animator.SetTrigger(SIXTH);
                    break;

            }
            //int count = _sizeAnimators.Length;
            //int prev = (curIndex - 1 + count) % count; // 環状で「一個前」

            //// 1) 移動トリガ（必要なら）
            //_moveAnimators[curIndex].SetTrigger("BallMoveTrigger");

            //// 2) サイズのアップ/ダウン（対象“だけ”に送る）
            //_sizeAnimators[curIndex].SetTrigger("SizeUp");
            //_sizeAnimators[prev].SetTrigger("SizeDown");

            //// 3) 必要なら待機（演出タイミング）
            //yield return new WaitForSeconds(0.35f);

            //// 4) Reset は“同じ対象にだけ”戻す（ズレ防止）
            //_sizeAnimators[curIndex].ResetTrigger("SizeUp");
            //_sizeAnimators[prev].ResetTrigger("SizeDown");
            //// MoveTriggerも必要に応じてReset
            //// _moveAnimators[currentIndexSnapshot].ResetTrigger("BallMoveTrigger");
        }
        finally
        {
            _isTransitionRunning = false;
            _runningRoutine = null;
        }
        //yield return new WaitForSeconds(0.5f);
        //for (int i = 0; i < _createBallCount; i++)
        //{
        //    Animator anim = _ballLists[i].GetComponent<Animator>();
        //    anim.ResetTrigger(BALLMOVETRIGGER);

        //    Transform parent = _ballLists[i].transform;

        //    foreach (Transform child in parent)
        //    {
        //        Debug.Log("探索一段階目");
        //        Animator sizeAnim = child.GetComponentInChildren<Animator>();
        //        if (sizeAnim != null)
        //        {
        //            Debug.Log("孫オブジェクトに付いてるコンポーネントを発見！");
        //            if (i == _waveManager.WaveIndex)
        //            {
        //                sizeAnim.ResetTrigger(SIZEUP);
        //            }
        //            else if (i == _waveManager.WaveIndex - 1 /*&& i != 0*/)
        //            {
        //                sizeAnim.ResetTrigger(SIZEDOWN);
        //            }

        //        }

        //    }


        //}

    }
}
