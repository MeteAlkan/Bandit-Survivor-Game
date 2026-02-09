using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System;

public class HeroKnight : MonoBehaviour {

    [HideInInspector] public int score = 0;
    [HideInInspector] public float time;
    [HideInInspector] public static bool m_noBlood = false;
    public Transform canvasTransform;
    public GameObject speedPotionImagePrefab;
    public GameObject strengthPotionImagePrefab;
    public Transform attackPoint;
    public Image healthBar;

    [Range(0, 1)] [SerializeField] double criticalChance = 0.25;
    [SerializeField] float attackRange = 0.5f;
    [SerializeField] float attackCooldown = 0.5f;
    [SerializeField] float m_rollForce = 6.0f;
    [SerializeField] float m_speed = 4.0f;
    [SerializeField] float m_jumpForce = 7.5f;
    [SerializeField] float criticalMultiplier = 2;

    [SerializeField] private static double playerHealth;
    [SerializeField] GameObject m_slideDust;
    [SerializeField] LayerMask enemyLayers;
    [SerializeField] Text scoreText;
    [SerializeField] Text timeText;

    private Animator m_animator;
    private Rigidbody2D m_body2d;
    private Sensor_HeroKnight m_groundSensor;
    private Sensor_HeroKnight m_wallSensorR1;
    private Sensor_HeroKnight m_wallSensorR2;
    private Sensor_HeroKnight m_wallSensorL1;
    private Sensor_HeroKnight m_wallSensorL2;
    private int m_currentAttack = 0;
    private bool canMove = true;
    private bool isDead = false;
    private bool isBlocked = false;
    public bool m_grounded = false;
    private bool m_rolling = false;
    private float m_facingDirection;
    private float m_timeSinceAttack = 0.0f;
    private float m_delayToIdle = 0.0f;
    float regenTimer = 0f;

    int numOfPotions = 0;
    RectTransform[] potionEffects = new RectTransform[10];

    void Start ()
    {
        try
        {
            playerHealth = GameVariables.maxPlayerHealth;
            m_animator = GetComponent<Animator>();
            m_body2d = GetComponent<Rigidbody2D>();
            m_groundSensor = transform.Find("GroundSensor").GetComponent<Sensor_HeroKnight>();
            m_wallSensorR1 = transform.Find("WallSensor_R1").GetComponent<Sensor_HeroKnight>();
            m_wallSensorR2 = transform.Find("WallSensor_R2").GetComponent<Sensor_HeroKnight>();
            m_wallSensorL1 = transform.Find("WallSensor_L1").GetComponent<Sensor_HeroKnight>(); 
            m_wallSensorL2 = transform.Find("WallSensor_L2").GetComponent<Sensor_HeroKnight>();
        }
        catch (Exception e){}
    }

    void Update ()
    {

        hasCollided = false;
        if (isDead)
            return;

        regenTimer += Time.deltaTime;

        if (regenTimer >= 1f)
        {
            double regen = GameVariables.healthRegen;

            if (playerHealth + regen < GameVariables.maxPlayerHealth)
                playerHealth += regen;
            else if (playerHealth < GameVariables.maxPlayerHealth)
                playerHealth = GameVariables.maxPlayerHealth;

            healthBar.fillAmount = (float)playerHealth / (float)GameVariables.maxPlayerHealth;
            print(playerHealth);
            regenTimer = 0f;
        }

        // Increase timer that controls attack combo
        m_timeSinceAttack += Time.deltaTime;
        m_facingDirection = transform.localScale.x;

        time += Time.deltaTime;
        timeText.text = (int)time / 60 + ":" + (int)(time % 60);

        //Check if character just landed on the ground
        bool wasGrounded = m_grounded;
        m_grounded = m_groundSensor.State();

        if (m_grounded && m_body2d.velocity.y < -0.1f)
        {
            // false positive — override
            m_grounded = false;
        }

        if (m_grounded != wasGrounded)
        {
            m_animator.SetBool("Grounded", m_grounded);
        }


        // -- Handle input and movement --
        float inputX = Input.GetAxis("Horizontal");

        // Swap direction of sprite depending on walk direction
        if (inputX > 0)
            transform.localScale = new Vector3(1.0f, 1.0f, 1.0f);
        else if (inputX < 0)
            transform.localScale = new Vector3(-1.0f, 1.0f, 1.0f);
        

        // Move
        if (!m_rolling && canMove)
            m_body2d.velocity = new Vector2(inputX * m_speed, m_body2d.velocity.y);

        //Set AirSpeed in animator
        m_animator.SetFloat("AirSpeedY", m_body2d.velocity.y);

        // -- Handle Animations --
        //Wall Slide

        m_animator.SetBool("WallSlide", (m_wallSensorR1.State() && m_wallSensorR2.State()) || (m_wallSensorL1.State() && m_wallSensorL2.State()));

        if (GameManager.isPaused)
            return;
        //Attack
        else if (Input.GetMouseButtonDown(0) && m_timeSinceAttack > attackCooldown && !m_rolling)
        {
            attack();
        }

        // Block
        else if (Input.GetMouseButtonDown(1) && !m_rolling)
        {
            Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);

            foreach (Collider2D enemy in hitEnemies)
            {
                Bandit bandit = enemy.GetComponent<Bandit>();
                if (bandit != null)
                {
                    bandit.getRb().AddForce(new Vector2(bandit.getBackSlideX(), 0f));
                    bandit.divideAttackTime(1.4f);
                }
            }

            m_animator.SetTrigger("Block");
            m_animator.SetBool("IdleBlock", true);
            canMove = false;
            isBlocked = true;
        }

