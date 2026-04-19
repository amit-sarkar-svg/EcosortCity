using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public GameObject gameOverPanel;
    public GameObject winPanel;
    public TextMeshProUGUI gameOverText;
    public TextMeshProUGUI winText;

    private bool gameEnded = false;

    void Update()
    {
        if (gameEnded) return;

        if (GameManager.Instance.pollution >= 100f)
        {
            gameEnded = true;
            gameOverPanel.SetActive(true);
            gameOverText.text = "GAME OVER!\nCity is too polluted!\nPollution: 100%";
            Time.timeScale = 0f;
        }

        if (GameManager.Instance.money >= 5000f)
        {
            gameEnded = true;
            winPanel.SetActive(true);
            winText.text = "YOU WIN!\nCity is Clean!\nMoney Earned: $" + 
                Mathf.RoundToInt(GameManager.Instance.money);
            Time.timeScale = 0f;
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}