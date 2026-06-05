using UnityEngine;

public class TeleportLoop : MonoBehaviour
{
    public Transform[] points; // 4 punkty wrzucone w Inspectorze
    public float delay = 1f;   // czas miêdzy teleportami

    private int index = 0;
    private float timer;

    void Start()
    {
        if (points.Length > 0)
        {
            transform.position = points[0].position;
        }
    }

    void Update()
    {
        if (points.Length == 0) return;

        timer += Time.deltaTime;

        if (timer >= delay)
        {
            timer = 0f;

            index = (index + 1) % points.Length;
            transform.position = points[index].position;
        }
    }
}