using UnityEngine;

public class Player : MonoBehaviour
{

    public Rigidbody2D playerigidbody2D;

    [SerializeField]
    private AudioSource jumpsound;
    public float movementSpeed, jumPower;
    public bool canDoubleJump;
    public bool grounded;
    public Rigidbody2D playerrigidbody2D;

    public static Animator myAnimation;

    private void Flip(float horizontal)
    {
        if (horizontal > 0)
        {
            Vector3 theScale = transform.localScale;
            theScale.x = 0.5f;
            transform.localScale = theScale;

        }

        else if (horizontal < 0)
        {
            Vector3 theScale = transform.localScale;
            theScale.x = -0.5f;
            transform.localScale = theScale;
        }
    }

    void Start()
    {

        Debug.Log("O Jogo Começou!");
        playerigidbody2D = GetComponent<Rigidbody2D>();
        myAnimation = GetComponent<Animator>();

    }

    void FixedUpdate()
    {
        float horizontal = Input.GetAxis("Horizontal");
        HandleMovement(horizontal);
        Flip(horizontal);
    }

    private void HandleMovement(float horizontal)
    {
        playerigidbody2D.linearVelocity = new Vector2(horizontal * movementSpeed, playerigidbody2D.linearVelocity.y);
        myAnimation.SetFloat("speed", Mathf.Abs(horizontal));

    }


    private void Jump()
    {
        if (Input.GetButtonDown("Jump"))
        {

            if (grounded)
            {
                playerigidbody2D.AddForce(Vector2.up * jumPower);
                canDoubleJump = true;
                jumpsound.Play();
            }
            else if (canDoubleJump)
            {
                playerigidbody2D.AddForce(Vector2.up * jumPower);
                canDoubleJump = false;
                jumpsound.Play();
            }
        }
        if (!grounded)
        {
            myAnimation.SetBool("jump", true);
            Debug.Log("estou no ar");
        }
        else
        {
            myAnimation.SetBool("jump", false);
            Debug.Log("estou no chão");
        }
    }

    void Update()
    {
        Jump();
    }

}
