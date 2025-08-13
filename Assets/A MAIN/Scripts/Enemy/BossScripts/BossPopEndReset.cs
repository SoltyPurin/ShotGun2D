using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossPopEndReset : MonoBehaviour
{
    [SerializeField]
    private BossStateManagement _stateManagement;
    //private Sprite _originalSprite;

    //private void Awake()
    //{
    //    _originalSprite = GetComponent<Sprite>();
    //}
    public void PopEndReset()
    {
        _stateManagement.enabled = true;
        //GetComponent<SpriteRenderer>().sprite = _originalSprite;
    }
}
