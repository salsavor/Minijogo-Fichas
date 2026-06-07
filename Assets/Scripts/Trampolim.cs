using UnityEngine;

public class Trampoline : MonoBehaviour
{
    [SerializeField] private float bounceForce = 600f;
    [SerializeField] private AudioSource bounceSound;

    void OnTriggerEnter2D(Collider2D collision)
    {
        Bounce(collision.gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Bounce(collision.gameObject);
    }

    private void Bounce(GameObject playerObject)
    {
        if (playerObject.CompareTag("Player"))
        {
            if (bounceSound != null) bounceSound.Play();
            Rigidbody2D rb = playerObject.GetComponent<Rigidbody2D>();
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * bounceForce);
        }
    }
}