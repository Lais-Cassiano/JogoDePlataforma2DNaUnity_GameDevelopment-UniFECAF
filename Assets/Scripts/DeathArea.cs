using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathArea : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }


    // Update is called once per frame
    void Update()
    {
        
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            // Reduz uma vida do jogador
            GameManager.TakeDamage();

            if (GameManager.lives > 0)
            {
                // Reinicia a fase caso ainda existam vidas
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
    }

}
