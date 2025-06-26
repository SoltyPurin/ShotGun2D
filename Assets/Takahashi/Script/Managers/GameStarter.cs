using UnityEngine;
using UnityEngine.Playables;

public class GameStarter : MonoBehaviour
{
    [SerializeField, Header("Žæ“¾Œn")]
    private WaveManager _waveManager = default;
    [SerializeField]
    private PlayerStateManager _playerStateManager = default;
    [SerializeField]
    private GameObject _canvas = default;
    [SerializeField]
    private GameObject _StarterCanvas = default;

    [SerializeField, Header("ƒ^ƒCƒ€ƒ‰ƒCƒ“")]
    private PlayableDirector _playerDirector = default;

    private void Start()
    {
        _playerStateManager.KnockBackingState();
        _canvas.SetActive(false);

    }

    public void TimelineEnd()
    {
        _canvas.SetActive(true);
        _StarterCanvas.SetActive(false);
        _waveManager.StartWave(0);
        _playerStateManager.NormalState();
    }
}
