using UnityEngine;
using UnityEngine.SceneManagement;

public class Coin : MonoBehaviour
{

    [SerializeField]
    private AudioSource treasurePickup;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            ScoreCounter.coinAmount += 1;
            Destroy(gameObject);
            treasurePickup.Play();
            if (ScoreCounter.coinAmount == 4)
            {
                SceneManager.LoadScene("nivel2");
            }
            if (ScoreCounter.coinAmount == 8)
            {
                SceneManager.LoadScene("GameMenu");
            }
        }
    }

}
