using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("** Shot Settings **")]
    public Transform shotPoint;
    public GameObject bulletPrefab;
    
    void Start()
    {

    }

    void Update()
    {
        
    }

    public void OnMove(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();

        Vector3 move = new Vector3(
            input.x,
            input.y,
            0);

        transform.Translate(move);

        // 移動制限
        Vector3 pos = transform.position;

        pos.x = Mathf.Clamp(pos.x, -9f, 9f);
        pos.y = Mathf.Clamp(pos.y, -4f, 6f);

        transform.position = pos;
    }

    public void OnAttack(InputValue value)
    {
        Instantiate(
            bulletPrefab,
            shotPoint.position,
            Quaternion.identity);
    }
}