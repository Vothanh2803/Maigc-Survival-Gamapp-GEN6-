using System.Collections.Generic;
using UnityEngine;

public class InfiniteMapManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform tileParent;

    private MapDataSO currentMap;

    private Dictionary<Vector2Int, GameObject> spawnedTiles = new();

    private Vector2Int lastPlayerTile;

    void Update()
    {
        if (currentMap == null || player == null)
            return;

        Vector2Int playerTile = GetPlayerTileCoord();

        if (playerTile != lastPlayerTile)
        {
            lastPlayerTile = playerTile;
            UpdateTiles();
        }
    }

    public void SetMap(MapDataSO map)
    {
        if (map == currentMap) return;

        ClearAllTiles();
        currentMap = map;

        lastPlayerTile = GetPlayerTileCoord();
        UpdateTiles();
    }

    void UpdateTiles()
    {
        HashSet<Vector2Int> neededTiles = new();

        int radius = currentMap.renderRadius;

        for (int x = -radius; x <= radius; x++)
        {
            for (int y = -radius; y <= radius; y++)
            {
                Vector2Int coord = lastPlayerTile + new Vector2Int(x, y);
                neededTiles.Add(coord);

                if (!spawnedTiles.ContainsKey(coord))
                {
                    SpawnTile(coord);
                }
            }
        }

        // remove tiles out of range
        List<Vector2Int> toRemove = new();

        foreach (var pair in spawnedTiles)
        {
            if (!neededTiles.Contains(pair.Key))
                toRemove.Add(pair.Key);
        }

        foreach (var coord in toRemove)
        {
            Destroy(spawnedTiles[coord]);
            spawnedTiles.Remove(coord);
        }
    }

    void SpawnTile(Vector2Int coord)
    {
        Sprite sprite = GetRandomTileSprite();

        GameObject tile = new GameObject($"Tile_{coord.x}_{coord.y}");
        tile.transform.parent = tileParent;

        Vector3 worldPos = new Vector3(
            coord.x * currentMap.tileSize,
            coord.y * currentMap.tileSize,
            0f
        );

        tile.transform.position = worldPos;

        var renderer = tile.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = -100;

        spawnedTiles.Add(coord, tile);
    }

    void ClearAllTiles()
    {
        foreach (var tile in spawnedTiles.Values)
        {
            Destroy(tile);
        }

        spawnedTiles.Clear();
    }

    Vector2Int GetPlayerTileCoord()
    {
        float size = currentMap.tileSize;
        int x = Mathf.FloorToInt(player.position.x / size);
        int y = Mathf.FloorToInt(player.position.y / size);
        return new Vector2Int(x, y);
    }

    Sprite GetRandomTileSprite()
    {
        var tiles = currentMap.groundTiles;
        return tiles[Random.Range(0, tiles.Length)];
    }
}
