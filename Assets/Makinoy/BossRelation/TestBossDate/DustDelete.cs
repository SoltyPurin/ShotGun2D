using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DustDelete : MonoBehaviour
{
    [SerializeField]
    private bool _isJumpDust = default;
    public void DelDust()
    {
        if (_isJumpDust)
        {
            this.gameObject.SetActive(false);
        }
        else
        {
            Destroy(this.gameObject);

        }
    }
}
