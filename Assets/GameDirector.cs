using UnityEngine;
using TMPro;

public class GameDirector : MonoBehaviour
{
    [Header("UI 元件")]
    public TMP_Text scoreText;
    public TMP_Text timerText;
    public GameObject gameOverPanel;
    public TMP_Text finalScoreText;

    [Header("遊戲設定")]
    public float gameDuration = 60f;
    public LevelSelectManager levelSelectManager;

    private float remainingTime;
    private int score;
    private bool isGameActive;

    // 遊戲未開始或已結束時為 true，遊戲進行中為 false
    public bool IsGameOver => !isGameActive;

    private void Start()
    {
        PrepareLevelSelect();
    }

    private void Update()
    {
        if (!isGameActive) return;

        remainingTime -= Time.deltaTime;
        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            UpdateTimerUI();
            EndGame();
            return;
        }

        UpdateTimerUI();
    }

    public void PrepareLevelSelect()
    {
        isGameActive = false;
        remainingTime = gameDuration;
        score = 0;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        UpdateScoreUI();
        UpdateTimerUI();
    }

    public void StartGame()
    {
        score = 0;
        remainingTime = gameDuration;
        isGameActive = true;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        UpdateScoreUI();
        UpdateTimerUI();
    }

    public void AddScore(int delta)
    {
        if (!isGameActive) return;
        score += delta;
        UpdateScoreUI();
    }

    private void EndGame()
    {
        isGameActive = false;

        if (levelSelectManager != null)
        {
            levelSelectManager.OnLevelFinished(score);
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        if (finalScoreText != null)
        {
            finalScoreText.text = $"Score: {score}";
        }
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"{score} point";
        }
    }

    private void UpdateTimerUI()
    {
        if (timerText != null)
        {
            timerText.text = Mathf.CeilToInt(remainingTime).ToString();
        }
    }
}