        else if (Input.GetMouseButtonUp(1))
        {
            m_animator.SetBool("IdleBlock", false);
            canMove = true;
            isBlocked = false;
        }

        // Roll
        else if (Input.GetKeyDown("left shift") && !m_rolling && canMove)
        {
            m_rolling = true;
            m_animator.SetTrigger("Roll");
            m_body2d.velocity = new Vector2(m_facingDirection * m_rollForce, m_body2d.velocity.y);
            StartCoroutine(makeFalse());

            IEnumerator makeFalse() //To avoid errors
            {
                yield return new WaitForSeconds(1f);
                m_rolling = false;
            }
        }

        //Jump
        else if (Input.GetKeyDown("space") && m_grounded && !m_rolling && canMove)
        {
            m_animator.SetTrigger("Jump");
            m_grounded = false;
            m_animator.SetBool("Grounded", m_grounded);
            m_body2d.velocity = new Vector2(m_body2d.velocity.x, m_jumpForce);

            float disableTime = Mathf.Clamp(m_jumpForce / 10f, 0.25f, 0.5f);
            m_groundSensor.Disable(disableTime);
        }


        //Run
        else if (Mathf.Abs(inputX) > Mathf.Epsilon)
        {
            // Reset timer
            m_delayToIdle = 0.05f;
            m_animator.SetInteger("AnimState", 1);
        }

