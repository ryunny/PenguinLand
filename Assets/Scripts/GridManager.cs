using UnityEngine;

public class GridManager : MonoBehaviour
{
    [Header("그리드 설정")]
    public int width = 20;
    public int height = 20;
    public float cellSize = 1f;

    [Header("타일 프리팹")]
    public GameObject cellPrefab;

    // 셀 소유권: 0=빈칸, 1=플레이어1, 2=AI
    private int[,] grid;
    private GameObject[,] cellObjects;

    private readonly Color colorEmpty   = new Color(0.85f, 0.92f, 0.85f);
    private readonly Color colorPlayer1 = new Color(0.3f,  0.5f,  1.0f);
    private readonly Color colorAI      = new Color(1.0f,  0.3f,  0.3f);

    void Start()
    {
        grid        = new int[width, height];
        cellObjects = new GameObject[width, height];
        GenerateGrid();
    }

    void GenerateGrid()
    {
        Vector3 origin = new Vector3(
            -width  * cellSize / 2f,
            -height * cellSize / 2f,
            0f
        );

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 pos = origin + new Vector3(x * cellSize, y * cellSize, 0f);
                GameObject cell = Instantiate(cellPrefab, pos, Quaternion.identity, transform);
                cell.name = $"Cell_{x}_{y}";
                cell.transform.localScale = Vector3.one * (cellSize * 0.95f);
                cellObjects[x, y] = cell;
                SetCellColor(x, y, 0);
            }
        }
    }

    public void SetOwner(int x, int y, int owner)
    {
        if (!InBounds(x, y)) return;
        grid[x, y] = owner;
        SetCellColor(x, y, owner);
    }

    public int GetOwner(int x, int y)
    {
        if (!InBounds(x, y)) return -1;
        return grid[x, y];
    }

    public bool InBounds(int x, int y)
    {
        return x >= 0 && x < width && y >= 0 && y < height;
    }

    public int GetScore(int owner)
    {
        int count = 0;
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                if (grid[x, y] == owner) count++;
        return count;
    }

    void SetCellColor(int x, int y, int owner)
    {
        if (cellObjects[x, y] == null) return;
        var sr = cellObjects[x, y].GetComponent<SpriteRenderer>();
        if (sr == null) return;

        sr.color = owner switch
        {
            1 => colorPlayer1,
            2 => colorAI,
            _ => colorEmpty
        };
    }

    public Vector2Int WorldToGrid(Vector3 worldPos)
    {
        Vector3 origin = new Vector3(
            -width  * cellSize / 2f,
            -height * cellSize / 2f,
            0f
        );
        int x = Mathf.FloorToInt((worldPos.x - origin.x) / cellSize);
        int y = Mathf.FloorToInt((worldPos.y - origin.y) / cellSize);
        return new Vector2Int(x, y);
    }
}
