using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
    public Slider healthSlider; // Tham chiếu đến Slider UI
    public Transform enemyTransform; // Tham chiếu đến transform của kẻ địch
    public Vector3 offset = new Vector3(0, 0.5f, 0); // Điều chỉnh vị trí thanh máu so với kẻ địch

    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main; // Lấy tham chiếu đến camera chính
    }

    void Update()
    {
        // Cập nhật vị trí của thanh máu theo vị trí của kẻ địch
        if (enemyTransform != null && healthSlider != null)
        {
            Vector3 screenPosition = mainCamera.WorldToScreenPoint(enemyTransform.position + offset);
            healthSlider.transform.position = screenPosition;
        }
    }

    // Cập nhật giá trị thanh máu
    public void SetHealth(int currentHealth, int maxHealth)
    {
        if (healthSlider != null && maxHealth > 0) // Đảm bảo maxHealth > 0
        {
            healthSlider.value = (float)currentHealth / maxHealth; // Cập nhật giá trị Slider
            Debug.Log("Health updated: " + healthSlider.value); // Debug giá trị thanh máu
        }
        else
        {
            Debug.LogWarning("Invalid health values: currentHealth=" + currentHealth + ", maxHealth=" + maxHealth);
        }
    }
}