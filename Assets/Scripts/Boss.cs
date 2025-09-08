
using UnityEngine;
using System.Collections;

public class Boss : MonoBehaviour
{
    public int maxhealth = 3;
    public Animator animator;
    public Transform player;
    public float walkSpeed = 1.5f;
    public float attackRange = 10f;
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

    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private Transform feetPoint;
    [SerializeField] private GameObject floatingTextPrefab;

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private bool isTakingDamage = false; // Biến kiểm tra kẻ địch có đang bị tấn công không

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (maxhealth <= 0)
        {
            Die();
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
                //transform.eulerAngles = new Vector3(0f, -180f, 0f);
                transform.localScale = new Vector3(-1, 1, 1); // Lật hướng nhân vật thay vì dùng eulerAngles

                facingLeft = false;
            }
            else if (transform.position.x > player.position.x && !facingLeft)
            {
                transform.eulerAngles = new Vector3(0f, 0f, 0f);
                facingLeft = true;
            }
            if (Vector2.Distance(transform.position, player.position) > retrieveDistance)
            {
                animator.SetBool("Attack1", false);
                transform.position = Vector2.MoveTowards(transform.position, player.position, chaseSpeed * Time.deltaTime);
            }
            else
            {
                animator.SetBool("Attack1", true);
            }
        }
        else if (!isTakingDamage)
        {
            transform.Translate(Vector2.left * walkSpeed * Time.deltaTime);
            RaycastHit2D hit = Physics2D.Raycast(detectPoint.position, Vector2.down, distance, detectLayer);
            if (hit == false)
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
        }
    }

    public void Attack()
    {
        Collider2D collInfo = Physics2D.OverlapCircle(attackPoint.position, attackRadius, attackLayer);
        if (collInfo)
        {
            if (collInfo.GetComponent<Player>() != null)
            {
                collInfo.GetComponent<Player>().PlayerTakeDamage(1);
            }
        }
    }

    public void EnemyTakeDamage(int damage)
    {
        if (maxhealth <= 0)
        {
            return;
        }
        maxhealth -= damage;
        ShowDamage(damage);
        StartCoroutine(FlashDamageEffect()); // Hiệu ứng nhấp nháy khi trúng đòn
        StartCoroutine(Knockback()); // Hiệu ứng đẩy lùi
    }

    private IEnumerator FlashDamageEffect()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = Color.white;
    }

    private IEnumerator Knockback()
    {
        isTakingDamage = true;
        float knockbackForce = 5f;
        if (player != null)
        {
            Vector2 knockbackDirection = (transform.position - player.position).normalized;
            rb.linearVelocity = new Vector2(knockbackDirection.x * knockbackForce, rb.linearVelocity.y);
        }
        yield return new WaitForSeconds(0.3f); // Thời gian bị đẩy lùi
        isTakingDamage = false;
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
    }

    void Die()
    {
        Debug.Log(this.gameObject.name + "Died");
        GameObject temp = Instantiate(explosionPrefab, feetPoint.position, Quaternion.identity);
        Destroy(temp, 0.9f);
        Destroy(this.gameObject);
    }
}
