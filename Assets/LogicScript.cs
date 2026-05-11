using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LogicScript : MonoBehaviour
{
    public int playerScore;
    public Text scoreText;

    public int coinScore;
    public Text coinText;

    public GameObject gameOverScreen;
    public GameObject winScreen;

    public Text finalScoreText;

    // TIMER
    public float gameTime = 60f;
    public Text timerText;

    // POWER SYSTEM
    public Slider powerBar;
    public float playerPower = 100f;

    // SHIELD
    public bool shieldActive = false;
    public Text shieldText;

    private bool gameEnded = false;

    void Update()
    {
        if (gameEnded) return;

        gameTime -= Time.deltaTime;

        timerText.text = "Time: " + Mathf.Ceil(gameTime).ToString();

        if (gameTime <= 0)
        {
            WinGame();
        }

        powerBar.value = playerPower;

        if (shieldActive)
        {
            shieldText.text = "SHIELD ACTIVE";
        }
        else
        {
            shieldText.text = "";
        }
    }


    public void addScore(int scoreToAdd)
    {
        playerScore += scoreToAdd;
        scoreText.text = "Score: " + playerScore;    }

    public void addCoin()
    {
        coinScore++;

        coinText.text = "Coins: " + coinScore;
        // تفعيل الدرع عند 10 عملات
        if (coinScore >= 10 && !shieldActive)
        {
            ActivateShield();
        }
    }

    void ActivateShield()
{
    shieldActive = true;

    shieldText.text = "SHIELD ACTIVE";

    Invoke("DisableShield", 10f);
}

    void DisableShield()
{
    shieldActive = false;

    shieldText.text = "";
}

    public void DamagePlayer()
{
    if (shieldActive)
    {
        return;
    }

    playerPower -= 5f;

    powerBar.value = playerPower;

    if (playerPower <= 0)
    {
        gameOver();
    }
}

    public void restartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void gameOver()
    {
        if (gameEnded) return;

        gameEnded = true;

        gameOverScreen.SetActive(true);

        Time.timeScale = 0;
    }

    void WinGame()
    {
        gameEnded = true;

        winScreen.SetActive(true);

        finalScoreText.text =
            "Pipes: " + playerScore +
            "\nCoins: " + coinScore;

        Time.timeScale = 0;
    }
}