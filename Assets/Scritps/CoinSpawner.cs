using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    // --- REFERENCIAS ---
    public GameObject coinPrefab; // Moneda a spawnear, el prefab que se va a copiar
    public Transform[] spawnPoints; // Puntos de spawn de la moneda, lista de posiciones donde aparecen

    void Start()
    {
        // Se ejecuta una sola vez al inicio
        foreach (Transform t in spawnPoints) // Recorre todos los puntos de spawn, uno por uno
        {
            // Crea una moneda en la posición del punto, sin rotación
            Instantiate(coinPrefab, t.position, Quaternion.identity);
        }
    }
}