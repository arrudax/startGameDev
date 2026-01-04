using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationControl : MonoBehaviour
{
    [SerializeField] private Transform attackRange;
    [SerializeField] private float radiusArea;
    [SerializeField] private LayerMask playerLayer;

    private Animator anim;
    private PlayerAnim playerAnim;
    private Skeleton skeleton;

    // Start is called before the first frame update
    void Awake()
    {
        anim = GetComponent<Animator>();
        playerAnim = FindObjectOfType<PlayerAnim>();
        skeleton = GetComponentInParent<Skeleton>();
    }

    public void OnPlayAnim(int value)
    {
        anim.SetInteger("transition", value);
    }

    public void OnAttack()
    {
        if (!skeleton.isDead)
        {
            Collider2D hit = Physics2D.OverlapCircle(attackRange.position, radiusArea, playerLayer);

            if (hit != null)
            {
                playerAnim.OnHurt();
            }
        }
    }

    public void OnHurt()
    {
        skeleton.currentHealth--;
        skeleton.healthBar.fillAmount = skeleton.currentHealth / skeleton.totalHealth;
        if (skeleton.currentHealth <= 0f)
        {
            anim.SetTrigger("death");
            skeleton.isDead = true;
            Destroy(skeleton.gameObject, 1f);
        }
        else
            anim.SetTrigger("hurt");
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(attackRange.position, radiusArea);
    }
}
