using System.Collections;
using UnityEngine;

public class BossZanzouken : MonoBehaviour
{
    [SerializeField, Header("残像がボス自身に戻っていくまで時間")]
    private float _waitForBoss = default;

    private GameObject _boss = default;
    //private void Start()
    //{
    //    _boss = GameObject.FindGameObjectWithTag("BossSprite");
    //    StartCoroutine(MyCoroutine());
    //}

    //IEnumerator MyCoroutine()
    //{
    //    Debug.Log("処理開始");
    //    yield return new WaitForSeconds(_waitForBoss);
    //    Vector3 targetPotision = _boss.transform.position;
    //    transform.position = Mathf.Lerp(targetPotision, transform.position, 5.0f);

    //}
}