        //Idle
        else
        {
            // Prevents flickering transitions to idle
            m_delayToIdle -= Time.deltaTime;
            if (m_delayToIdle < 0)
                m_animator.SetInteger("AnimState", 0);
        }
    }

    void attack()
    {
        m_body2d.velocity = new Vector2(0, m_body2d.velocity.y);
        m_currentAttack++;

        // Loop back to one after third attack
        if (m_currentAttack > 3)
            m_currentAttack = 1;

        // Reset Attack combo if time since last attack is too large
        if (m_timeSinceAttack > 1.0f)
            m_currentAttack = 1;

        // Call one of three attack animations "Attack1", "Attack2", "Attack3"
        m_animator.SetTrigger("Attack" + m_currentAttack);

        // Reset timer
        m_timeSinceAttack = 0.0f;

        bool isCritical = UnityEngine.Random.value < criticalChance;
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);

        foreach (Collider2D enemy in hitEnemies)
        {
            
            Bandit bandit = enemy.GetComponent<Bandit>();
            if (bandit != null)
            {
                if (isCritical)
                    bandit.takeDamage((float)GameVariables.attackDamage * criticalMultiplier);
                else
                    bandit.takeDamage((float)GameVariables.attackDamage);
            }
            else
            {
                RangedEnemy ranged = enemy.GetComponent<RangedEnemy>();
                if (ranged != null)
                {
                    if (isCritical)
                        ranged.takeDamage((float)GameVariables.attackDamage * criticalMultiplier);
                    else
                        ranged.takeDamage((float)GameVariables.attackDamage);
                }
            }
        }
    }
    public void takeDamage(float damage, Transform attackerTransform, bool isCritical)
    {
        if (attackerTransform != null)
            if (isBlocked && Mathf.Abs(attackerTransform.localScale.x) / attackerTransform.localScale.x  == m_facingDirection && !isCritical)
                return;
            else if ((isBlocked && attackerTransform.localScale.x == m_facingDirection && isCritical))
                damage = damage / 2; //Damage Reduction

        playerHealth = playerHealth - (int) damage;
        print(playerHealth);
        healthBar.fillAmount = (float) playerHealth / (float)GameVariables.maxPlayerHealth;
        isBlocked = false;
        canMove = true;
        if (playerHealth <= 0) 
            finishGame();
        else
            m_animator.SetTrigger("Hurt");
    }

    public static void AdjustHealth()
    {
        playerHealth = GameVariables.maxPlayerHealth;
    }
    void finishGame()
    {
        if (m_noBlood)
            m_animator.SetTrigger("DeathNoBlood");
        else
            m_animator.SetTrigger("Death");

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        isDead = true;
        foreach (GameObject enemy in enemies)
        {
            Bandit bandit = enemy.GetComponent<Bandit>();
            if (bandit != null)
                bandit.stopTheChar();
        }

        if (GameVariables.bestScore < score)
            GameVariables.UpdateBestScore(score);

        GameVariables.UpdateTotalTimeLived(time);


        StartCoroutine(Stop(0.8f));
    }
    IEnumerator Stop(float timeToStop)
    {
        yield return new WaitForSeconds(timeToStop);
        Time.timeScale = 0f;
        GameManager.Instance.OpenDeathMessage();
    }

    public void addScore()
    {
        score++;
        scoreText.text = "Score: " + score;
    }

    bool hasCollided = false;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasCollided) return;
        hasCollided = true;

        if (collision.CompareTag("HealthPotion"))
        {
            if (playerHealth + 50 < GameVariables.maxPlayerHealth)
                playerHealth += 50;
            else
                playerHealth = GameVariables.maxPlayerHealth;

            healthBar.fillAmount = (float) playerHealth / (float)GameVariables.maxPlayerHealth;
            m_animator.SetTrigger("Hurt");
            GameVariables.UpdateTotalPotionsConsumed();
            Destroy(collision.gameObject);
        }
        if (collision.CompareTag("SpeedPotion"))
        {
            m_speed += 1.5f;

            GameObject newImage = Instantiate(speedPotionImagePrefab, canvasTransform, false);

            RectTransform rect = newImage.GetComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(160 + 50 * numOfPotions, 190);
            potionEffects[numOfPotions] = rect;
            numOfPotions++;

            StartCoroutine(Reverse(GameVariables.potionDuration));

            IEnumerator Reverse(float timeToStop)
            {
                yield return new WaitForSeconds(timeToStop);
                m_speed -= 1.5f;
                Destroy(newImage);
                setPositions();
            }

            m_animator.SetTrigger("Hurt");
            GameVariables.UpdateTotalPotionsConsumed();
            Destroy(collision.gameObject);
        }
        if (collision.CompareTag("StrengthPotion"))
        {
            GameVariables.attackDamage *= 2;

            GameObject newImage = Instantiate(strengthPotionImagePrefab, canvasTransform, false);

            RectTransform rect = newImage.GetComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(160 + 50 * numOfPotions, 190);
            potionEffects[numOfPotions] = rect;
            numOfPotions++;

            StartCoroutine(Reverse(GameVariables.potionDuration));

            IEnumerator Reverse(float timeToStop)
            {
                yield return new WaitForSeconds(timeToStop);
                GameVariables.attackDamage /= 2;
                Destroy(newImage);
                setPositions();
            }

            m_animator.SetTrigger("Hurt");
            GameVariables.UpdateTotalPotionsConsumed();
            Destroy(collision.gameObject);
        }
        if (collision.CompareTag("Coin"))
        {
            GameVariables.AddCoin(1);
            Destroy(collision.gameObject);
        }
        if (collision.CompareTag("Diamond"))
        {
            GameVariables.AddCoin(5);
            Destroy(collision.gameObject);
        }
    }

    void setPositions()
    {
        numOfPotions--;

        for (int i = 1; i < potionEffects.Length; i++)
        {
            potionEffects[i - 1] = potionEffects[i];
        }

        potionEffects[potionEffects.Length - 1] = null;

        for (int i = 0; i < potionEffects.Length; i++)
        {
            if (potionEffects[i] == null)
                break;
            potionEffects[i].anchoredPosition = new Vector2(160 + 50 * i, 190);
        }
    }

    // Animation Events
    // Called in end of roll animation.
    void AE_ResetRoll()
    {
        m_rolling = false;
    }

    // Called in slide animation.
    void AE_SlideDust()
    {
        Vector3 spawnPosition;

        if (m_facingDirection == 1)
            spawnPosition = m_wallSensorR2.transform.position;
        else
            spawnPosition = m_wallSensorL2.transform.position;

        if (m_slideDust != null)
        {
            // Set correct arrow spawn position
            GameObject dust = Instantiate(m_slideDust, spawnPosition, gameObject.transform.localRotation) as GameObject;
            // Turn arrow in correct direction
            dust.transform.localScale = new Vector3(m_facingDirection, 1, 1);
        }
    }

    
     //void OnDrawGizmos()
     //{
     //   if (attackPoint == null)
     //       return;
     //   Gizmos.color = Color.red;
     //   Gizmos.DrawWireSphere(attackPoint.position, attackRange);
     //}
   
}
