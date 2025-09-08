
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.Tilemaps;  // <-- DÙNG NÀY THAY THẾ

public class Enemies : MonoBehaviour
{
    public Animator animator;
    public Transform player;
    public float walkSpeed = 1.5f;
    public float attackRange = 3f;
    private bool playerInRange = false;
    public Transform detectPoint;
    public float chaseSpeed = 2.5f;
    public float distance;
    public LayerMask detectLayer;
    private bool facingLeft = true;
    public float retrieveDistance = 1f;

    public Transform attackPoint;
    public float attackRadius = 1.75f;
    public LayerMask attackLayer;

    [Header("Attack Cooldown")]
    [SerializeField] private float attackCooldown = 0.5f; // Thời gian cooldown giữa các đòn đánh
    private float lastAttackTime = 0f; // Thời điểm cuối cùng kẻ địch tấn công

    [SerializeField] private int ATK = 2;
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private Transform feetPoint;
    [SerializeField] private GameObject floatingTextPrefab;

    [Header("Health Bar")]
    [SerializeField] private GameObject healthBarPrefab; // Prefab của thanh máu
    public int maxhealth = 3;
    private Slider healthSlider; 
    private int currentHealth;

    [Header("Knockback Settings")]
    [SerializeField] private float knockbackForce = 5f; // Lực đẩy lùi
    [SerializeField] private float knockbackDuration = 0.3f; // Thời gian đẩy lùi
    [SerializeField] private float stunDuration = 0.5f; // Thời gian bất động sau khi bị đẩy

    [Header("Front Obstacle Detection")]
    [SerializeField] private Transform frontCheck; // Điểm kiểm tra phía trước
    [SerializeField] private float frontCheckDistance = 0.5f; // Khoảng cách kiểm tra
    [SerializeField] private LayerMask wallLayer; // Chỉ cần layer cho tường




    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private bool isTakingDamage = false; // Biến kiểm tra kẻ địch có đang bị tấn công không

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();

        currentHealth = maxhealth;

