using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Tilemap))]
public class TilemapTo3DPlatforms : MonoBehaviour
{
    [Header("3D Extrusion")]
    public float depth = 2f;
    public float zOffset = 0f; // Shift back (e.g. +depth * 0.5f) so front face sits at Z = 0
    public Material sideAndTopMaterial;
    public bool hide2DTilemapRenderer = false;

    [Header("Breakable Setup")]
    public bool trackPerCellForBreaking = false;

    [ContextMenu("Build 3D Platforms")]
    public void Build()
    {
        ClearGenerated();

        Tilemap tilemap = GetComponent<Tilemap>();
        tilemap.CompressBounds();

        Transform root = new GameObject($"{name}_3D").transform;
        root.SetParent(transform, false);

        Vector3 cellSize = tilemap.layoutGrid.cellSize;

        // Iterate painted tiles using cellBounds + HasTile
        foreach (Vector3Int cell in tilemap.cellBounds.allPositionsWithin)
        {
            if (!tilemap.HasTile(cell))
                continue;

            Vector3 localCenter = tilemap.GetCellCenterLocal(cell);
            localCenter.z += zOffset;

            GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = $"Tile_{cell.x}_{cell.y}";
            block.transform.SetParent(root, false);
            block.transform.localPosition = localCenter;
            block.transform.localScale = new Vector3(cellSize.x, cellSize.y, depth);

            // Keep 2D physics in charge so 2D player/raycasts don't conflict
            DestroyImmediate(block.GetComponent<Collider>());

            if (sideAndTopMaterial != null)
                block.GetComponent<MeshRenderer>().sharedMaterial = sideAndTopMaterial;

            if (trackPerCellForBreaking)
                block.AddComponent<BreakableTile3DCell>().Init(tilemap, cell);
        }

        if (hide2DTilemapRenderer && TryGetComponent<TilemapRenderer>(out var renderer))
            renderer.enabled = false;
    }

    [ContextMenu("Clear 3D Platforms")]
    public void ClearGenerated()
    {
        Transform existing = transform.Find($"{name}_3D");
        if (existing != null)
            DestroyImmediate(existing.gameObject);
    }
}

public class BreakableTile3DCell : MonoBehaviour
{
    private Tilemap sourceMap;
    private Vector3Int cellPos;

    public void Init(Tilemap map, Vector3Int cell)
    {
        sourceMap = map;
        cellPos = cell;
    }

    private void LateUpdate()
    {
        if (sourceMap != null && !sourceMap.HasTile(cellPos))
            Destroy(gameObject);
    }
}
