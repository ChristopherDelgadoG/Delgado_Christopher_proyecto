using UnityEngine;
using UnityEngine.SceneManagement;

public class Door : MonoBehaviour
{
    public Sprite closedDoorSpriteAsset;
    public Sprite openedDoorSpriteAsset;

    SpriteRenderer sr;

    bool isOpened = false;
    public string nextLevel;

    public ScoreHUD scoreHUD; //Referencia al ScoreHUD para actualizar el puntaje en pantalla

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.sprite = closedDoorSpriteAsset;
        isOpened = false;
    }

    public void OpenDoor()
    {
        sr.sprite = openedDoorSpriteAsset;
        isOpened = true;
    }
    public void CloseDoor()
    {
        sr.sprite = closedDoorSpriteAsset;
        isOpened = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            if(isOpened)
            {
                // collision.gameObject.transform.localScale = new Vector3(5, 5, 5);
                SceneManager.LoadScene(nextLevel);
                Debug.Log("Next level");
                
                
                // scoreHUD.ShowWinScreen(); //Muestro la pantalla de victoria
                // Destroy(this.gameObject);
            }
            else
            {
                Debug.Log("FALTA LA LLAVE!");
            }

        }
    }
    
}
