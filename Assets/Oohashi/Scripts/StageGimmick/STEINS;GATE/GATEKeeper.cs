using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GATEKeeper : MonoBehaviour
{
    [SerializeField,Header("1つ目のゲート")]
    private MonoBehaviour _gateA;
    [SerializeField,Header("2つ目のゲート")]
    private MonoBehaviour _gateB;

    [SerializeField, Header("ワープの待機時間")]
    private float _warpWaitTime = 0.1f;

    private EnythingTouchGate _aGateScript = default;
    private EnythingTouchGate _bGateScript = default;

    private OneGateContactEnything _oneGateScript = default;

    private TwoGateContactEnything _twoGateScript = default;

    private bool _canWarp = true;

    private void Start()
    {
        _oneGateScript = _gateA.GetComponent<OneGateContactEnything>();
        _twoGateScript = _gateB.GetComponent<TwoGateContactEnything>();

        _aGateScript = _gateA as EnythingTouchGate;
        _bGateScript = _gateB as EnythingTouchGate;
    }

    private void FixedUpdate()
    {
        Debug.Log(_canWarp);
        if (!_canWarp)
        {
            return;
        }

        if (_oneGateScript.IsContact)
        {
            WarpToTwoGate(_oneGateScript.OneGateCollisionObject);
            _canWarp = false;
        }

        if (_twoGateScript.IsTwoGateContact)
        {
            WarpToOneGate(_twoGateScript.TwoGateCollisionObject);
            _canWarp = false;
        }

    }

    private void WarpToOneGate(GameObject collision)
    {
        collision.transform.position = _gateA.transform.position;
        StartCoroutine(ResetWarp());
    }

    private void WarpToTwoGate(GameObject collsion)
    {
        collsion.transform.position = _gateB.transform.position;
        StartCoroutine(ResetWarp());
    }

    private IEnumerator ResetWarp()
    {
        yield return new WaitForSeconds(_warpWaitTime);
        _aGateScript.ResetVariable();
        _bGateScript.ResetVariable();
        _canWarp = true;
    }
}
