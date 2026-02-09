using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed;
    public int damage;

    private Rigidbody2D rb;
    private Animator animator;
    private bool canTouchable = true;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        damage += (int) (damage * GameVariables.extraBanditPower);
    }

    private void Update()
    {
        rb.velocity = new Vector2(transform.localScale.x * speed * -1, rb.velocity.y);

    }
    public void SetUp(Transform parentTransform)
    {
        transform.localScale = new Vector3(parentTransform.localScale.x, transform.localScale.y, transform.localScale.z);
        StartCoroutine(DestroyByTime());
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && canTouchable)
        {
            animator.SetTrigger("Explode");
            canTouchable = false;
            StartCoroutine(Explode());

            IEnumerator Explode()
            {
                yield return new WaitForSeconds(0.39f);
                collision.gameObject.GetComponent<HeroKnight>().takeDamage(damage, transform, false);
                Destroy(gameObject);
            }
        }
    }
    IEnumerator DestroyByTime()
    {
        yield return new WaitForSeconds(5f);
        animator.SetTrigger("Explode");
        canTouchable = false;
        StartCoroutine(Explode());

        IEnumerator Explode()
        {
            yield return new WaitForSeconds(0.39f);
            Destroy(gameObject);
        }
    }
}
