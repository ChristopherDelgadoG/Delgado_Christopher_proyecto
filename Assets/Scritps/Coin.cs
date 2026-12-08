using UnityEngine;

public class Coin : MonoBehaviour
{
    // --- ROTACIÓN ---
    public float rotationYSpeed = 1; // Velocidad de rotación en el eje Y, se ajusta desde el Inspector

    void Start()
    {
        // Se ejecuta una sola vez al inicio
        // Por ahora no hace nada, la moneda solo gira
    }

    void Update()
    {
        // Se ejecuta en cada frame, hace girar la moneda
        // Gira en el eje Y según la velocidad, Time.deltaTime hace que gire parejo en cualquier PC
        transform.Rotate(0, rotationYSpeed * Time.deltaTime, 0);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Se ejecuta al pasar por el trigger de la moneda

        if (collision.gameObject.CompareTag("Player")) // Si quien la tocó es el jugador
        {
            // Busca el script Player del jugador y le suma 100 puntos
            collision.gameObject.GetComponent<Player>().AddScore(100);
            Destroy(this.gameObject); // Destruye la moneda, ya fue recogida
        }
    }
}