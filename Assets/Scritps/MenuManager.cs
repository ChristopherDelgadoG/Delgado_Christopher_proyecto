using UnityEngine;
using DG.Tweening;

public class MenuManager : MonoBehaviour
{
    // --- REFERENCIAS ---
    public CanvasGroup fader; // Referencia al CanvasGroup del fader, pantalla negra para los fades
    public GameObject mainMenu; // Referencia al GameObject del menú principal
    public GameObject optionsMenu; // Referencia al GameObject del menú de opciones

    void Start()
    {
        // Se ejecuta una sola vez al inicio
        fader.alpha = 1; // Pantalla negra al inicio
        fader.DOFade(0, 1f).OnComplete(() =>
        {
            fader.interactable = false; // Hago que el fader no sea interactuable para que no bloquee los raycasts mientras se hace el fade out
            fader.blocksRaycasts = false; // Hago que el fader no bloquee los raycasts para que se pueda interactuar con el menú mientras se hace el fade out
        }); // Hago el fade out de la pantalla negra al inicio del juego, de negro a transparente
    }

    public void StartGame()
    {
        // Empieza el juego con fade a negro
        fader.interactable = true; // Hago que el fader sea interactuable para que pueda bloquear los raycasts mientras se hace el fade in
        fader.blocksRaycasts = true; // Hago que el fader bloquee los raycasts para que no se pueda interactuar con el menú mientras se hace el fade in
        fader.DOFade(1, 1f).OnComplete(() => {
            UnityEngine.SceneManagement.SceneManager.LoadScene("Level1"); // Cargo la escena del juego
        }); // Hago el fade in de la pantalla negra al iniciar el juego, de transparente a negro
    }

    public void OpenOptionsMenu()
    {
        // Abre el menú de opciones
        mainMenu.SetActive(false); // Desactivo el menú principal
        optionsMenu.SetActive(true); // Activo el menú de opciones
    }

    public void CloseOptionsMenu()
    {
        // Cierra el menú de opciones y vuelve al principal
        optionsMenu.SetActive(false); // Desactivo el menú de opciones
        mainMenu.SetActive(true); // Activo el menú principal
    }

    public void QuitGame()
    {
        // Cierra el juego
        Application.Quit(); // Cierro el juego
    }
}