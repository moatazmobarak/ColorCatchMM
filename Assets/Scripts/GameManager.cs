using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI targetColorText;
    public GameObject gameOverPanel; 
    public Button restartButton;     

    [Header("Gameplay Settings")]
    public float timeLeft = 60f;
    public int score = 0;
    public Color targetColor;

    private float colorChangeInterval = 10f; 
    private float nextColorChangeTime;

    void Start()
    {
        Time.timeScale = 1f;

        PickNewTargetColor();
        UpdateUI();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (restartButton != null)
            restartButton.onClick.AddListener(RestartGame);

        nextColorChangeTime = Time.time + colorChangeInterval;
    }

    void Update()
    {

        timeLeft -= Time.deltaTime;
        if (timeLeft < 0) timeLeft = 0;
        timerText.text = "Time: " + Mathf.CeilToInt(timeLeft);

        if (timeLeft <= 0)
        {
            GameOver();
        }

        if (Time.time >= nextColorChangeTime && timeLeft > 0)
        {
            PickNewTargetColor();
            nextColorChangeTime = Time.time + colorChangeInterval;
        }
    }

    public void AddScore(int value)
    {
        score += value;
        UpdateUI();
    }

    void UpdateUI()
    {
        scoreText.text = "Score: " + score;
        timerText.text = "Time: " + Mathf.CeilToInt(timeLeft);
        targetColorText.text = "Target: " + ColorName(targetColor);

        targetColorText.color = targetColor;
    }

    void PickNewTargetColor()
    {
        Color[] colors = { Color.red, Color.green, Color.blue };
        targetColor = colors[Random.Range(0, colors.Length)];
        UpdateUI();
    }

    void GameOver()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f; 
    }

    public void RestartGame()
    {
        Debug.Log("Restart button clicked!");
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    string ColorName(Color c)
    {
        if (c == Color.red) return "Red";
        if (c == Color.green) return "Green";
        if (c == Color.blue) return "Blue";
        return "Unknown";
    }
}
