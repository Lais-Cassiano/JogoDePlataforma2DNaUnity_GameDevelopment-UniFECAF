
using UnityEngine;

public class Spikes : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Player player = collision.GetComponent<Player>();

            if (player != null && player.canTakeDamage)
            {
                GameManager.TakeDamage();
                player.PlayDamageSound();
                player.StartCoroutine(player.DamageAnimation());
                player.canTakeDamage = false;
                player.ResetDamageTimer();
            }
        }
    }
}
