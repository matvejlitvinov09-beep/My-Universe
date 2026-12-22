using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private bool isActivated = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isActivated)
        {
            Player player = other.GetComponent<Player>();
            if (player != null)
            {
                // Запоминаем позицию этой платформы
                player.SetCheckpoint(transform.position);
                isActivated = true;

                // Меняем цвет на зеленый при активации (если есть Renderer)
                Renderer rend = GetComponent<Renderer>();
                if (rend != null)
                {
                    rend.material.color = new Color(0.2f, 1f, 0.2f); // Светло-зеленый
                }
            }
        }
    }
}