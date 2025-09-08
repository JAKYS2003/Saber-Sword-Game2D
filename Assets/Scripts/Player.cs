using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Unity.Cinemachine;


public class Player : MonoBehaviour
{
    public static Player instance; // Singleton cho Player
    [Header("UI")]
    [SerializeField] private GameObject gameVictoryUi;
    [SerializeField] private GameObject gameOverUi;
    [SerializeField] private int currentCoin = 0;
    [SerializeField] private int maxHealth = 20;
    [SerializeField] private Text currentCoinText;
    [SerializeField] private Text maxHealthText;
    [SerializeField] private Text maxStaminaText;
    [SerializeField] private Slider healthBar;
    private int currentHealth;
    [Space(7)]

    [Header("Cooldown UI")]
    [SerializeField] private Image qCooldownImage; // Ảnh cooldown của Q

    [Header("Star Rating System")]
    [SerializeField] private int[] coinThresholds = { 5, 10, 15 }; // Ngưỡng coin để đạt sao
    [SerializeField] private GameObject[] starImages; // Mảng chứa các hình ảnh sao (3 sao)

    [Header("Level System")]
    [SerializeField] private int ATKUP = 2;
    [SerializeField] private float ATK = 2f;
    [SerializeField] private int currentLevel = 1;
    [SerializeField] private int currentExp = 0;
    [SerializeField] private int expToNextLevel = 20;
    [SerializeField] private Text levelText;
    [SerializeField] private Text expText;
    [SerializeField] private int healthIncreasePerLevel = 10;
    [SerializeField] private int damageIncreasePerLevel = 2;



    [Header("Player movement")]
    private float movement;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpHeight = 10f;

    [SerializeField] private float attackCooldown = 0.5f;
    [SerializeField] private float lastAttackTime = 0f;

    [Header("Dash Settings")]
    [SerializeField] private float dashSpeed = 5f;
    [SerializeField] private float dashDuration = 0.5f;
    [SerializeField] private float dashCooldown = 2f; 
    [SerializeField] private GameObject dashEffectPrefab; 
    [SerializeField] private Transform dashEffectPoint; 
    [SerializeField] private TrailRenderer dashTrail; // Trail vệt sáng khi Dash
    
   

    private bool canDash = true;
    

    [Header("Stamina")]
    [SerializeField] private int maxStamina = 10;
    private int currentStamina;


    [Header("Dust Effect")]
    [SerializeField] private GameObject dustEffectPrefab;
    [SerializeField] private Transform dustPoint;

    [Header("Ground check")]
    [SerializeField] private Transform groundCheckPoint;
    [SerializeField] private float groundCheckRadius = 0.5f;
    [SerializeField] private LayerMask GroundCheckLayer;

    private bool facingRight = true;
    private bool isGround = true;

    [Header("Skill Q Settings")]
    [SerializeField] private float qCooldown = 3f; // Hồi chiêu 3 giây
    [SerializeField] private float qDamage = 5f; // Sát thương của chiêu Q
    [SerializeField] private float qRange = 2f; // Phạm vi chiêu Q
    [SerializeField] private GameObject qEffectPrefab; // Hiệu ứng khi dùng chiêu Q
    private bool canUseQ = true;
    [SerializeField] private Transform QAttackPoint;

    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform attackPoint;
    [SerializeField] private Animator animator;
    private bool isWon = false;



    [Header("Player attack")]
    public float attackRadius = 0.8f;
    public LayerMask targetLayer;



    [SerializeField] private GameObject DiePrefab;
    

  

    private void Start()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        
        // Chuyển Player sang Scene hiện tại
        if (gameObject.scene.name == "DontDestroyOnLoad")
        {
            SceneManager.MoveGameObjectToScene(gameObject, currentScene);
            Debug.Log(" Chuyển Player sang Scene: " + currentScene.name);
        }

        // Tìm vị trí spawn
        GameObject spawnPoint = GameObject.Find("PlayerSpawn");
        if (spawnPoint != null)
        {
            transform.position = spawnPoint.transform.position;
            Debug.Log("✅ Player đã di chuyển đến vị trí spawn: " + transform.position);
        }
        else
        {
            Debug.LogWarning("⚠ Không tìm thấy PlayerSpawn trong Scene: " + currentScene.name);
        }
        if (!PlayerPrefs.HasKey("FirstTime")) // Nếu chưa có dữ liệu, nghĩa là lần đầu chơi
        {
            ResetPlayerData();  // Reset Level & EXP về 0
            PlayerPrefs.SetInt("FirstTime", 1); // Đánh dấu đã khởi động lần đầu
            PlayerPrefs.Save(); // Lưu lại
        }
        else
        {
            LoadPlayerData(); // Nếu không phải lần đầu, load dữ liệu
        }


    

