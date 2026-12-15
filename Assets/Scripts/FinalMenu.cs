using UnityEngine;
using UnityEngine.SceneManagement;

public class FinalMenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void BackToStart()
    {
        Time.timeScale = 1;
        GameManager.lives = 3;
        GameManager.score = 0;

        SceneManager.LoadScene("Level 1");
    }

}
