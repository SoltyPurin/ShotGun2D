using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossJumpAtackState : IBossState
{
    private BossJumpAtack _jumpAtack;
    private BossAnimeManager _anime;
    private Transform _player;
    private BossStateManagement _context;

    private bool _hasJumpAtacked;

    public BossJumpAtackState(BossJumpAtack jumpAtack, BossAnimeManager anime, Transform player)
    {
        _jumpAtack = jumpAtack;
        _anime = anime;
        _player = player;
    }

    public void Enter(BossStateManagement boss)
    {
        _context=boss;
        _anime.PlayJumpAtack();
        _hasJumpAtacked = false;
    }

    public void Execute()
    {
        _context.Moving();

        if (!_hasJumpAtacked)
        {
            _jumpAtack.
        }
    }
}
