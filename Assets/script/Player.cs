using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("*** 移動値の設定 ***")]
    private Vector3 inputMoveVelocity;

    [Header("** Shot Settings **")]
    public Transform shotPoint;
    public GameObject bulletPrefab;

    [Header("*** 回転軸の設定 ***")]
    public GameObject lookAxis;
    public GameObject gyroAxis;

    private Vector3 lookAngles;
    private float gyroAngle;

    void Start()
    {

    }

    void Update()
    {
        // 回転処理
        lookAngles.x += inputMoveVelocity.y;
        lookAngles.y += inputMoveVelocity.x;

        // 回転制限
        lookAngles.x = Mathf.Clamp(lookAngles.x, -15, 15);
        lookAngles.y = Mathf.Clamp(lookAngles.y, -15, 15);
        gyroAngle = Mathf.Clamp(gyroAngle, -15, 15);

        // 回転適用
        lookAxis.transform.eulerAngles = lookAngles;
        gyroAxis.transform.eulerAngles = new Vector3(0, 0, gyroAngle);

        lookAngles = Vector3.Lerp(lookAngles, Vector3.zero, Time.deltaTime);
        gyroAngle = Mathf.Lerp(gyroAngle, 0, Time.deltaTime * 3);
    }

    public void OnMove(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();

        Vector3 move = new Vector3(
            input.x,
            input.y,
            0);

        // 入力保存
        inputMoveVelocity = move;

        // 移動
        transform.Translate(move * Time.deltaTime * 100f);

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