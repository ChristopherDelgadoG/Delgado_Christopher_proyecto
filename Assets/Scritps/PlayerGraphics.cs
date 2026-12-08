using UnityEngine;

public class PlayerGraphics : MonoBehaviour
{
    // --- REFERENCIAS ---
    SpriteRenderer sr; // Dibuja el sprite, sirve para voltearlo y cambiarlo
    Player playerScript; // Script del jugador, para saber si está en tierra o en el aire

    // --- SPRITES ---
    public Sprite spriteIdleAsset; // Sprite cuando está en tierra
    public Sprite spriteJumpAsset; // Sprite cuando está en el aire

    void Start()
    {
        // Se ejecuta una sola vez al inicio
        sr = GetComponent<SpriteRenderer>(); // Busca y guarda el SpriteRenderer de este mismo objeto
        playerScript = GetComponent<Player>(); // Busca y guarda el script Player de este mismo objeto
    }

    void Update()
    {
        // Se ejecuta en cada frame, para voltear y cambiar el sprite

        float horizontalInput = Input.GetAxis("Horizontal"); // Lee teclas A/D o flechas, movimiento horizontal

        // --- VOLTEAR SPRITE ---
        if (horizontalInput > 0) // Derecha
        {
            sr.flipX = false; // Mira a la derecha, sprite normal
        }
        else if (horizontalInput < 0) // Izquierda
        {
            sr.flipX = true; // Voltea el sprite para mirar a la izquierda
        }

        // --- CAMBIAR SPRITE SEGÚN SI ESTÁ EN TIERRA O EN EL AIRE ---
        if (playerScript.canJump) // Está en tierra
        {
            sr.sprite = spriteIdleAsset; // Usa el sprite de tierra
        }
        else // Está en el aire
        {
            sr.sprite = spriteJumpAsset; // Usa el sprite de salto
        }
    }
}
