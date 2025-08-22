using UnityEngine;

public class InstantiateSpriteMaterial : MonoBehaviour
{
    [SerializeField, Header("スプライトレンダラー")]
    private SpriteRenderer _spriteRenderer = default;

    void Start()
    {
        _spriteRenderer.material = Instantiate(_spriteRenderer.material);
    }
}
