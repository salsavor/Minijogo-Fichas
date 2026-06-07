using UnityEngine;

public class Respawn : MonoBehaviour
{

    public Player player;

    [SerializeField]
    private AudioSource collide;

    [SerializeField]
    private Transform respawnPoint;

    void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.CompareTag("Player"))
        {
            HealthPlayer.life -= 1;
            player.transform.position = respawnPoint.transform.position;
            player.playerigidbody2D.linearVelocity = new Vector2(0, 0);
            collide.Play();
        }
    }

}
