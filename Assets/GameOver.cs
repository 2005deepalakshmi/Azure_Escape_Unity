using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    public AudioSource gameOverSound;
    public AudioSource backgroundMusic;
    public GameObject gameOverScreen;
    public TextMeshProUGUI secondsSurvivedUI;

    bool gameOver;

    void Start()
    {
        FindObjectOfType<PlayerMovement>().OnPlayerDeath += OnGameOver;
    }

    void Update()
    {
        if (!gameOver) return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            SceneManager.LoadScene(0);
        }

#if UNITY_ANDROID || UNITY_IOS || UNITY_WEBGL
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            SceneManager.LoadScene(0);
        }
#endif
    }

    void OnGameOver()
    {
        gameOverScreen.SetActive(true);

        int secondsSurvived = Mathf.RoundToInt(Time.timeSinceLevelLoad);
        secondsSurvivedUI.text = "Score: " + secondsSurvived.ToString();

        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        if (secondsSurvived > highScore)
        {
            PlayerPrefs.SetInt("HighScore", secondsSurvived);
            PlayerPrefs.Save();
            secondsSurvivedUI.text += "\nNew High Score!";
        }
        else
        {
            secondsSurvivedUI.text += "\nHigh Score: " + highScore.ToString();
        }

        gameOver = true;

        if (backgroundMusic != null)
        {
            backgroundMusic.Stop();
        }

        if (gameOverSound != null)
        {
            gameOverSound.Play();
        }
    }
}
