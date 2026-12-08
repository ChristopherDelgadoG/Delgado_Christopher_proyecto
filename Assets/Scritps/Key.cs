using UnityEngine;

public class Key : MonoBehaviour
{
    // --- REFERENCIAS ---
    public Door doorObjectScript; // Puerta de arriba, se abre al recoger la llave
    public Door doorObjectScriptDown; // Puerta de abajo, se abre al recoger la llave
    public ScoreHUD scoreHUD; // Referencia al ScoreHUD para actualizar el puntaje en pantalla
    public GameObject planet03; // Objeto Planeta que aparece al recoger la llave
    public Animator animator; // Referencia al Animator del jugador, para cambiar al idle con planeta

    // --- ESTADO DE LA LLAVE ---
    public bool keyIsTake = false; // Verdadero si la llave ya fue recogida, falso si todavía está en el mapa

    public bool getKeyIsTake()
    {
        // Devuelve si la llave ya fue recogida o no
        return keyIsTake;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Se ejecuta al pasar por el trigger de la llave

        if (collision.gameObject.CompareTag("Player")) // Si quien la tocó es el jugador
        {
            doorObjectScript.OpenDoor(); // Abre la puerta de arriba
            doorObjectScriptDown.OpenDoor(); // Abre la puerta de abajo
            scoreHUD.ShowKeyHUD(); // Muestro el HUD de la llave
            this.gameObject.SetActive(false); // Oculta la llave del mapa
            keyIsTake = true; // Marca la llave como recogida
            planet03.SetActive(true); // Muestra el planeta
            animator.SetBool("isPlanet", true); // Cambia al idle con planeta en el Animator
        }
    }

    public void ResetKey()
    {
        // Devuelve la llave a su lugar, se usa cuando el jugador muere
        doorObjectScript.CloseDoor(); // Cierra la puerta de arriba
        doorObjectScriptDown.CloseDoor(); // Cierra la puerta de abajo
        scoreHUD.HideKeyHUD(); // Oculto el HUD de la llave
        this.gameObject.SetActive(true); // Muestra la llave de nuevo en el mapa
        keyIsTake = false; // Marca la llave como no recogida
    }
}