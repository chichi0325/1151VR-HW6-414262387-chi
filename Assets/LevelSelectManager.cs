using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelSelectManager : MonoBehaviour
{
    [Header("關卡設定（依序填入第 1～3 關）")]
    public List<LevelConfig> levels = new List<LevelConfig>
    {
        new LevelConfig { levelName = "第 1 關", spawnInterval = 1.2f, fallSpeed = 6f, bombRate = 0.25f, targetScore = 100 },
        new LevelConfig { levelName = "第 2 關", spawnInterval = 0.85f, fallSpeed = 8.5f, bombRate = 0.40f, targetScore = 200 },
        new LevelConfig { levelName = "第 3 關", spawnInterval = 0.6f, fallSpeed = 11f, bombRate = 0.55f, targetScore = 300 }
    };

    [Header("場景物件參考")]
    public ItemFactory itemFactory;
    public GameDirector gameDirector;
    public GameObject factoryObject;

    [Header("選關 UI 元件")]
    public GameObject levelSelectPanel;
    public GameObject gameplayHudRoot;
    public Button level1Button;
    public Button level2Button;
    public Button level3Button;
    public TMP_Text currentLevelText;

    [Header("結算 UI 按鈕（選用）")]
    public Button nextLevelButton;
    public Button retryLevelButton;
    public Button backToMenuButton;

    private int currentLevelIndex = 0;

    private void Start()
    {
        Time.timeScale = 1f;

        if (level1Button != null) level1Button.onClick.AddListener(() => SelectLevel(0));
        if (level2Button != null) level2Button.onClick.AddListener(() => SelectLevel(1));
        if (level3Button != null) level3Button.onClick.AddListener(() => SelectLevel(2));

        if (nextLevelButton != null) nextLevelButton.onClick.AddListener(NextLevel);
        if (retryLevelButton != null) retryLevelButton.onClick.AddListener(RetryCurrentLevel);
        if (backToMenuButton != null) backToMenuButton.onClick.AddListener(ShowLevelSelect);

        ShowLevelSelect();
    }

    public void ShowLevelSelect()
    {
        Time.timeScale = 1f;
        ClearRemainingItems();

        if (gameDirector != null)
        {
            gameDirector.PrepareLevelSelect();
        }

        if (factoryObject != null) factoryObject.SetActive(false);
        if (gameplayHudRoot != null) gameplayHudRoot.SetActive(false);
        if (levelSelectPanel != null) levelSelectPanel.SetActive(true);
    }

    public void SelectLevel(int index)
    {
        if (index < 0 || index >= levels.Count) return;

        currentLevelIndex = index;
        LevelConfig cfg = levels[index];
        Time.timeScale = 1f;

        ClearRemainingItems();

        if (itemFactory != null)
        {
            itemFactory.ApplyLevelConfig(cfg.spawnInterval, cfg.fallSpeed, cfg.bombRate);
        }

        if (currentLevelText != null)
        {
            currentLevelText.text = cfg.levelName;
        }

        if (levelSelectPanel != null) levelSelectPanel.SetActive(false);
        if (gameplayHudRoot != null) gameplayHudRoot.SetActive(true);
        if (factoryObject != null) factoryObject.SetActive(true);

        if (gameDirector != null)
        {
            gameDirector.StartGame();
        }
    }

    public void OnLevelFinished(int finalScore)
    {
        if (factoryObject != null)
        {
            factoryObject.SetActive(false);
        }

        if (nextLevelButton != null)
        {
            bool hasNext = currentLevelIndex + 1 < levels.Count;
            nextLevelButton.gameObject.SetActive(hasNext);
        }
    }

    public void NextLevel()
    {
        if (currentLevelIndex + 1 < levels.Count)
        {
            SelectLevel(currentLevelIndex + 1);
        }
        else
        {
            ShowLevelSelect();
        }
    }

    public void RetryCurrentLevel()
    {
        SelectLevel(currentLevelIndex);
    }

    private void ClearRemainingItems()
    {
        foreach (var item in FindObjectsByType<FallingItem>(FindObjectsSortMode.None))
        {
            Destroy(item.gameObject);
        }
    }
}