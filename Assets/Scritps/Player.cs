using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    float horizontalInput;
    public float moveSpeed;
    public float jumpForce;

    Rigidbody2D rb;
    public bool canJump = false;

    public int score = 0;
    public float maxFallDamage = 12f;

    public ScoreHUD scoreHUD;
    public Transform respawnPoint;

    public Key keyObjectScript;
    
    
    public int lives = 3; //Cantidad de vidas del jugador

    // public AudioSource coinSound; //Referencia al AudioSource del sonido de la moneda

    // public Animator animator; //Referencia al Animator del jugador
    public SpriteRenderer spriteRenderer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }


    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");




        if (canJump)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

                canJump = false;

            }
        }

        //Debug.Log("CanJump?: " + canJump); //CanJump?: true    //CanJump?: false

        if (rb.linearVelocity.y < -2)
        {
            canJump = false;
        }

        if (transform.position.y < -5)
        {

            Death();
        }

        // animator.SetFloat("speed", MathF.Abs(rb.linearVelocity.x));
        // animator.SetFloat("verticalSpeed", MathF.Abs(rb.linearVelocity.y));

        if (rb.linearVelocity.x > 0)
        {
            spriteRenderer.flipX = false;
        }
        else if (rb.linearVelocity.x < 0)
        {
            spriteRenderer.flipX = true;
        }

    }
    void FixedUpdate()
    {



        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);


    }


    public void AddScore(int addedScore)
    {
        score += addedScore;
        Debug.Log("SCORE: " + score);
        //coinSound.Play(); //Reproduzco el sonido de la moneda
        scoreHUD.RefreshScore();

    }



    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            canJump = true;


            if (collision.relativeVelocity.y > maxFallDamage)
            {

                Death();
            }




        }

        if (collision.gameObject.CompareTag("Hazard") || collision.gameObject.CompareTag("Enemy")) //Si es un Hazard O es un Enemy
        {

            Death();
        }

    }

    /*
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            //Destroy(collision.gameObject);

            canJump = false;

        }
    }
    */

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // if (collision.gameObject.CompareTag("Spring"))
        // {
        //     rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce * 2.7f);

        // }

        if (collision.gameObject.CompareTag("EnemyHitPoint"))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce * 0.5f);
            AddScore(300);
            Destroy(collision.transform.parent.gameObject);

        }
    }

    public void Death()
    {

        lives--;

        if (lives <= 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        else
        {
            transform.position = respawnPoint.position;
            rb.linearVelocity = Vector2.zero;
            

            if (keyObjectScript.getKeyIsTake())
            {
                keyObjectScript.ResetKey();
            }


        }
        scoreHUD.RefreshLife();
    }




}
