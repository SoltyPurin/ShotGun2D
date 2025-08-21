using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerScan : MonoBehaviour
{
    [SerializeField]
    private BossWaveCreate _waveCreate;
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            _waveCreate._waveSW = true;
            this.enabled = false;
        }
    }

}
