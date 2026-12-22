using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MovingPlatform : MonoBehaviour
{
    public Vector3 moveDirection = new Vector3(4f, 0f, 0f); // Куда и насколько летит платформа
    public float speed = 2f;                                // Скорость полёта

    private Rigidbody rb;
    private Vector3 startPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // Включаем кинематику, чтобы платформа не падала от гравитации
        rb.isKinematic = true;
        startPosition = transform.position;
    }

    void FixedUpdate()
    {
        // Плавное физическое перемещение платформы
        float factor = (Mathf.Sin(Time.time * speed) + 1f) / 2f;
        Vector3 targetPosition = Vector3.Lerp(startPosition, startPosition + moveDirection, factor);

        // Двигаем именно через физику, чтобы не выталкивать куб
        rb.MovePosition(targetPosition);
    }
}