using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MapData", menuName = "Stage/Map")]
public class MapDataSO : ScriptableObject
{
    public Sprite[] groundTiles;
    public float tileSize = 5.12f;
    public int renderRadius = 4;
}
