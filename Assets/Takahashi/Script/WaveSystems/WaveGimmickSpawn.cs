using UnityEngine;

public class WaveGimmickSpawn : MonoBehaviour
{
    public enum GimmickState
    {
        Wait,
        SpawnNotice,
        GimmickSpawn,
    }

    [SerializeField, Header("アニメータ")]
    private Animator _spawnAnim = default;
    [SerializeField]
    private Animator _spawnPoint = default;

    [SerializeField, Header("コライダー")]
    private Collider2D _spawnCollider = default;

    [SerializeField, Header("スプライトの取得")]
    private SpriteRenderer[] _spriteRenderers = default;

    [SerializeField, Header("ギミック出現までの時間")]
    private float _spawnTime = 2.0f;
    [SerializeField, Header("コライダーがオンになるまでの時間")]
    private float _colliderOnTime = 0.55f;

    private float _timer = 0.0f;
    [SerializeField]
    private GimmickState _state = GimmickState.Wait;

    private void Start()
    {
        _timer = 0.0f;
        _spawnCollider.enabled = false;
        _state = GimmickState.Wait;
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
        switch (_state)
        {
            case GimmickState.Wait:
                break;
            case GimmickState.SpawnNotice:
                NoticeTimer();
                break;
            case GimmickState.GimmickSpawn:
                ColliderOn();
                break;
        }

        Debug.Log(_state);
        Debug.Log(_timer);
    }

    private void NoticeTimer()
    {
        if (_timer >= _spawnTime)
        {
            _timer = 0.0f;
            foreach (SpriteRenderer sr in _spriteRenderers)
            {
                if (sr != null)
                {
                    sr.enabled = true;
                }
            }
            _spawnAnim.SetTrigger("Spawn");
            _spawnPoint.SetTrigger("Wait");
            _state = GimmickState.GimmickSpawn;
            return;
        }

        _timer += Time.deltaTime;
    }

    private void ColliderOn()
    {
        if(_timer >= _colliderOnTime)
        {
            _timer = 0.0f;
            _spawnCollider.enabled = true;
            _state = GimmickState.Wait;
            return;
        }

        _timer += Time.deltaTime;
    }

    public void StartSpawn()
    {
        _state = GimmickState.SpawnNotice;
        _spawnPoint.SetTrigger("Spawn");
    }
}
