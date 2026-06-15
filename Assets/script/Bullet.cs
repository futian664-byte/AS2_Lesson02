using UnityEngine;

public class Bullet : MonoBehaviour
{
    void Update()
    {
        float speed = 5 * Time.deltaTime;

        transform.Translate(0, 0, speed);
    }

    void Start()
    {
        Destroy(gameObject, 3f);
    }
}