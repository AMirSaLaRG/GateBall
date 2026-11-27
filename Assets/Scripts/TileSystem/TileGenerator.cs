using System.Collections.Generic;
using UnityEngine;

public class TileGenerator : MonoBehaviour
{
    [Header("Hex Map Setup")]
    [SerializeField] private GameObject TilePrefab;
    [SerializeField] private Vector2 tileOfset = new Vector2(1f, 1f);
    [SerializeField] private Vector2 mapSize = new Vector2(10f, 10f);

    [Range(0.1f, 1.5f)]
    [SerializeField] private float tileScale = 1f;

    [Header("Tile Movement & Scale")]
    [SerializeField] private float yOffsetOnActive = 0.01f;
    [SerializeField] private float activateDuration = 0.1f;
    [SerializeField] private float deactivateDuration = 0.3f;
    [SerializeField] private float scaleMultiplier = 0.2f;
    [SerializeField] private LayerMask whatIsBall;

    [Header("Tile Subtle Shake")]
    [SerializeField] private bool shakeOnActivate = true;
    [SerializeField] private Vector3 shakeRotationStrength = new Vector3(1.5f, 0f, 1.5f);
    [SerializeField] private int shakeVibrato = 12;

    [Header("Tile Color Shift")]
    [SerializeField] private bool changeColorOnActivate = true;
    [SerializeField] private Color activeColor = Color.yellow;
    [SerializeField] private string colorPropertyName = "_BaseColor";

    public Vector2 TileOffset => tileOfset * tileScale;
    public int RowCount => Mathf.Max(1, Mathf.CeilToInt(mapSize.y / Mathf.Max(0.0001f, TileOffset.y)));
    public int ColCount => Mathf.Max(1, Mathf.CeilToInt(mapSize.x / Mathf.Max(0.0001f, TileOffset.x)));

    private void Awake()
    {
        //GenerateHexMap();
    }

    [ContextMenu("Clear Hex Map")]
    public void ClearTiles()
    {
        if (transform.childCount == 0) return;

        while (transform.childCount != 0)
        {
            DestroyImmediate(transform.GetChild(0).gameObject);
        }
    }

    [ContextMenu("Generate Hex Map")]
    public void GenerateHexMap()
    {
        if (TilePrefab == null)
        {
            Debug.LogWarning("TileGenerator: Assign a TilePrefab before generating the hex map.", this);
            return;
        }

        ClearTiles();

        int rows = RowCount;
        int cols = ColCount;

        for (int i = 0; i < rows; i++)
        {
            GenerateARow(i, cols);
        }
    }

    private void GenerateARow(int rowNum, int colCount)
    {
        Vector2 scaledOffset = TileOffset;

        GameObject newRow = new GameObject($"Row: {rowNum}");
        newRow.transform.SetParent(transform, false);

        float localX = rowNum % 2 == 0 ? 0f : scaledOffset.x * 0.5f;
        float localZ = -rowNum * scaledOffset.y;

        newRow.transform.localPosition = new Vector3(localX, 0f, localZ);

        for (int i = 0; i < colCount; i++)
        {
            GameObject newTileObj = Instantiate(TilePrefab, newRow.transform);
            newTileObj.transform.localPosition = new Vector3(i * scaledOffset.x, 0f, 0f);
            newTileObj.transform.localScale = TilePrefab.transform.localScale * tileScale;
            newTileObj.name = $"{rowNum} - {i}";

            Tile tileComponent = newTileObj.GetComponent<Tile>();
            if (tileComponent == null)
            {
                tileComponent = newTileObj.AddComponent<Tile>();
            }

            tileComponent.Configure(
                yOffsetOnActive,
                activateDuration,
                deactivateDuration,
                scaleMultiplier,
                whatIsBall,
                shakeOnActivate,
                shakeRotationStrength,
                shakeVibrato,
                changeColorOnActivate,
                activeColor,
                colorPropertyName
            );
        }
    }

    public List<Tile> CollectExistingTiles()
    {
        List<Tile> tiles = new List<Tile>(RowCount * ColCount);
        GetComponentsInChildren(true, tiles);
        return tiles;
    }
}
