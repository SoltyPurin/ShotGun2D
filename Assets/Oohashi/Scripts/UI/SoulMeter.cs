using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoulMeter : MonoBehaviour
{
    [SerializeField, Header("ソウルの液体のオブジェクト")]
    private GameObject _soulObject = default;
    private RectTransform _soulRect = default;
    [SerializeField, Header("液体の上がり幅")]
    private int _soulUpValue = 1;

    private const int SOUL_MAX_VALUE = 9;

    private int _soulFirstPos = -780;

    private int _soulMaxPos = 0;

    private int _upValue = 0;

    private int _maxCeil = 0;

    private SoulKeep _soul = default;

    private void Start()
    {
        _soul = GameObject.FindWithTag("Player").GetComponent<SoulKeep>();
        _maxCeil = _soulFirstPos;
        _upValue = (_soulFirstPos *-1) / SOUL_MAX_VALUE;
        _soulRect = _soulObject.GetComponent<RectTransform>();
    }

    /// <summary>
    /// メーターを上げるメソッド
    /// </summary>
    /// <param name="count">現在の所有ソウルを渡す</param>
    public void AddMeter(int count)
    {
        _maxCeil = _soulFirstPos+ count * _upValue;

    }

    /// <summary>
    /// メーターをリセットする
    /// </summary>
    public void ResetMeter()
    {
        Vector2 soulPos = _soulObject.transform.localPosition;
        soulPos.y = _soulFirstPos;
        _soulRect.localPosition = soulPos;
        _maxCeil = _soulFirstPos;
    }

    private void Update()
    {
        Vector2 soulPos = _soulObject.transform.localPosition;
        Debug.Log("現在の上限が"+_maxCeil);
        Debug.Log("現在の座標が" + soulPos.y);

        if ((soulPos.y <= _maxCeil))
        {
            soulPos.y += _soulUpValue;
            _soulRect.localPosition = soulPos;
        }

    }
}