        // Tạo thanh máu từ prefab
        if (healthBarPrefab != null)
        {
            GameObject healthBarInstance = Instantiate(healthBarPrefab, GameObject.Find("Canvas").transform);
            healthSlider = healthBarInstance.GetComponent<Slider>();
            if (healthSlider != null)
            {
                healthSlider.value = (float)currentHealth / maxhealth; // Cập nhật giá trị Slider ban đầu
            }
            else
            {
                Debug.LogError("Slider component not found on healthBarPrefab!");
            }
        }
        else
        {
            Debug.LogError("HealthBar prefab is not assigned!");
        }
        //if (wallCheck == null)
        //{
        //    wallCheck = transform; // Mặc định dùng chính transform của enemy
        //}
        if (frontCheck == null)
        {
            frontCheck = transform;
        }
    }

    void Update()
    {
        // Cập nhật thanh máu
        if (healthSlider != null)
        {
            Vector3 screenPosition = Camera.main.WorldToScreenPoint(transform.position + new Vector3(0, 2f, 0));
            healthSlider.transform.position = screenPosition;
        }

        if (currentHealth <= 0)
        {
            Die();
            FindFirstObjectByType<Sound>().EnemiesDieSound();
            return;
        }

        // Không thực hiện bất kỳ hành động nào nếu đang bị đẩy lùi
        if (isTakingDamage)
        {
            return;
        }

        if (player == null)
        {
            animator.SetBool("PlayerDead", true);
            return;
        }

        if (Vector2.Distance(transform.position, player.position) <= attackRange)
        {
            playerInRange = true;
        }
        else
        {
            playerInRange = false;
        }

        if (playerInRange && !isTakingDamage) // Chỉ di chuyển khi không bị tấn công
        {
            if (transform.position.x < player.position.x && facingLeft)
            {
                transform.eulerAngles = new Vector3(0f, -180f, 0f);
                facingLeft = false;
            }
            else if (transform.position.x > player.position.x && !facingLeft)
            {
                transform.eulerAngles = new Vector3(0f, 0f, 0f);
                facingLeft = true;
            }

            if (Vector2.Distance(transform.position, player.position) > retrieveDistance)
            {
                animator.SetBool("Attack", false);
                transform.position = Vector2.MoveTowards(transform.position, player.position, chaseSpeed * Time.deltaTime);
            }
            else
            {
                // Kiểm tra cooldown trước khi tấn công
                if (Time.time - lastAttackTime >= attackCooldown)
                {
                    animator.SetBool("Attack", true);
                    lastAttackTime = Time.time; // Cập nhật thời điểm tấn công cuối cùng
                }
            }
        }
        else if (!isTakingDamage)
        {
            transform.Translate(Vector2.left * walkSpeed * Time.deltaTime);
            CheckFrontObstacles();
            RaycastHit2D hit = Physics2D.Raycast(detectPoint.position, Vector2.down, distance, detectLayer);
            if (hit == false)
            {
                Flip();
            }
        }
    }


    private void CheckFrontObstacles()
    {
        Vector2 direction = facingLeft ? Vector2.left : Vector2.right;

        // 1. Kiểm tra tường bằng raycast với wallLayer
        RaycastHit2D wallHit = Physics2D.Raycast(
            frontCheck.position,
            direction,
            frontCheckDistance,
            wallLayer);

        if (wallHit.collider != null)
        {
            Flip();
            return;
        }

        // 2. Kiểm tra enemy bằng OverlapCircle và component
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            frontCheck.position,
            frontCheckDistance);

        foreach (var hit in hits)
        {
            // Kiểm tra nếu là enemy khác (có component Enemies và không phải là chính mình)
            if (hit.GetComponent<Enemies>() != null && hit.gameObject != this.gameObject)
            {
                Flip();
                return;
            }
        }
    }


    private void Flip()
    {
        if (facingLeft)
        {
            transform.eulerAngles = new Vector3(0, -180, 0);
            facingLeft = false;
        }
        else
        {
            transform.eulerAngles = new Vector3(0, 0, 0);
            facingLeft = true;
        }
    }
    public void Attack()
    {
        Collider2D collInfo = Physics2D.OverlapCircle(attackPoint.position, attackRadius, attackLayer);
        if (collInfo)
        {
            if (collInfo.GetComponent<Player>() != null)
            {
                collInfo.GetComponent<Player>().PlayerTakeDamage((int)ATK);
            }
        }
    }
    public void EnemyTakeDamage(int damage)
    {
        if (currentHealth <= 0)
        {
            return;
        }

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxhealth);

        // Cập nhật thanh máu
        if (healthSlider != null)
        {
            healthSlider.value = (float)currentHealth / maxhealth;
        }

        ShowDamage(damage);
        StartCoroutine(FlashDamageEffect());
        StartCoroutine(Knockback()); // Kích hoạt hiệu ứng đẩy lùi

        if (currentHealth <= 0)
        {
            Die();
        }
    }
    //public void EnemyTakeDamage(int damage)
    //{
    //    if (currentHealth <= 0)
    //    {
    //        return;
    //    }
    //    currentHealth -= damage; // Trừ máu
    //    currentHealth = Mathf.Clamp(currentHealth, 0, maxhealth);
    //    Debug.Log("Enemy took damage! Current health: " + currentHealth); // Debug giá trị máu

    //    // Cập nhật thanh máu
    //    if (healthSlider != null)
    //    {
    //        healthSlider.value = (float)currentHealth / maxhealth;
    //    }

    //    ShowDamage(damage);
    //    StartCoroutine(FlashDamageEffect());
    //    StartCoroutine(Knockback());

    //    if (currentHealth <= 0)
    //    {
    //        Die();
    //    }
    //}

    private IEnumerator FlashDamageEffect()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = Color.white;
    }

    //private IEnumerator Knockback()
    //{
    //    isTakingDamage = true;
    //    float knockbackForce = 5f;
    //    if (player != null)
    //    {
    //        Vector2 knockbackDirection = (transform.position - player.position).normalized;
    //        rb.velocity = new Vector2(knockbackDirection.x * knockbackForce, rb.velocity.y);
    //    }
    //    yield return new WaitForSeconds(0.3f); // Thời gian bị đẩy lùi
    //    isTakingDamage = false;
    //}
    private IEnumerator Knockback()
    {
        isTakingDamage = true;
        //animator.SetBool("IsStunned", true); 

        // Tính hướng đẩy lùi (ngược hướng với player)
        if (player != null)
        {
            Vector2 knockbackDirection = (transform.position - player.position).normalized;
            rb.linearVelocity = new Vector2(knockbackDirection.x * knockbackForce, knockbackForce * 0.5f);
        }

        // Thời gian đẩy lùi
        yield return new WaitForSeconds(knockbackDuration);

        // Dừng di chuyển sau khi đẩy
        rb.linearVelocity = Vector2.zero;

        // Thời gian bất động (stun)
        yield return new WaitForSeconds(stunDuration);

        isTakingDamage = false;
        //animator.SetBool("IsStunned", false);
    }

    private void ShowDamage(int damage)
    {
        if (floatingTextPrefab != null)
        {
            GameObject tempText = Instantiate(floatingTextPrefab, transform.position, Quaternion.identity);
            FloatingText floatingText = tempText.GetComponent<FloatingText>();
            if (floatingText != null)
            {
                floatingText.SetDamageText(damage);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (detectPoint == null)
        {
            return;
        }
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(detectPoint.position, Vector2.down * distance);

        if (attackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
        }
        if (frontCheck != null)
        {
            // Vẽ ray kiểm tra tường
            Gizmos.color = Color.blue;
            Vector2 direction = facingLeft ? Vector2.left : Vector2.right;
            Gizmos.DrawRay(frontCheck.position, direction * frontCheckDistance);

            // Vẽ vòng kiểm tra enemy
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(frontCheck.position, frontCheckDistance);
        }
    }

    void Die()
    {
        Debug.Log(this.gameObject.name + "Died");

        // Hủy thanh máu
        if (healthSlider != null)
        {
            Destroy(healthSlider.gameObject);
        }

        GameObject temp = Instantiate(explosionPrefab, feetPoint.position, Quaternion.identity);
        Player player = FindAnyObjectByType<Player>(); 
        if (player != null)
        {
            player.GainExp(20);
        }
        Destroy(temp, 0.9f);
        Destroy(this.gameObject);
    }
}
