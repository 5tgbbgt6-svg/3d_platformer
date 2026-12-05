using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Настройки движения")]
    public float speed = 5f;
    public float jumpHeight = 2f;
    public float gravity = -9.81f;
    public int maxJumps = 2;

    [Header("Настройки мыши")]
    public float mouseSensitivity = 100f;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;
    private int jumpsLeft;
    private float xRotation = 1f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        jumpsLeft = maxJumps;
    }

    void Update()
    {
        // Поворот персонажа за мышью
        if (Input.GetButton("Fire2"))
        {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        xRotation -= mouseX;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        transform.Rotate(Vector3.up * mouseX);
            
        }

        // Проверка, стоит ли персонаж на земле и сброс прыжков
        isGrounded = controller.isGrounded;
        if (isGrounded)
        {
            jumpsLeft = maxJumps;
            if (velocity.y < 0)
            {
                velocity.y = -2f;
            }
        }

        // Получение ввода игрока (ходьба)
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        controller.Move(move * speed * Time.deltaTime);

        // Двойной прыжок
        if (Input.GetButtonDown("Jump") && jumpsLeft > 0)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            jumpsLeft--;
        }

        // Применение гравитации
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}
