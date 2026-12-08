using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    // --- MOVIMIENTO ---
    float horizontalInput; // Entrada del jugador: -1 izquierda, 1 derecha, 0 quieto
    public float moveSpeed; // Velocidad de movimiento, se ajusta desde el Inspector
    public float jumpForce; // Fuerza del salto, se ajusta desde el Inspector

    // --- FÍSICA Y SALTO ---
    Rigidbody2D rb; // Cuerpo físico del jugador, controla velocidad y colisiones
    public bool canJump = false; // Verdadero si puede saltar, falso si está en el aire

    // --- PUNTAJE Y DAÑO ---
    public int score = 0; // Puntaje total del jugador
    public float maxFallDamage = 12f; // Velocidad máxima de caída sin morir

    // --- REFERENCIAS A OTROS OBJETOS ---
    public ScoreHUD scoreHUD; // Referencia al HUD para mostrar puntaje y vidas
    public Transform respawnPoint; // Punto donde reaparece al morir
    public Key keyObjectScript; // Script de la llave que el jugador puede recoger
    public GameObject planet03; // Objeto Planeta que aparece al recoger la llave

    // --- VIDAS ---
    public int lives = 3; // Cantidad de vidas del jugador

    // --- AUDIO ---
    public AudioSource audioSource; // Controlador de audio que reproduce los sonidos
    public AudioClip coinClip; // Sonido al recoger moneda / ganar puntos
    public AudioClip jumpClip; // Sonido al saltar

    // --- ANIMACIÓN Y SPRITE ---
    public Animator animator; // Referencia al Animator del jugador
    public SpriteRenderer spriteRenderer; // Dibuja el sprite, sirve para voltearlo

    void Start()
    {
        // Se ejecuta una sola vez al inicio
        rb = GetComponent<Rigidbody2D>(); // Busca y guarda el Rigidbody2D de este mismo objeto
    }

    void Update()
    {
        // Se ejecuta en cada frame, para entrada y animación

        horizontalInput = Input.GetAxis("Horizontal"); // Lee teclas A/D o flechas, movimiento horizontal

        // --- SALTO ---
        if (canJump) // Solo puede saltar si está en el suelo
        {
            if (Input.GetKeyDown(KeyCode.Space)) // Si presiona Espacio en este frame
            {
                // Cambia la velocidad vertical para saltar, mantiene la horizontal
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                audioSource.PlayOneShot(jumpClip); // Reproduce el sonido de salto

                canJump = false; // Ya no puede saltar hasta tocar suelo otra vez
            }
        }

        // Si está cayendo rápido, no puede saltar
        if (rb.linearVelocity.y < -2)
        {
            canJump = false;
        }

        // Si cae fuera del mapa, muere
        if (transform.position.y < -5)
        {
            Death();
        }

        // --- ANIMACIÓN ---
        // Pasa la velocidad al Animator para elegir entre Idle, Walk y Jump
        animator.SetFloat("speed", MathF.Abs(rb.linearVelocity.x)); // Velocidad horizontal, sin signo
       animator.SetFloat("verticalSpeed", MathF.Abs(rb.linearVelocity.y)); // Velocidad vertical, sin signo

        // --- VOLTEAR SPRITE ---
        if (rb.linearVelocity.x > 0) // Si se mueve a la derecha
        {
            spriteRenderer.flipX = false; // Mira a la derecha, sprite normal
        }
        else if (rb.linearVelocity.x < 0) // Si se mueve a la izquierda
        {
            spriteRenderer.flipX = true; // Voltea el sprite para mirar a la izquierda
         }
    }

    void FixedUpdate()
    {
        // Se ejecuta a ritmo fijo, para la física
        // Mueve al jugador en horizontal, mantiene la velocidad vertical actual
        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
    }

    public void AddScore(int addedScore)
    {
        // Suma puntos al puntaje total
        score += addedScore;
        Debug.Log("SCORE: " + score); // Muestra el puntaje en la consola
        audioSource.PlayOneShot(coinClip); // Reproduce el sonido de la moneda
        scoreHUD.RefreshScore(); // Actualiza el puntaje en pantalla
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Se ejecuta al chocar con algo sólido

        if (collision.gameObject.CompareTag("Ground")) // Si chocó con el suelo
        {
            canJump = true; // Ya puede saltar otra vez

            // Si cayó muy fuerte, muere por daño de caída
            if (collision.relativeVelocity.y > maxFallDamage)
            {
                Death();
            }
        }

        // Si es un Hazard O es un Enemy
        if (collision.gameObject.CompareTag("Hazard") || collision.gameObject.CompareTag("Enemy"))
        {
            Death(); // Muere al tocar peligro o enemigo
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Se ejecuta al pasar por un trigger, sin chocar

        if (collision.gameObject.CompareTag("EnemyHitPoint")) // Si pisó el punto débil del enemigo
        {
            // Rebota un poco, con la mitad de la fuerza de salto
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce * 0.5f);
            AddScore(300); // Gana 300 puntos por derrotar al enemigo
            Destroy(collision.transform.parent.gameObject); // Destruye al enemigo completo
        }
    }

    public void Death()
    {
        // Se ejecuta cuando el jugador muere
        lives--; // Quita una vida

        if (lives <= 0) // Si ya no quedan vidas
        {
            // Reinicia la escena completa
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        else // Si todavía tiene vidas
        {
            // Vuelve al punto de respawn
            transform.position = respawnPoint.position;
            rb.linearVelocity = Vector2.zero; // Detiene todo movimiento

            // Si tenía la llave, la devuelve a su lugar
            if (keyObjectScript.getKeyIsTake())
            {
                keyObjectScript.ResetKey(); // Resetea la llave
                planet03.SetActive(false); // Oculta el planeta
                animator.SetBool("isPlanet", false); // Vuelve al idle normal, sin planeta
            }
        }

        scoreHUD.RefreshLife(); // Actualiza las vidas en pantalla
    }
}