using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("UI элементы")]
    public TextMeshProUGUI trumptusText;
    public GameObject winPanel;

    [Header("Настройки квеста")]
    public int totalPieces = 3; // Сколько деталей нужно собрать
    private int collectedPieces = 0;
    private bool isGameWon = false;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        UpdateUI();
        if (winPanel != null) winPanel.SetActive(false);
    }

    void Update()
    {
        // Перезапуск уровня на клавишу R после победы
        if (isGameWon && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void AddPiece()
    {
        collectedPieces++;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (trumptusText != null)
        {
            trumptusText.text = $"Трубатус: {collectedPieces} / {totalPieces}";
        }
    }

    // Метод проверки победы
    public void TryWin()
    {
        if (collectedPieces >= totalPieces)
        {
            isGameWon = true;
            if (winPanel != null)
            {
                winPanel.SetActive(true);
            }
            Debug.Log("🎉 Победа! Все детали Трубатуса собраны!");
        }
        else
        {
            Debug.Log($"Собрано {collectedPieces} из {totalPieces} деталей. Найдите остальные!");
        }
    }
}