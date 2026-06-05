using UnityEngine;

public class GlitchedBush : MonoBehaviour
{
    public GameObject bushes;
    private void OnTriggerEnter2D(Collider2D c)
    {
        if (c.CompareTag("Player"))
        {
            bushes.SetActive(false);
            this.gameObject.SetActive(false);
        }
       

    }
}
