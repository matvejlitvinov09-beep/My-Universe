using UnityEngine;

public class SmoothFollowCamera : MonoBehaviour
{
    [Header("Цель слежения")]
    public Transform target;

    [Header("Позиция за спиной")]
    public float distance = 6.0f; // Расстояние сзади
    public float height = 3.5f;   // Высота над кубиком

    [Header("Плавность")]
    public float followSpeed = 6f;   // Скорость движения за игроком
    public float rotateSpeed = 4f;   // Скорость поворота за спину

    void LateUpdate()
    {
        if (target == null) return;

        // 1. Считаем точку за спиной с учетом поворота кубика
        Vector3 backDirection = -target.forward;
        Vector3 targetPos = target.position + backDirection * distance + Vector3.up * height;

        // 2. Плавно подтягиваем позицию камеры
        transform.position = Vector3.Lerp(transform.position, targetPos, followSpeed * Time.deltaTime);

        // 3. Плавно разворачиваем камеру лицом к кубику
        Vector3 lookDirection = (target.position + Vector3.up * 1.0f) - transform.position;
        if (lookDirection != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(lookDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotateSpeed * Time.deltaTime);
        }
    }
}