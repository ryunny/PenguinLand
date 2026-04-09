using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("설정")]
    public float moveInterval = 0.2f;
    public int playerId = 1;

    private GridManager gridManager;
    private Vector2Int gridPos;
    private float moveTimer;

    void Start()
    {
        gridManager = FindFirstObjectByType<GridManager>();
        gridPos = new Vector2Int(2, 2);
        transform.position = GridToWorld(gridPos);
        gridManager.SetOwner(gridPos.x, gridPos.y, playerId);
    }

    void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying) return;

        moveTimer += Time.deltaTime;
        if (moveTimer < moveInterval) return;

        Vector2Int dir = Vector2Int.zero;
        if      (Input.GetKey(KeyCode.UpArrow)    || Input.GetKey(KeyCode.W)) dir = Vector2Int.up;
        else if (Input.GetKey(KeyCode.DownArrow)  || Input.GetKey(KeyCode.S)) dir = Vector2Int.down;
        else if (Input.GetKey(KeyCode.LeftArrow)  || Input.GetKey(KeyCode.A)) dir = Vector2Int.left;
        else if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) dir = Vector2Int.right;

        if (dir == Vector2Int.zero) return;

        Vector2Int next = gridPos + dir;
        if (!gridManager.InBounds(next.x, next.y)) return;

        gridPos = next;
        transform.position = GridToWorld(gridPos);
        gridManager.SetOwner(gridPos.x, gridPos.y, playerId);
        moveTimer = 0f;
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
