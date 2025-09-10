using UnityEngine;
using UnityEngine.SceneManagement;

public class HPSprite : MonoBehaviour
{
    [SerializeField, Header("HPのスプライトを登録する配列")]
    private GameObject[] _hpSprites = new GameObject[5];

    private int _initHPValue = 0;

    private void Start()
    {
        _initHPValue = _hpSprites.Length - 1;
    }

    public void ReduceHP()
    {
        if(SceneManager.GetActiveScene().name == "HPHonpen")
        {
            _hpSprites[_initHPValue].SetActive(false);
            _initHPValue--;
        }
    }
}
