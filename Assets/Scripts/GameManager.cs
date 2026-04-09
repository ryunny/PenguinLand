using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("게임 설정")]
    public float gameDuration = 60f;   // 게임 시간 (초)

    [Header("UI")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI scoreText;
    public GameObject resultPanel;
    public TextMeshProUGUI resultText;

    private float timeLeft;
    public bool IsPlaying { get; private set; }

    private GridManager gridManager;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        gridManager = FindFirstObjectByType<GridManager>();
        StartGame();
    }

    void StartGame()
    {
        timeLeft = gameDuration;
        IsPlaying = true;
        if (resultPanel != null) resultPanel.SetActive(false);
    }

    void Update()
    {
        if (!IsPlaying) return;

        timeLeft -= Time.deltaTime;
        UpdateUI();

        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            EndGame();
        }
    }

    void UpdateUI()
    {
        if (timerText != null)
            timerText.text = $"{Mathf.CeilToInt(timeLeft)}";

        if (scoreText != null && gridManager != null)
        {
            int p1 = gridManager.GetScore(1);
            int ai = gridManager.GetScore(2);
            scoreText.text = $"나 {p1}  |  AI {ai}";
        }
    }

    void EndGame()
    {
        IsPlaying = false;

        if (gridManager == null) return;
        int p1 = gridManager.GetScore(1);
        int ai = gridManager.GetScore(2);

        if (resultPanel != null) resultPanel.SetActive(true);
        if (resultText != null)
        {
            if (p1 > ai)       resultText.text = "승리! 🎉";
            else if (p1 < ai)  resultText.text = "패배...";
            else               resultText.text = "무승부!";

            resultText.text += $"\n나 {p1} : AI {ai}";
        }
    }
}
