using UnityEngine;
using TMPro;
using DG.Tweening;
using UnityEngine.SceneManagement;
using System.Collections;


public class ScoreHUD : MonoBehaviour
{
    // --- TEXTOS EN PANTALLA ---
    public TextMeshProUGUI scoreText; // Referencia al texto del puntaje
    public Player Player; // Referencia al jugador, para leer su puntaje y vidas
    public TextMeshProUGUI lifeText; // Referencia al texto de vidas

    // --- HUD DE LA LLAVE ---
    public GameObject keyHud; // Icono de la llave en pantalla

    // --- FADER / PANTALLA NEGRA ---
    public CanvasGroup fader; // Pantalla negra al inicio del juego
    public float fadeDuration = 1f; // Duración del fade
    private float currentFadeTime = 0f; // Tiempo actual del fade
    public bool faderActive = true; // Indica si el fader está activo o no

    // --- PANTALLA DE VICTORIA Y CAMBIO DE ESCENA ---
    public CanvasGroup winScreen; // Pantalla de victoria
    public string nextLevel; // Nombre de la siguiente escena a cargar

    void Start()
    {
        // Se ejecuta una sola vez al inicio
        fader.alpha = 1; // Pantalla negra al inicio
        faderActive = false; // Activo el fader al inicio
        currentFadeTime = 1f; // Reinicio el tiempo del fade
        RefreshScore(); // Actualiza el texto del puntaje al inicio
        keyHud.SetActive(false); // Oculta el HUD de la llave al inicio
        RefreshLife(); // Actualiza el texto de vidas al inicio
    }

    public void RefreshLife()
    {
        // Actualiza el texto de vidas en pantalla
        lifeText.text = $"Vidas: {Player.lives}"; // Actualiza el texto de vidas
    }

    void Update()
    {
        // Se ejecuta en cada frame, controla el fade de la pantalla negra

        // Si el tiempo del fade es mayor a 0 y el fader no está activo
        if (currentFadeTime > 0 && faderActive == false)
        {
            currentFadeTime -= Time.deltaTime; // Disminuye el tiempo del fade
            fader.alpha = currentFadeTime / fadeDuration; // Actualiza la opacidad del fader, de negro a transparente
        }

        // Si el tiempo del fade es menor o igual a 0 y el fader está activo
        if (currentFadeTime <= 1 && faderActive == true)
        {
            currentFadeTime += Time.deltaTime; // Aumenta el tiempo del fade
            fader.alpha = currentFadeTime / fadeDuration; // Actualiza la opacidad del fader, de transparente a negro
        }
    }

    public void RefreshScore()
    {
        // Actualiza el texto del puntaje en pantalla
        scoreText.text = $"Puntaje: {Player.score}"; // Actualiza el texto del puntaje
    }

    public void ShowKeyHUD()
    {
        keyHud.SetActive(true); // Muestra el HUD de la llave
    }

    public void HideKeyHUD()
    {
        keyHud.SetActive(false); // Oculta el HUD de la llave
    }

    public void ShowWinScreen()
    {
        // Muestra la pantalla de victoria
        winScreen.DOFade(1, 1f); // Hace el fade in de la pantalla de victoria, de transparente a visible
        winScreen.interactable = true; // Hace que la pantalla de victoria sea interactuable, se pueden pulsar sus botones
        winScreen.blocksRaycasts = true; // Hace que la pantalla de victoria bloquee los raycasts, bloquea los clics de atrás
    }

    public void RestartLevel()
    {
        // Reinicia el nivel con fade a negro
        fader.interactable = true; // Hace que el fader sea interactuable para que pueda bloquear los raycasts mientras se hace el fade in
        fader.blocksRaycasts = true; // Hace que el fader bloquee los raycasts, para que no se pueda hacer clic mientras se hace el fade
        fader.DOFade(1, 1f).OnComplete(() => {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Reinicia la escena actual
        }); // Hace el fade in de la pantalla negra al reiniciar el nivel
    }

    public void BackToMainMenu()
    {
        // Vuelve al menú principal con fade a negro
        fader.interactable = true; // Hace que el fader sea interactuable para que pueda bloquear los raycasts mientras se hace el fade in
        fader.blocksRaycasts = true; // Hace que el fader bloquee los raycasts para que no se pueda interactuar con el menú mientras se hace el fade in
        fader.DOFade(1, 1f).OnComplete(() => {
            SceneManager.LoadScene("Menu"); // Carga la escena del menú principal
        }); // Hago el fade in de la pantalla negra al volver al menú principal
    }

    public void LoadNextLevel()
    {
        // Carga el siguiente nivel con fade a negro
        fader.interactable = true; // Hace que el fader sea interactuable para que pueda bloquear los raycasts mientras se hace el fade in
        fader.blocksRaycasts = true; // Hace que el fader bloquee los raycasts para que no se pueda interactuar con el menú mientras se hace el fade in
        fader.DOFade(1, 1f).OnComplete(() => {
            SceneManager.LoadScene(nextLevel); // Carga la siguiente escena
        }); // Hago el fade in de la pantalla negra al cargar la siguiente escena
    }
}