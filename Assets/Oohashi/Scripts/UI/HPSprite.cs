using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HPSprite : MonoBehaviour
{
    [SerializeField, Header("HPのスプライトを登録する配列")]
    private GameObject[] _hpSprites = new GameObject[4];

    private int _initHPValue = 0;
}
