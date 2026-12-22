using UnityEngine;

public class Lava : MonoBehaviour
{
    public Vector3 respawnPosition = new Vector3(0f, 2.5f, -6f);

    private void OnTriggerEnter(Collider other)
    {
        // Проверяем тег или наличие скрипта Player
        if (other.CompareTag("Player") || other.GetComponent<Player>() != null)
        {
            Rigidbody rb = other.GetComponent<Rigidbody>();
            if (rb != null)
            {
                // Сбрасываем все скорости и импульсы
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;

                // Физически корректный телепорт Rigidbody
                rb.position = respawnPosition;
            }

            other.transform.position = respawnPosition;
        }
    }
}