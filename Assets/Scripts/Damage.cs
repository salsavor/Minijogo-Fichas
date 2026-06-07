using UnityEngine;

public class Damage : MonoBehaviour
{

    [SerializeField]
    private AudioSource auch;

    void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.CompareTag("Player"))
        {
            HealthPlayer.life -= 1;
            Player.myAnimation.SetBool("damage", true);
            auch.Play();
        }

    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Player.myAnimation.SetBool("damage", false);
        }
    }

}
