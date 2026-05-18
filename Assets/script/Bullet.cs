using UnityEngine;

public class Bullet : MonoBehaviour
{
    void Update()
    {
        float zSpeed = 5 * Time.deltaTime;
        transform.Translate(0, 0, zSpeed);
    }

    void Start()
    {
        Destroy(gameObject, 3f);
    }
}