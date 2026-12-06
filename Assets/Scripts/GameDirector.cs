using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Coordinates gameplay state: tracks money and countdown timer,
/// updates UI elements, receives score notifications from the player,
/// and stops the game when the timer expires.
/// </summary>
public class GameDirector : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerControl player;
    [SerializeField] private CoinFactory coinFactory;

    [Header("UI")]
    [SerializeField] private Text moneyText;
    [SerializeField] private Text timerText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Text finalMoneyText;

    [Header("Game Settings")]
    [SerializeField] private float gameDuration = 30f;
    [SerializeField] private bool freezeTimeOnGameOver = true;

    private int currentMoney;
    private float remainingTime;
    private bool isGameEnded;

    public int CurrentMoney => currentMoney;
    public float RemainingTime => remainingTime;
    public bool IsGameEnded => isGameEnded;

    private void Awake()
    {
        Time.timeScale = 1f;

        if (player == null)
        {
            player = FindAnyObjectByType<PlayerControl>();
        }

        if (coinFactory == null)
        {
            coinFactory = FindAnyObjectByType<CoinFactory>();
        }
    }

    private void OnEnable()
    {
        if (player != null)
        {
            player.OnMoneyCollected += AddMoney;
        }
    }

    private void OnDisable()
    {
        if (player != null)
        {
            player.OnMoneyCollected -= AddMoney;
        }
    }

    private void Start()
    {
        currentMoney = 0;
        remainingTime = Mathf.Max(0f, gameDuration);
        isGameEnded = false;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        UpdateMoneyUI();
        UpdateTimerUI();
    }

    private void Update()
    {
        if (isGameEnded)
        {
            return;
        }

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

    /// <summary>
    /// Adds money notified by the player and updates the UI.
    /// </summary>
    public void AddMoney(int amount)
    {
        if (isGameEnded || amount <= 0)
        {
            return;
        }

        currentMoney += amount;
        UpdateMoneyUI();
    }

    /// <summary>
    /// Reloads the current scene to play again.
    /// </summary>
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void EndGame()
    {
        if (isGameEnded)
        {
            return;
        }

        isGameEnded = true;

        if (coinFactory != null)
        {
            coinFactory.StopSpawning();
        }

        if (player != null)
        {
            player.SetControlEnabled(false);
        }

        if (finalMoneyText != null)
        {
            finalMoneyText.text = $"Final Money: ${currentMoney:N0}";
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        if (freezeTimeOnGameOver)
        {
            Time.timeScale = 0f;
        }
    }

    private void UpdateMoneyUI()
    {
        if (moneyText != null)
        {
            moneyText.text = $"Money: ${currentMoney:N0}";
        }
    }

    private void UpdateTimerUI()
    {
        if (timerText != null)
        {
            int seconds = Mathf.CeilToInt(remainingTime);
            timerText.text = $"Time: {seconds}s";
        }
    }
}
