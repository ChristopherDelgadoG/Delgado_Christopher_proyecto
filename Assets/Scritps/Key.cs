using UnityEngine;

public class Key : MonoBehaviour
{
    public Door doorObjectScript;
    public Door doorObjectScriptDown;
    public ScoreHUD scoreHUD; //Referencia al ScoreHUD para actualizar el puntaje en pantalla  
    public bool keyIsTake = false;

    public bool getKeyIsTake()
    {
        return keyIsTake;
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            doorObjectScript.OpenDoor();
            doorObjectScriptDown.OpenDoor();
            scoreHUD.ShowKeyHUD(); //Muestro el HUD de la llave
            this.gameObject.SetActive(false);
            keyIsTake = true;
        }
    }
    public void ResetKey()
    {
        doorObjectScript.CloseDoor();
        doorObjectScriptDown.CloseDoor();
        scoreHUD.HideKeyHUD(); //Muestro el HUD de la llave
        this.gameObject.SetActive(true);
        keyIsTake = false;

    }
}
