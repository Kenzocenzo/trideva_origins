using UnityEngine;

public class MichaelSort : MonoBehaviour
{
    [Header("Settings")]
    public int newOrderInLayer = 2138;
    public GameObject michael;
    private SpriteRenderer spriteRenderer;
    private int originalOrder;

    private void Awake()
    {
        spriteRenderer = michael.GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        // zapamiêtujemy oryginalny order
        originalOrder = spriteRenderer.sortingOrder;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            spriteRenderer.sortingOrder = newOrderInLayer;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            spriteRenderer.sortingOrder = originalOrder;
        }
    }
}
