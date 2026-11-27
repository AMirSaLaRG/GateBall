using System.Collections.Generic;
using UnityEngine;

public class TileManager : MonoBehaviour
{
    [SerializeField] private TileGenerator tileGenerator;
    [SerializeField] private Transform ball;
    [SerializeField] private float maxActivationDistance = 1.5f;

    private readonly List<Tile> allTiles = new List<Tile>();
    private Tile[,] tileGrid;
    private Tile currentActiveTile;
    private int rowCount;
    private int colCount;

    private void Awake()
    {
        if (tileGenerator == null)
            tileGenerator = FindFirstObjectByType<TileGenerator>();

        BuildTileCache();
    }

    private void Update()
    {
        if (ball == null || tileGrid == null) return;

        Tile closest = GetClosestTileToPosition(ball.position);

        if (closest != null && maxActivationDistance > 0f)
        {
            float maxSqr = maxActivationDistance * maxActivationDistance;
            float distSqr = SqrDistanceXZ(closest.transform.position, ball.position);
            if (distSqr > maxSqr)
                closest = null;
        }

        if (closest == currentActiveTile) return;

        if (currentActiveTile != null)
            currentActiveTile.Deactivate();

        currentActiveTile = closest;

        if (currentActiveTile != null)
            currentActiveTile.Activate();
    }

    private void BuildTileCache()
    {
        allTiles.Clear();
        if (tileGenerator == null) return;

        rowCount = tileGenerator.RowCount;
        colCount = tileGenerator.ColCount;
        tileGrid = new Tile[rowCount, colCount];

        List<Tile> found = tileGenerator.CollectExistingTiles();
        allTiles.AddRange(found);

        foreach (Tile tile in allTiles)
        {
            if (tile == null) continue;

            if (TryParseRowCol(tile.name, out int r, out int c))
            {
                if (r >= 0 && r < rowCount && c >= 0 && c < colCount)
                {
                    tileGrid[r, c] = tile;
                }
            }
        }
    }

    public Tile GetClosestTileToPosition(Vector3 worldPos)
    {
        if (tileGenerator == null || tileGrid == null || rowCount == 0 || colCount == 0)
            return null;

        Vector2 offset = tileGenerator.TileOffset;
        if (offset.x <= 0.0001f || offset.y <= 0.0001f)
            return GetClosestTileFallback(worldPos);

        Vector3 localPos = tileGenerator.transform.InverseTransformPoint(worldPos);

        int approxRow = Mathf.Clamp(Mathf.RoundToInt(-localPos.z / offset.y), 0, rowCount - 1);
        float rowShiftX = approxRow % 2 == 0 ? 0f : offset.x * 0.5f;
        int approxCol = Mathf.Clamp(Mathf.RoundToInt((localPos.x - rowShiftX) / offset.x), 0, colCount - 1);

        Tile bestTile = null;
        float bestSqrDist = float.MaxValue;

        for (int r = approxRow - 1; r <= approxRow + 1; r++)
        {
            if (r < 0 || r >= rowCount) continue;

            for (int c = approxCol - 1; c <= approxCol + 1; c++)
            {
                if (c < 0 || c >= colCount) continue;

                Tile candidate = tileGrid[r, c];
                if (candidate == null) continue;

                float sqrDist = SqrDistanceXZ(candidate.transform.position, worldPos);
                if (sqrDist < bestSqrDist)
                {
                    bestSqrDist = sqrDist;
                    bestTile = candidate;
                }
            }
        }

        return bestTile ?? GetClosestTileFallback(worldPos);
    }

    private Tile GetClosestTileFallback(Vector3 worldPos)
    {
        Tile best = null;
        float bestSqr = float.MaxValue;

        for (int i = 0; i < allTiles.Count; i++)
        {
            Tile t = allTiles[i];
            if (t == null) continue;

            float sqr = SqrDistanceXZ(t.transform.position, worldPos);
            if (sqr < bestSqr)
            {
                bestSqr = sqr;
                best = t;
            }
        }

        return best;
    }

    private static float SqrDistanceXZ(Vector3 a, Vector3 b)
    {
        float dx = a.x - b.x;
        float dz = a.z - b.z;
        return dx * dx + dz * dz;
    }

    private static bool TryParseRowCol(string tileName, out int row, out int col)
    {
        row = -1;
        col = -1;
        if (string.IsNullOrEmpty(tileName)) return false;

        int dashIndex = tileName.IndexOf('-');
        if (dashIndex <= 0 || dashIndex >= tileName.Length - 1) return false;

        string rPart = tileName.Substring(0, dashIndex).Trim();
        string cPart = tileName.Substring(dashIndex + 1).Trim();

        return int.TryParse(rPart, out row) && int.TryParse(cPart, out col);
    }
}
