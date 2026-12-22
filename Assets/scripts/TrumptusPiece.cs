using UnityEngine;

public class TrumptusPiece : MonoBehaviour
{
    [Header("Настройки вращения")]
    public float rotateSpeed = 90f;

    void Update()
    {
    
        transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
      
        Debug.Log("Коснулся объект: " + other.gameObject.name + " с тегом: " + other.tag);

        if (other.CompareTag("Player"))
        {
            if (GameManager.instance != null)
            {
                GameManager.instance.AddPiece();
            }

            Destroy(gameObject);
        }
    }
}