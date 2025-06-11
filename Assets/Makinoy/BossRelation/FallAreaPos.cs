using UnityEngine;

public class FallAreaPos : MonoBehaviour
{
    [SerializeField] private GameObject _boss;
    private Vector2 _bossPos;


    private void Update()
    {
        _bossPos=_boss.transform.position;
        this.transform.position = new Vector2(_bossPos.x,_bossPos.y-1);
    }
}
