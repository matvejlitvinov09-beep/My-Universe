using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Transform target;          // Ссылка на куб Player
    public Vector3 offset = new Vector3(0f, 2f, -4f); // Дистанция: 2 метра вверх, 4 метра назад
    public float followSpeed = 10f;   // Плавность движения
    public float rotationSpeed = 10f; // Плавность поворота

    void LateUpdate()
    {
        if (target == null) return;

        // 1. Вычисляем точку сзади куба с учетом его текущего положения
        Vector3 targetPosition = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, targetPosition, followSpeed * Time.deltaTime);

        // 2. Поворачиваем камеру точно в сторону куба
        Vector3 lookDirection = (target.position + Vector3.up * 0.5f) - transform.position;
        if (lookDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }
}