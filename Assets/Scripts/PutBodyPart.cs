using UnityEngine;
using UnityEngine.Events;

public class PutBodyPart : MonoBehaviour
{
    public GameObject orb;
    private bool isPutted = false;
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
        if (!isPutted)
        {
            GetComponent<SpriteRenderer>().enabled = true;
            Level6Manager.Instance.onBodyPut();
            orb.SetActive(false);
            isPutted = true;
        }

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            orb.transform.localScale += Vector3.one * 0.15f;
            playerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            orb.transform.localScale -= Vector3.one * 0.15f;
            playerInRange = false;
        }
    }
}
