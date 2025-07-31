using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.UI;

public class SoulMeter : MonoBehaviour
{
    [SerializeField, Header("ソウルの液体のオブジェクト")]
    private GameObject _soulObject = default;
    private RectTransform _soulRect = default;
    [SerializeField, Header("液体の上がり幅")]
    private int _soulUpValue = 1;

    [SerializeField, Header("ウルトがない状態の見た目")]
    private Sprite _unAssignSoulImage = default;

    [SerializeField,Header("ウルトが貯まった時の見た目")]
    private Sprite _assignSoulImage = default;

    [SerializeField,Header("Vstockのリスト")]
    private List<Image> _vstockList = new List<Image>();

    //現在アクティブになってるVストックのインデックス
    private int _initActiveVstockIndex = 0;

    private const int SOUL_MAX_VALUE = 9;

    private int _soulFirstPos = -780;

    private int _soulMaxPos = 60;

    private int _upValue = 0;

    private int _maxCeil = 0;

    private readonly string PLAYER_TAGNAME = "Player";

    private void Start()
    {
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
    /// vストックを光らせる、もし2つ光ってたら瓶の中身をマックスにする
    /// </summary>
    public void ActiveVStock()
    {
        if(_initActiveVstockIndex < 2)
        {
            _vstockList[_initActiveVstockIndex].sprite = _assignSoulImage;
        }
        else
        {
            _maxCeil = _soulMaxPos;
        }
        _initActiveVstockIndex++;
    }

    /// <summary>
    /// vストックを消費する、もし瓶の中身がマックスだったら先にそっちから消費する
    /// </summary>
    public void DeActiveVStock()
    {
        _initActiveVstockIndex--;
        if ( _initActiveVstockIndex < 2)
        {
            _vstockList[_initActiveVstockIndex].sprite = _unAssignSoulImage;
        }
        else
        {
            Vector2 soulPos = _soulObject.transform.localPosition;
            soulPos.y = _soulFirstPos;
            _soulRect.localPosition = soulPos;
            _maxCeil = _soulFirstPos;

        }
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
        Debug.Log("現在のVストックのインデックス" + _initActiveVstockIndex);
        Vector2 soulPos = _soulObject.transform.localPosition;

        if ((soulPos.y <= _maxCeil))
        {
            soulPos.y += _soulUpValue;
            _soulRect.localPosition = soulPos;
        }

    }
}
