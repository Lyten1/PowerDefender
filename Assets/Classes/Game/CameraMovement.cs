using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    private Vector3 CameraPosition;

    [Header("Camera Settings")]
    public float moveSpeed = 14f;
    public float shiftModeSpeed = 25f; 

    private float minX = 25f;
    private float maxX = 50f;
    private float minZ = -8f;
    private float maxZ = 40f;
    

    void Start()
    {
        CameraPosition = this.transform.position;
    }

    void Update()
    {    
        // Визначаємо швидкість (звичайна або при натисканні LeftShift)
        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? shiftModeSpeed : moveSpeed;

        float moveX = Input.GetAxis("Horizontal") * currentSpeed * Time.deltaTime;
        float moveZ = Input.GetAxis("Vertical") * currentSpeed * Time.deltaTime;

        // Видаляємо нахил осі руху
        Vector3 right = transform.right;
        right.y = 0; // Видаляємо нахил, щоб X рухався горизонтально
        right.Normalize();

        Vector3 forward = transform.forward;
        forward.y = 0; // Видаляємо нахил, щоб Z рухався горизонтально
        forward.Normalize();

       // Обчислюємо нову позицію камери
        Vector3 newPosition = transform.position + right * moveX + forward * moveZ;

        // Обмежуємо координати камери в межах мінімуму та максимуму
        newPosition.x = Mathf.Clamp(newPosition.x, minX, maxX);
        newPosition.z = Mathf.Clamp(newPosition.z, minZ, maxZ);

        // Застосовуємо обмежену позицію до камери
        transform.position = newPosition;
    }
}
