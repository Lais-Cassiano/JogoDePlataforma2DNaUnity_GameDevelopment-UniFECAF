
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed;
    public float distance;
    public SpriteRenderer sprite;

    private Vector2 startPosition;
    private bool movingRight = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Guarda a posição inicial do inimigo
        startPosition = transform.position;
    }


    // Update is called once per frame
    void Update()
    {
        // Movimenta o inimigo horizontalmente
        if (movingRight)
        {
            transform.Translate(Vector2.right * speed * Time.deltaTime);
            sprite.flipX = false;
        }
        else
        {
            transform.Translate(Vector2.left * speed * Time.deltaTime);
            sprite.flipX = true;
        }

        // Verifica se chegou ao limite da movimentação
        if (transform.position.x >= startPosition.x + distance)
        {
            movingRight = false;
        }
        else if (transform.position.x <= startPosition.x - distance)
        {
            movingRight = true;
        }
    }
}
