using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class C_FogOfWar : MonoBehaviour
{
    [Header("Referencias")]
    public Tilemap fogTilemap;          // Tilemap de niebla (por encima del mapa)
    public TileBase unexploredTile;     // negro opaco
    public TileBase exploredTile;       // negro semitransparente
    public Transform target;            // jugador (o cámara)

    [Header("Configuración")]
    public int visionRadius = 6;        // radio en celdas
    public Vector2Int mapSize = new Vector2Int(64, 64);
    public Vector2Int mapOrigin = Vector2Int.zero; // celda (0,0) del mapa
    //[Tooltip("Movimiento mínimo en celdas para recalcular la visión")]
    //public int updateThreshold = 2;

    // 0 = no explorado, 1 = explorado, 2 = visible ahora
    private byte[,] states;
    private HashSet<Vector3Int> currentVisible = new HashSet<Vector3Int>();
    private HashSet<Vector3Int> previousVisible = new HashSet<Vector3Int>();
    private Vector3Int lastTargetCell = new Vector3Int(int.MinValue, int.MinValue, 0);
    private readonly List<Vector3Int> toShow = new List<Vector3Int>(256);
    private readonly List<Vector3Int> toExplore = new List<Vector3Int>(256);


    void Start()
    {
        states = new byte[mapSize.x, mapSize.y];
        InitializeFogBatch();
        ForceUpdate();
    }

    void Update()
    {
        Vector3Int cell = fogTilemap.WorldToCell(target.position);
        if (cell == lastTargetCell) return;   // solo recalcula si cambiaste de celda
        lastTargetCell = cell;
        ForceUpdate();
    }
    void InitializeFogBatch()
    {
        int total = mapSize.x * mapSize.y;
        TileBase[] tiles = new TileBase[total];
        for (int i = 0; i < total; i++) tiles[i] = unexploredTile;

        BoundsInt bounds = new BoundsInt(mapOrigin.x, mapOrigin.y, 0, mapSize.x, mapSize.y, 1);
        fogTilemap.SetTilesBlock(bounds, tiles);
    }
    public void ForceUpdate()
    {
        Vector3Int center = fogTilemap.WorldToCell(target.position);

        // Intercambiamos sets para reutilizar memoria (sin allocations)
        var tmp = previousVisible;
        previousVisible = currentVisible;
        currentVisible = tmp;
        currentVisible.Clear();

        // 1) Calcular el nuevo conjunto visible
        int r2 = visionRadius * visionRadius;
        for (int dx = -visionRadius; dx <= visionRadius; dx++)
        {
            for (int dy = -visionRadius; dy <= visionRadius; dy++)
            {
                if (dx * dx + dy * dy > r2) continue;
                Vector3Int cell = new Vector3Int(center.x + dx, center.y + dy, 0);
                Vector2Int local = ToLocal(cell);
                if (!InBounds(local)) continue;
                currentVisible.Add(cell);
            }
        }

        toShow.Clear();
        toExplore.Clear();

        // 2) Celdas NUEVAS en visión → visibles (tile = null)
        foreach (var c in currentVisible)
        {
            if (!previousVisible.Contains(c))
            {
                toShow.Add(c);
                Vector2Int local = ToLocal(c);
                states[local.x, local.y] = 2;
            }
        }

        // 3) Celdas que DEJAN de ser visibles → exploradas (tile semitransparente)
        foreach (var c in previousVisible)
        {
            if (!currentVisible.Contains(c))
            {
                Vector2Int local = ToLocal(c);
                if (InBounds(local) && states[local.x, local.y] == 2)
                {
                    states[local.x, local.y] = 1;
                    toExplore.Add(c);
                }
            }
        }

        // 4) Aplicar en batch (2 llamadas en vez de ~226)
        ApplyBatch(toShow, null);
        ApplyBatch(toExplore, exploredTile);
    }

    void ApplyBatch(List<Vector3Int> cells, TileBase tile)
    {
        if (cells.Count == 0) return;
        TileBase[] tiles = new TileBase[cells.Count];
        for (int i = 0; i < tiles.Length; i++) tiles[i] = tile;
        fogTilemap.SetTiles(cells.ToArray(), tiles);
    }

    Vector2Int ToLocal(Vector3Int cell) => new Vector2Int(cell.x - mapOrigin.x, cell.y - mapOrigin.y);
    bool InBounds(Vector2Int p) => p.x >= 0 && p.y >= 0 && p.x < mapSize.x && p.y < mapSize.y;
}
