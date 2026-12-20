using UnityEngine;
using TMPro;

public class LevelCompleteTrigger : MonoBehaviour
{
    public TextMeshProUGUI completeText;
    public GameObject completePanel; // Tùy chọn: nếu anh có Panel/khung chữ Complete riêng thì kéo vào đây

    private bool isCompleted;

    private void Start()
    {
        if (completeText != null)
        {
            completeText.gameObject.SetActive(false);
        }

        if (completePanel != null)
        {
            completePanel.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isCompleted)
            return;

        if (collision.CompareTag("Player"))
        {
            isCompleted = true;
            ShowComplete();
        }
    }

    void ShowComplete()
    {
        if (completePanel != null)
        {
            completePanel.SetActive(true);
        }

        if (completeText != null)
        {
            completeText.text = "Complete";
            completeText.gameObject.SetActive(true);
        }
    }
}