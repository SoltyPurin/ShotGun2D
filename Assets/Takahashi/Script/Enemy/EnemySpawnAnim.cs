using UnityEngine;

public class EnemySpawnAnim : MonoBehaviour
{
    public enum AnimState
    {
        Wait,
        SpawnNotice,
        EnemySpawn,
    }

    [SerializeField, Header("アニメーターの取得")]
    private Animator _enemySprite = default;
    [SerializeField]
    private Animator _spawnPoint = default;

    [SerializeField, Header("コライダーの取得")]
    private Collider2D _enemyCollider = default;

    [SerializeField, Header("敵スプライトの取得")]
    private SpriteRenderer[] _spriteRenderers = default;

    [SerializeField, Header("キャンバス取得")]
    private Canvas _spriteCanvas = default;

    [SerializeField, Header("スクリプト取得")]
    private EnemyMove _enemyMove = default;

    [SerializeField, Header("敵出現までの時間")]
    private float _spawnTime = 2.0f;
    [SerializeField, Header("敵の判定出現までの時間")]
    private float _enableColliderTime = 1.0f;

    [HideInInspector]
    public AnimState _state = AnimState.Wait;

    private float _timer = 0.0f;

    private void Start()
    {
        _timer = 0.0f;
        
        _enemyCollider.enabled = false;
        _enemyMove.EnemyState = EnemyState.knockback;
        if (_spriteCanvas != null)
        {
            _spriteCanvas.enabled = false;
        }
        foreach (SpriteRenderer sr in _spriteRenderers)
        {
            if (sr != null)
            {
                sr.enabled = false;
            }
        }
    }

    private void FixedUpdate()
    {
        switch(_state)
        {
            case AnimState.Wait:
                break;
            case AnimState.SpawnNotice:
                NoticeTimer();
                break;
            case AnimState.EnemySpawn:
                SpawnTimer();
                break;
        }
    }

    private void NoticeTimer()
    {
        if (_timer >= _spawnTime)
        {
            foreach (SpriteRenderer sr in _spriteRenderers)
            {
                if (sr != null)
                {
                    sr.enabled = true;
                }
            }
            PopAnim();
            _timer = 0.0f;
            _state = AnimState.EnemySpawn;
            return;
        }

        _timer += Time.deltaTime;
    }

    private void SpawnTimer()
    {
        if(_timer >= _enableColliderTime)
        {
            _enemyCollider.enabled = true;
            _enemyMove.EnemyState = EnemyState.move;
            if(_spriteCanvas != null)
            {
                _spriteCanvas.enabled = true;
            }
            _timer = 0.0f;
            _state = AnimState.Wait;
            return;
        }

        _timer += Time.deltaTime;
    }

    public void StartAnim()
    {
        _spawnPoint.SetTrigger("Spawn");
        _state = AnimState.SpawnNotice;
    }

    private void PopAnim()
    {
        _spawnPoint.SetTrigger("Wait");
        _enemySprite.SetTrigger("Spawn");
    }
}
