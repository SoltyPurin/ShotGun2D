using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class CreateGround : MonoBehaviour
{
    [SerializeField, Header("タイルマップ")]
    private Tilemap _tileMap = default;
    [SerializeField, Header("生成するタイル")]
    private TileBase _genTileBases = default;

    [SerializeField,Header("タイルマップを生成する座標")]
    private List<Vector2> _genPos = new List<Vector2>();

    public void GenerateGroundTile()
    {
        for(int i = 0;  i < _genPos.Count; i++)
        {
            Vector3Int cellPos = _tileMap.WorldToCell(_genPos[i]);
            _tileMap.SetTile(cellPos, _genTileBases);
        }
    }
}
