
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static int score;
    public static int lives = 3;

    public Image heart1;
    public Image heart2;
    public Image heart3;

    public Sprite fullHeart;
    public Sprite emptyHeart;

    public GameObject gameOverPanel;
    public TextMeshProUGUI scoreText;

    private AudioSource gameOverSound;

    private bool gameOver = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateHearts();
        UpdateScore();
        gameOverSound = GameObject.Find("GameOverSound").GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateHearts();
        UpdateScore();
        CheckGameOver();
    }

    // Atualiza os corações conforme as vidas restantes
    void UpdateHearts()
    {
        heart1.sprite = lives >= 1 ? fullHeart : emptyHeart;
        heart2.sprite = lives >= 2 ? fullHeart : emptyHeart;
        heart3.sprite = lives >= 3 ? fullHeart : emptyHeart;
    }

    // Atualiza a pontuação
    void UpdateScore()
    {
        scoreText.text = score.ToString();
    }

    // Verifica se o jogador perdeu todas as vidas
    void CheckGameOver()
    {
        if (lives <= 0 && !gameOver)
        {
            gameOver = true;
            gameOverSound.Play();
            gameOverPanel.SetActive(true);
            Time.timeScale = 0;
        }
    }

    // Reduz uma vida quando o jogador recebe dano
    public static void TakeDamage()
    {
        if (lives > 0)
        {
            lives--;
            Debug.Log("Vidas restantes: " + lives);
        }
    }

    // Reinicia a fase e recupera as vidas
    public void RestartGame()
    {
        Time.timeScale = 1;
        lives = 3;
        score = 0;
        gameOver = false;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
