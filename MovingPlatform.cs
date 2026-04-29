// === HAREKETLİ PLATFORM ===

using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public Transform A;
    public Transform B;
    public float speed = 2f;

    private Vector3 target;

    void Start()
    {
        target = B.position;
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, A.position) < 0.1f)
            target = B.position;

        if (Vector3.Distance(transform.position, B.position) < 0.1f)
            target = A.position;
    }
}