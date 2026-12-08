using UnityEngine;
using UnityEngine.SceneManagement;

public class Door : MonoBehaviour
{
    // --- SPRITES DE LA PUERTA ---
    public Sprite closedDoorSpriteAsset; // Sprite cuando la puerta está cerrada
    public Sprite openedDoorSpriteAsset; // Sprite cuando la puerta está abierta

    // --- REFERENCIAS ---
    SpriteRenderer sr; // Dibuja el sprite, sirve para cambiar entre abierta y cerrada
    public ScoreHUD scoreHUD; // Referencia al ScoreHUD para actualizar el puntaje en pantalla

    // --- ESTADO DE LA PUERTA ---
    bool isOpened = false; // Verdadero si la puerta está abierta, falso si está cerrada
    public string nextLevel; // Nombre de la siguiente escena a cargar, por ahora no se usa

    void Start()
    {
        // Se ejecuta una sola vez al inicio
        sr = GetComponent<SpriteRenderer>(); // Busca y guarda el SpriteRenderer de este mismo objeto
        sr.sprite = closedDoorSpriteAsset; // Empieza con la puerta cerrada
        isOpened = false; // Marca la puerta como cerrada
    }

    public void OpenDoor()
    {
        // Abre la puerta, lo llama el script de la llave
        sr.sprite = openedDoorSpriteAsset; // Cambia al sprite de puerta abierta
        isOpened = true; // Marca la puerta como abierta
    }

    public void CloseDoor()
    {
        // Cierra la puerta, lo llama el script de la llave al resetear
        sr.sprite = closedDoorSpriteAsset; // Cambia al sprite de puerta cerrada
        isOpened = false; // Marca la puerta como cerrada
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Se ejecuta al pasar por el trigger de la puerta

        if (collision.gameObject.CompareTag("Player")) // Si quien la tocó es el jugador
        {
            if (isOpened) // Si la puerta está abierta
            {
                Debug.Log("Next level"); // Muestra en consola que se puede pasar al siguiente nivel

                scoreHUD.ShowWinScreen(); // Muestro la pantalla de victoria
                
            }
            else // Si la puerta está cerrada
            {
                Debug.Log("FALTA LA LLAVE!"); // Muestra en consola que falta la llave
            }
        }
    }
}