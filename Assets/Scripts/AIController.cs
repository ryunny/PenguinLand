using UnityEngine;

public class AIController : MonoBehaviour
{
    [Header("설정")]
    public float moveInterval = 0.3f;
    public int playerId = 2;

    private GridManager gridManager;
    private Vector2Int gridPos;
    private float moveTimer;
    private Vector2Int currentDir = Vector2Int.up;

    private readonly Vector2Int[] directions = {
        Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right
    };

    void Start()
    {
        gridManager = FindFirstObjectByType<GridManager>();

        // AI 시작 위치: 우상단 근처
        gridPos = new Vector2Int(gridManager.width - 3, gridManager.height - 3);
        transform.position = GridToWorld(gridPos);
        gridManager.SetOwner(gridPos.x, gridPos.y, playerId);
    }

    void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying) return;

        moveTimer += Time.deltaTime;
        if (moveTimer < moveInterval) return;
        moveTimer = 0f;

        Move();
    }

    void Move()
    {
        // 현재 방향으로 이동 가능하면 그대로, 아니면 랜덤 방향 전환
        Vector2Int next = gridPos + currentDir;

        if (!gridManager.InBounds(next.x, next.y) || Random.value < 0.15f)
        {
            // 이동 가능한 방향 중 빈칸 우선 선택
            ShuffleDirections();
            foreach (var dir in directions)
            {
                Vector2Int candidate = gridPos + dir;
                if (!gridManager.InBounds(candidate.x, candidate.y)) continue;
                currentDir = dir;
                next = candidate;
                if (gridManager.GetOwner(candidate.x, candidate.y) == 0) break; // 빈칸 우선
            }
        }

        if (!gridManager.InBounds(next.x, next.y)) return;

        gridPos = next;
        transform.position = GridToWorld(gridPos);
        gridManager.SetOwner(gridPos.x, gridPos.y, playerId);
    }

    void ShuffleDirections()
    {
        for (int i = directions.Length - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (directions[i], directions[j]) = (directions[j], directions[i]);
        }
    }

    public Vector3 GridToWorld(Vector2Int gp)
    {
        float cellSize = gridManager.cellSize;
        float originX  = -gridManager.width  * cellSize / 2f;
        float originY  = -gridManager.height * cellSize / 2f;
        return new Vector3(
            originX + gp.x * cellSize + cellSize / 2f,
            originY + gp.y * cellSize + cellSize / 2f,
            -1f
        );
    }
}
