using UnityEngine;

public class FlyingFlower : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 2f;

    private Transform target;

    void Start()
    {
        target = pointB;
    }

    void Update()
    {
        transform.position = Vector2.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        // lepsze sprawdzanie dystansu (bez sqrt + bez drgañ)
        if ((transform.position - target.position).sqrMagnitude < 0.001f)
        {
            target = (target == pointA) ? pointB : pointA;
        }
    }
}
