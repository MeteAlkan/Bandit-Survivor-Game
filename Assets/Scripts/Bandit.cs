using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class Bandit : MonoBehaviour {

    public float m_speed = 0.5f;
    public Image healthBar;
    public Transform attackPoint;
    public int maxHealth;
    public int[] damages;
    public int health;
    [SerializeField] enum banditTypes { heavy, light, bat, golem};
    [SerializeField] banditTypes banditType;

    [Range(0, 1), SerializeField] double criticalChance = 0.25;
    [Range(0, 1), SerializeField] double coinDropChance = 0.25;
    [Range(0, 1), SerializeField] double diamondDropChance = 0.04;
    [SerializeField] GameObject coinPrefab;
    [SerializeField] GameObject diamondPrefab;
    [SerializeField] private bool isFlyingEnemy = false;
    [SerializeField] float attackingDistance = 0.53f;
    [SerializeField] float criticalMultiplier = 2;
    [SerializeField] float attackReduction = 2;
    [SerializeField] float attackBackSlide = 500f;
    [SerializeField] float attackCooldown = 1.5f;
    [SerializeField] int attackType = 1;

    private Sensor_Bandit m_groundSensor;
    private Rigidbody2D rb;
    private Animator animator;
    private Transform player;
    private float m_timeSinceAttack = 0.0f;
    private float xDistance;
    private bool isAttacking = false;
    private bool m_grounded = false;
    private bool isStopped = false;
    private bool m_isDead = false;
    private enum direction {left, right};
    private direction currentDirection;
    void Start () {
        try
        {
            health = maxHealth;
            animator = GetComponent<Animator>();
            rb = GetComponent<Rigidbody2D>();
            player = GameObject.FindGameObjectWithTag("Player")?.transform;
            currentDirection = direction.left;
            m_groundSensor = transform.Find("GroundSensor").GetComponent<Sensor_Bandit>();
        }
        catch (System.Exception e) { }
    }
 
    void Update() {
        m_timeSinceAttack += Time.deltaTime;
        if (m_isDead || isStopped)
            return;

        //Check if character just landed on the ground
        if (m_groundSensor != null)
        {
            if (!m_grounded && m_groundSensor.State())
            {
                m_grounded = true;
                animator.SetBool("Grounded", m_grounded);
            }

            //Check if character just started falling
            if (m_grounded && !m_groundSensor.State())
            {
                m_grounded = false;
                animator.SetBool("Grounded", m_grounded);
            }
        }
        else
            m_grounded = true;

        // -- Handle input and movement --
        xDistance = player.position.x - attackPoint.position.x;
        // Swap direction of sprite depending on walk direction
        #pragma warning disable CS0472 // The result of the expression is always the same since a value of this type is never equal to 'null'
        if (xDistance > attackingDistance)
        {

            // Player is to the right
            if (currentDirection == direction.left)
            {
                Flip();
                currentDirection = direction.right;
            }
        }
        else if (xDistance < -attackingDistance)
        {
            // Player is to the left
            if (currentDirection == direction.right)
            {
                Flip();
                currentDirection = direction.left;
            }
        }
#pragma warning restore CS0472 // The result of the expression is always the same since a value of this type is never equal to 'null'


        // Move
        GameObject closestEnemy = getClosestEnemy();

        float enemySpeed = 0f;
        bool enemyIsDead = false;

        if (closestEnemy != null)
        {
            Bandit bandit = closestEnemy.GetComponent<Bandit>();
            if (bandit != null)
            {
                enemySpeed = bandit.m_speed;
                enemyIsDead = bandit.getIsDead();
            }
            else
            {
                RangedEnemy ranged = closestEnemy.GetComponent<RangedEnemy>();
                if (ranged != null)
                {
                    enemySpeed = ranged.m_speed;
                    enemyIsDead = ranged.getIsDead();
                }
            }
        }

        if (isAttacking)
        {
            rb.velocity = new Vector2(0, rb.velocity.y);
        }
        else if (closestEnemy != null && !enemyIsDead)
        {
            if (Mathf.Abs(transform.position.x - closestEnemy.transform.position.x) > 1.5f)
            {
                float speedOfEnemy = enemySpeed;
                if (speedOfEnemy > m_speed)
                    rb.velocity = new Vector2(transform.localScale.x * -1 * m_speed, rb.velocity.y);
                else
                    rb.velocity = new Vector2(transform.localScale.x * -1 * speedOfEnemy, rb.velocity.y);
                animator.SetInteger("AnimState", 2);
            }
            else
            {
                rb.velocity = new Vector2(0, rb.velocity.y);
                animator.SetInteger("AnimState", 0);
            }
        }
        else if (Mathf.Abs(xDistance) >= attackingDistance + 0.1 && Mathf.Abs(xDistance) > Mathf.Epsilon)
        {
            rb.velocity = new Vector2(transform.localScale.x * -1 * m_speed, rb.velocity.y);
            animator.SetInteger("AnimState", 2);
        }
        else if (player.position.y - attackPoint.position.y < attackingDistance && m_timeSinceAttack > attackCooldown)
                attack();
        //Combat Idle
        else if (player.position.y - attackPoint.position.y < attackingDistance && m_timeSinceAttack < attackCooldown)
            animator.SetInteger("AnimState", 1);
        //Idle
        else
            animator.SetInteger("AnimState", 0);
    }
    void Flip()
    {
        // Flip enemy sprite    
        transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);

        // Flip health bar
        Vector3 barScale = healthBar.rectTransform.localScale;
        barScale.x *= -1;
        healthBar.rectTransform.localScale = barScale;
    }
    public void takeDamage(float damage)
    {
        if (m_isDead)
            return;

        divideAttackTime(attackReduction);
        health = health - (int) damage;

        if (!animator.GetCurrentAnimatorStateInfo(0).IsName("Attack"))
        {
            animator.SetInteger("AnimState", 0);
            animator.SetTrigger("Hurt");
        }

        if (healthBar != null)
            healthBar.fillAmount = (float) health / (float) maxHealth;

        if (health <= 0)
            die();
    }

    //Returns the closest enemy between the player and itself
    public GameObject getClosestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        float closestDistance = Mathf.Infinity;
        GameObject closestEnemy = null;
        
        foreach (GameObject enemy in enemies)
        {
            float currentDistance = Mathf.Abs(transform.position.x - enemy.transform.position.x);
            if ((currentDistance < closestDistance) && 
                ((Mathf.Abs(player.position.x) < Mathf.Abs(enemy.transform.position.x)) && (Mathf.Abs(enemy.transform.position.x) < Mathf.Abs(transform.position.x)) || 
                ((Mathf.Abs(player.position.x) > Mathf.Abs(enemy.transform.position.x)) && (Mathf.Abs(enemy.transform.position.x) > Mathf.Abs(transform.position.x)))))
            {
                closestEnemy = enemy;
                closestDistance = currentDistance;
            }
        }

        return closestEnemy;
    }

    private void attack()
    {
        isAttacking = true;

        rb.velocity = new Vector2(0, rb.velocity.y);
        m_timeSinceAttack = 0;

        bool isCritical = Random.value < criticalChance;

        int selectedAttack = Random.Range(0, attackType) + 1;
        if ((attackType < 2 || selectedAttack == 1) && !m_isDead)
        {
            animator.SetTrigger("Attack");
            StartCoroutine(GiveDamage(damages[0]));

        }
        else if (!m_isDead)
        {
            animator.SetTrigger("Attack" + selectedAttack);
            StartCoroutine(GiveDamage(damages[selectedAttack - 1]));
        }

        IEnumerator Slide()
        {
            for(int i = 0; i < 3; i++)
            {
                yield return new WaitForSeconds(0.03f);
                    rb.AddForce(new Vector2(transform.localScale.x * m_speed * attackBackSlide /4, 0f));
            }
  
            isAttacking = false;
        }
        
        IEnumerator GiveDamage(int typeDamage)
        {

            yield return new WaitForSeconds(0.45f);

            if (m_isDead)
                yield break;

            if (Mathf.Abs(xDistance) >= attackingDistance + 0.6f)
            {
                if (!isStopped)
                    StartCoroutine(Slide());
                yield break;
            }
            if (isCritical)
                player.GetComponent<HeroKnight>()?.takeDamage(typeDamage * criticalMultiplier, transform, true);
            else
                player.GetComponent<HeroKnight>()?.takeDamage(typeDamage, transform, false);

            if (!isStopped)
                StartCoroutine(Slide());
        }
    }

    IEnumerator WaitUntilGrounded()
    {
        while (true)
        {
            Vector3 checkOffset = new Vector3(0f, -0.8f, 0f); // Adjust this based on your
            Collider2D hit;
            if (isFlyingEnemy)
                hit = Physics2D.OverlapCircle(transform.position, 0.5f, LayerMask.GetMask("Ground"));
            else
                hit = Physics2D.OverlapCircle(transform.position + checkOffset, 0.5f, LayerMask.GetMask("Ground"));

            if (hit != null)
            {
                rb.bodyType = RigidbodyType2D.Static;
                break;
            }

            yield return null; // Wait for next frame
        }
    }
    void die()
    {
        player.GetComponent<HeroKnight>()?.addScore();
        animator.SetTrigger("Death");
        m_isDead = true;

        //Disabling collder and rb
        GetComponent<BoxCollider2D>().enabled = false;
        if (GetComponent<CircleCollider2D>())
            GetComponent<CircleCollider2D>().enabled = false;


        StartCoroutine(WaitUntilGrounded());

        double value = Random.value;
        print(value);
        if (value + value * GameVariables.luck > 1 - diamondDropChance)
        {
            Instantiate(diamondPrefab, new Vector3(transform.position.x, -3.2f, transform.position.z), transform.rotation);

        }
        else if (value + value * GameVariables.luck > 1 - coinDropChance)
        {
            Instantiate(coinPrefab, new Vector3(transform.position.x, -3.2f, transform.position.z), transform.rotation);
        }

        if (banditType == banditTypes.heavy) 
            GameVariables.UpdateTotalHeavyBanditsKilled();
        else if (banditType == banditTypes.light)
            GameVariables.UpdateTotalLightBanditsKilled();
        else
            GameVariables.UpdateTotalBanditsKilled();

        if (banditType == banditTypes.golem)
            PrefabSpawner.bossNum--;

        PrefabSpawner.banditNum--;
        StartCoroutine(DestroyByTime());

        IEnumerator DestroyByTime()
        {
            yield return new WaitForSeconds(3.5f);
            
            Destroy(gameObject);
        }
    }

    public void ApplyEffects(double percentageExtra)
    {
        maxHealth += (int) (maxHealth * percentageExtra);
        health = maxHealth;

        for (int i = 0; i < damages.Length; i++)
        {
            damages[i] += (int)(damages[i] * percentageExtra);
        }
    }

    public void PrintCurrent()
    {
        print("MaxHealth : " + maxHealth + "Health: " + health + "Damage: " + damages[0]);
    }
    public Rigidbody2D getRb()
    {
        return rb;
    }

    public bool getIsDead()
    {
        return m_isDead;
    }
    public float getBackSlideX()
    {
        return (transform.localScale.x * m_speed * attackBackSlide);
    }


    void OnDrawGizmos()
    {
        if (attackPoint == null)
            return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackingDistance);
    }

    public void stopTheChar()
    {
        isStopped = true;
    }

    public void divideAttackTime(float ratio)
    {
        m_timeSinceAttack = m_timeSinceAttack / ratio;
    }
}
