using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GATEKeeper : MonoBehaviour
{
    [SerializeField, Header("1つ目のゲート")]
    private GameObject _gateOne = default;

    [SerializeField, Header("2つ目のゲート")]
    private GameObject _gateTwo = default;
    //大橋かっこいい

    private OneGateContactEnything _oneGateScript = default;

    private TwoGateContactEnything _twoGateScript = default;

    private void Start()
    {
        _oneGateScript = _gateOne.GetComponent<OneGateContactEnything>();
        _twoGateScript = _gateTwo.GetComponent<TwoGateContactEnything>();
    }

    private void FixedUpdate()
    {
        if (_oneGateScript.IsContact)
        {
            WarpToTwoGate();
        }

        if (_twoGateScript.IsTwoGateContact)
        {
            WarpToOneGate();
        }
    }

    private void WarpToOneGate()
    {
        _twoGateScript.TwoGateCollisionObject.transform.position = _gateOne.transform.position;
        _twoGateScript.ResetVariable();
    }

    private void WarpToTwoGate()
    {
        _oneGateScript.OneGateCollisionObject.transform.position = _gateTwo.transform.position;
        _oneGateScript.ResetVarialble();
    }
}
