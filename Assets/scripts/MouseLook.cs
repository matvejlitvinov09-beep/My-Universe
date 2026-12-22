using UnityEngine;
using UnityEngine.InputSystem;

public class MouseLook : MonoBehaviour
{
    public float mouseSensitivity = 15f;
    public Transform playerBody;

    private float xRotation = 0f;

    void Start()
    {
        // Прячем и блокируем курсор по центру экрана
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Mouse.current == null) return;

        // Считываем смещение мыши
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        // Защита от самопроизвольного дрифта (если мышь не двигается)
        if (mouseDelta.sqrMagnitude < 0.001f) return;

        float mouseX = mouseDelta.x * mouseSensitivity * Time.deltaTime;
        float mouseY = mouseDelta.y * mouseSensitivity * Time.deltaTime;

        // Вращение камеры вверх/вниз
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -85f, 85f);
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Поворот тела игрока влево/вправо
        if (playerBody != null)
        {
            playerBody.Rotate(Vector3.up * mouseX);
        }
    }
}