        rb = this.GetComponent<Rigidbody2D>();
        animator = this.GetComponent<Animator>();
        attackPoint = this.transform.GetChild(0).transform;
        QAttackPoint = transform.GetChild(0).transform;
        currentStamina = maxStamina;
        currentHealth = maxHealth;

        UpdateLevelUI();
        UpdateExpUI();
        UpdateHealthUI();
    }

    private void UpdateHealthUI()
    {
        healthBar.value = (float)currentHealth / maxHealth;
    }
    private void Update()
    {
        if (isWon)
        {
            animator.SetFloat("Walk", 0);
            movement = 0f;
            speed = 0f;
            return;
        }
        if (currentHealth <= 0)
        {
            Die();
        }
        maxStaminaText.text = currentStamina.ToString();
        currentCoinText.text = currentCoin.ToString();
        maxHealthText.text = currentHealth.ToString();
        movement = Input.GetAxis("Horizontal");
        UpdateLevelUI();
        UpdateExpUI();

        if (movement < 0f && facingRight == true)
        {
            transform.eulerAngles = new Vector3(0f, -180f, 0f);
            facingRight = false;

        }
        else if (movement > 0f && facingRight == false)
        {
            transform.eulerAngles = new Vector3(0f, 0f, 0f);
            facingRight = true;
        }
        if (Input.GetKey(KeyCode.Space) && isGround == true)
        {
            Jump();
            animator.SetBool("Jump", true);
            isGround = false;
        }



        if (Mathf.Abs(movement) > .1f)
        {
            animator.SetFloat("Walk", 1f);
        }
        else if (movement < .1f)
        {
            animator.SetFloat("Walk", 0f);
        }
        if (Input.GetMouseButtonDown(0) && movement == 0 && Time.time - lastAttackTime >= attackCooldown && isGround == true)
        {
            lastAttackTime = Time.time;

            int randomIndex = Random.Range(0, 3);
            if (randomIndex == 0)
            {
                animator.SetTrigger("Attack1");
            }
            else if (randomIndex == 1)
            {
                animator.SetTrigger("Attack2");
            }
            else
            {
                animator.SetTrigger("Attack3");
            }
            FindFirstObjectByType<Sound>().PlayerAttackSound();


        }

        if (Input.GetKeyDown(KeyCode.Q)&&movement==0 && canUseQ && isGround && currentStamina >0)
        {
            StartCoroutine(UseQ());
            GameObject qEffect = Instantiate(qEffectPrefab, QAttackPoint.position, Quaternion.identity);
            Destroy(qEffect, 1f);
            FindFirstObjectByType<Sound>().PlayerQAttckSound();
        }

        if (Input.GetKeyDown(KeyCode.P))
        {
            gameVictoryUi.transform.LeanMoveLocalY(0f, 0.8f).setEaseInOutBounce();
            isWon = true;
            

            var starSystem = gameVictoryUi.GetComponentInChildren<StarRatingManager>(true);
            if (starSystem != null)
            {
                starSystem.UpdateStarRating(currentCoin); // ĐÚNG: currentCoin ở trong class Player
            }
        }

        if (Input.GetMouseButtonDown(1) && canDash   && currentStamina > 0) //&& isGround = true
        {
            
            StartCoroutine(Dash());
            
            FindFirstObjectByType<Sound>().PlayerDashSound();


        }
        Collider2D collInfo = Physics2D.OverlapCircle(groundCheckPoint.position, groundCheckRadius, GroundCheckLayer);
        if (collInfo)
        {
            isGround = true;
        }
        else
        {
            isGround = false;
        }



    }

    private void FixedUpdate()
    {
        transform.position += new Vector3(movement, 0f, 0f) * Time.fixedDeltaTime * speed;
    }
    void Jump()
    {
        Vector2 velocity = rb.linearVelocity;
        velocity.y = jumpHeight;
        rb.linearVelocity = velocity;
        isGround = false;
        FindFirstObjectByType<Sound>().PlayJumpSound();
    }

    public void PlayerAttack()
    {
        Collider2D hitInfo = Physics2D.OverlapCircle(attackPoint.position, attackRadius, targetLayer);
        if (hitInfo)
        {
            if (hitInfo.GetComponent<Enemies>() != null)
            {
                hitInfo.GetComponent<Enemies>().EnemyTakeDamage((int)ATK);
                

            }
        }
        
    }


    private IEnumerator UseQ()
    {
        canUseQ = false;
        qCooldownImage.fillAmount = 0;
        Color imageColor = qCooldownImage.color;
        imageColor.a = 0;
        qCooldownImage.color = imageColor;
        animator.SetTrigger("SpecialAttack"); 
        
        
        // Gây sát thương lên kẻ địch trong phạm vi
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(QAttackPoint.position, qRange);
        foreach (Collider2D enemy in hitEnemies)
        {
            if (currentStamina <=0)yield break;
            if (enemy.GetComponent<Enemies>() != null)
            {
                enemy.GetComponent<Enemies>().EnemyTakeDamage((int)qDamage);
                
            }
        }
        currentStamina = currentStamina-2;
        yield return new WaitForSeconds(qCooldown);
        float elapsedTime = 0f;
        while (elapsedTime < qCooldown)
        {
            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / qCooldown;

            qCooldownImage.fillAmount = progress; // Hồi dần ảnh
            imageColor.a = progress; // Làm hiện dần ảnh
            qCooldownImage.color = imageColor;

            yield return null;
        }

        canUseQ = true;
        
       
    }



    public void GainExp(int amount)
    {
        currentExp += amount;
        
        if (currentExp >= expToNextLevel)
        {
            LevelUp();
        }
        if(currentHealth >= maxHealth)
        {
            return;
        }
        else
        {
            currentHealth = currentHealth + 2;
        }
     
        UpdateExpUI();
        SavePlayerData();
    }


    private int CalculateStarsEarned()
    {
        int stars = 0;

        // Tính số sao dựa trên currentCoin
        if (currentCoin >= coinThresholds[0]) stars++;
        if (currentCoin >= coinThresholds[1]) stars++;
        if (currentCoin >= coinThresholds[2]) stars++;

        return stars;
    }
    private void LevelUp()
    {
        currentLevel++;
        currentExp -= expToNextLevel;
        expToNextLevel = (int)(expToNextLevel * 1.25f); // Tăng kinh nghiệm cần thiết cho level tiếp theo

        // Tăng máu tối đa và sát thương
        maxHealth += healthIncreasePerLevel;
        currentHealth = maxHealth; // Hồi máu đầy khi lên level
        qDamage += damageIncreasePerLevel; // Tăng sát thương của chiêu Q
        ATK += ATKUP;

        UpdateHealthUI();
        UpdateLevelUI();
        UpdateExpUI();
        SavePlayerData();
        Debug.Log("Level Up! Current Level: " + currentLevel);
    }
    public void SavePlayerData()
    {
        PlayerPrefs.SetInt("PlayerLevel", currentLevel);
        PlayerPrefs.SetInt("PlayerExp", currentExp);
        PlayerPrefs.SetInt("ExpToNextLevel", expToNextLevel);
        PlayerPrefs.SetInt("MaxHealth", maxHealth);
        PlayerPrefs.SetInt("CurrentHealth", currentHealth);
        PlayerPrefs.SetFloat("ATK", ATK);
        PlayerPrefs.Save();
    }
    void Awake()
    {
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");

        if (players.Length > 1) // Nếu có hơn 1 Player, xóa bớt
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject); // Giữ lại Player khi load Scene mới
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad (gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
   
    public void LoadPlayerData()
    {
        if (PlayerPrefs.HasKey("PlayerLevel"))
        {
            currentLevel = PlayerPrefs.GetInt("PlayerLevel");
            currentExp = PlayerPrefs.GetInt("PlayerExp");
            expToNextLevel = PlayerPrefs.GetInt("ExpToNextLevel");
            maxHealth = PlayerPrefs.GetInt("MaxHealth");
            currentHealth = PlayerPrefs.GetInt("CurrentHealth");
            ATK = PlayerPrefs.GetFloat("ATK");
        }
        UpdateLevelUI();
        UpdateExpUI();
        UpdateHealthUI();
    }
    public void ResetPlayerData()
    {
        PlayerPrefs.SetInt("PlayerLevel", 1);
        PlayerPrefs.SetInt("PlayerExp", 0);
        PlayerPrefs.SetInt("ExpToNextLevel", 20); // Giá trị EXP để lên level đầu tiên
        PlayerPrefs.SetInt("MaxHealth", 10);
        PlayerPrefs.SetInt("CurrentHealth", 10);
        PlayerPrefs.SetFloat("ATK", 1);
        PlayerPrefs.Save();
    }

    private void UpdateLevelUI()
    {
        if (levelText != null)
        {
            levelText.text = "Level: " + currentLevel.ToString();
        }
    }

    private void UpdateExpUI()
    {
        if (expText != null)
        {
            expText.text = "Exp: " + currentExp.ToString() + " / " + expToNextLevel.ToString();
        }
    }
   

   
    private IEnumerator Dash()
    {
        if (!canDash|| currentStamina <= 0) yield break; 

        canDash = false;
        
        float originalGravity = rb.gravityScale;
        rb.gravityScale = 0; // Tắt trọng lực khi dash

        // 💥 Tăng lực Dash bằng AddForce
        rb.linearVelocity = Vector2.zero; // Reset vận tốc trước khi Dash
        rb.AddForce(new Vector2((facingRight ? 1 : -1) * dashSpeed * 6, 0), ForceMode2D.Impulse);

        currentStamina--; // Giảm 1 điểm stamina
        animator.SetTrigger("Dash"); // Gọi animation Dash

        // 🌟 Kích hoạt hiệu ứng hình ảnh khi Dash
        if (dashEffectPrefab != null)
        {
            GameObject temDash = Instantiate(dashEffectPrefab, dashEffectPoint.position, Quaternion.identity);
            Destroy(temDash, 0.5f);

        }

        if (dashTrail != null) dashTrail.emitting = true; // Bật vệt sáng Dash

        Debug.Log("Dash bắt đầu! Stamina còn lại: " + currentStamina);

        yield return new WaitForSeconds(dashDuration); // Giữ Dash trong X giây
        
        rb.linearVelocity = Vector2.zero; // Ngừng di chuyển sau Dash
        rb.gravityScale = originalGravity; // Khôi phục trọng lực
        
        if (dashTrail != null) dashTrail.emitting = false; // Tắt vệt sáng Dash

        Debug.Log("Dash kết thúc! Hồi chiêu...");

        yield return new WaitForSeconds(dashCooldown);
        canDash = true; // Hồi chiêu Dash
       
    }


    void ShowDustEffect()
    {
        GameObject tempDust = Instantiate(dustEffectPrefab, dustPoint.position, Quaternion.identity);
        Destroy(tempDust, 0.31f);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground")
        {

            isGround = true;
            ShowDustEffect();

            animator.SetBool("Jump", false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "HealHP")
        {
            if (currentHealth >= maxHealth)
            {
                return;
            }
            else
            {
                Heal(1);
                other.gameObject.transform.GetChild(0).GetComponent<Animator>().SetTrigger("Heal");
                Destroy(other.gameObject, 1f);
            }
        }
        if (other.gameObject.tag == "Coin")
        {
            currentCoin++;
            other.gameObject.transform.GetChild(0).GetComponent<Animator>().SetTrigger("Collect");
            Destroy(other.gameObject, 1f);
        }

        if (other.gameObject.tag == "Trap")
        {
            PlayerTakeDamage(2);
        }


        if (other.gameObject.tag == "Key")
        {
            Debug.Log($"Victory! Coins: {currentCoin}"); // Thêm dòng debug

            gameVictoryUi.transform.LeanMoveLocalY(0f, 0.8f).setEaseInOutBounce();
            isWon = true;
            Destroy(other.gameObject);

            var starSystem = gameVictoryUi.GetComponentInChildren<StarRatingManager>(true);
            if (starSystem != null)
            {
                starSystem.UpdateStarRating(currentCoin); // ĐÚNG: currentCoin ở trong class Player
            }
        }
        if (other.gameObject.tag == "+Stamina")
        {
            if(currentStamina >= maxStamina)
            {
                return ;
            }
            else
            {
                currentStamina=maxStamina;
                other.gameObject.transform.GetChild(0).GetComponent<Animator>().SetTrigger("+Stamina");
                Destroy(other.gameObject,1.5f);
            }
        }
    }

   

    
    private void Heal(int amount)
    {
        //currentHealth += 1;
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);

        UpdateHealthUI();
    }

    public void PlayerTakeDamage(int damage)
    {
        if (currentHealth <= 0)
        {
            return;
        }

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth); // Giới hạn trong khoảng 0 - maxHealth
        healthBar.value = (float)currentHealth / maxHealth; // Cập nhật thanh máu
        // Gọi hiệu ứng nhấp nháy
        StartCoroutine(HitEffect());
        FindFirstObjectByType<Sound>().PlayerHurtSound();

        // Đẩy lùi Player khi bị đánh
        float knockbackForce = 5f; // Điều chỉnh lực đẩy lùi
        rb.linearVelocity = new Vector2(facingRight ? -knockbackForce : knockbackForce, rb.linearVelocity.y);
    }
    private IEnumerator HitEffect()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();

        // Đổi màu đỏ để báo hiệu trúng đòn
        spriteRenderer.color = Color.red;

        yield return new WaitForSeconds(0.2f); // Chờ 0.2 giây

        // Trả về màu ban đầu
        spriteRenderer.color = Color.white;
    }


    private void OnDrawGizmosSelected()
    {
        if (groundCheckPoint == null)
        {
            return;
        }
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheckPoint.position, groundCheckRadius);

        if (attackPoint == null)
        {
            return;
        }
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
        
        if (QAttackPoint == null)
            return;

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(QAttackPoint.position, qRange);
    }
    
    
    
    void Die()
    {
        Debug.Log(this.transform.name + " Died");

        // Hiển thị màn hình game over
        gameOverUi.transform.LeanMoveLocalY(0f, 2f).setEaseInOutExpo();

        // Tạo hiệu ứng xác chết
        GameObject PlayerXac = Instantiate(DiePrefab, transform.position, Quaternion.identity);

        // Reset EXP về 0 và giảm level đi 1
        currentExp = 0;
        if (currentLevel > 1) // Đảm bảo level không giảm dưới 1
        {
            currentLevel--;
        }

        // Cập nhật lại expToNextLevel dựa trên level mới
        expToNextLevel = CalculateExpToNextLevel(currentLevel);

        // Cập nhật UI và lưu dữ liệu
        UpdateLevelUI();
        UpdateExpUI();
        SavePlayerData();

        // Hủy đối tượng player
        Destroy(this.gameObject);
    }

    // Hàm tính toán expToNextLevel dựa trên level
    private int CalculateExpToNextLevel(int level)
    {
        
        return (int)(20 * Mathf.Pow(level, 1f));
    }

    public void SaveGame()
    {
        // Lưu màn chơi hiện tại
        PlayerPrefs.SetInt("CurrentLevel", SceneManager.GetActiveScene().buildIndex);

        // Lưu vị trí của player
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            PlayerPrefs.SetFloat("PlayerPosX", player.transform.position.x);
            PlayerPrefs.SetFloat("PlayerPosY", player.transform.position.y);
            PlayerPrefs.SetFloat("PlayerPosZ", player.transform.position.z);
        }

        // Lưu các thông tin khác ( máu, điểm số)
        PlayerPrefs.SetInt("PlayerHealth", player.GetComponent<Player>().currentHealth);
        PlayerPrefs.SetInt("PlayerCoins", player.GetComponent<Player>().currentCoin);

        PlayerPrefs.Save(); // Lưu dữ liệu
        Debug.Log("Game saved!");
    }

    public void LoadGame()
    {
        // Tải màn chơi đã lưu
        int savedLevel = PlayerPrefs.GetInt("CurrentLevel", 0);
        SceneManager.LoadScene(savedLevel);

        // Tải vị trí của player
        float posX = PlayerPrefs.GetFloat("PlayerPosX", 0);
        float posY = PlayerPrefs.GetFloat("PlayerPosY", 0);
        float posZ = PlayerPrefs.GetFloat("PlayerPosZ", 0);
        Vector3 savedPosition = new Vector3(posX, posY, posZ);

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            player.transform.position = savedPosition;
        }

        // Tải các thông tin khác 
        player.GetComponent<Player>().currentHealth = PlayerPrefs.GetInt("PlayerHealth", 100);
        player.GetComponent<Player>().currentCoin = PlayerPrefs.GetInt("PlayerCoins", 0);

        Debug.Log("Game loaded!");
    }

    public void NewGame()
    {
        
        ResetPlayerData();
        // Bắt đầu từ màn chơi đầu tiên
        SceneManager.LoadScene(1); 
        Debug.Log("New game started!");

        // Đảm bảo Player được khởi tạo lại
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }
}



