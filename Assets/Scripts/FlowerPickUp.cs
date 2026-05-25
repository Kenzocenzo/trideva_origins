using UnityEngine;
using UnityEngine.Events;

public class FlowerCollectible : MonoBehaviour
{
    public UnityEvent onCollected;
    public GameObject orb;

    private bool playerInRange = false;

    private void Start()
    {
        orb.SetActive(false);
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            Collect();
        }
    }

    void Collect()
    {
        GameManager.Instance.AddFlowers(1);

        onCollected?.Invoke();

        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            orb.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            orb.SetActive(false);
        }
    }
}