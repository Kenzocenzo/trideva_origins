using UnityEngine;

public class MagicScreen : MonoBehaviour
{
    public GameObject black;
    public GameObject icon;
    public GameObject text;

    private bool playerInRange = false;


    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            Put();
        }
    }

    void Put()
    {
       
            black.SetActive(true);
            icon.SetActive(false);
            text.SetActive(false);
       

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
 
            playerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
          
            playerInRange = false;
        }
    }
}
