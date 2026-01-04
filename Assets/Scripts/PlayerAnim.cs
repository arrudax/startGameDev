using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnim : MonoBehaviour
{
    [Header("Attack settings")]
    [SerializeField] private Transform attackRange;
    [SerializeField] private float radiusArea;
    [SerializeField] private LayerMask enemyLayer;

    private Player player;
    private Animator anim;
    private Casting cast;

    private bool isHitting;
    private float timeCount;
    private float recoveryTime = 1.5f;

    void Start()
    {
        player = GetComponent<Player>();
        anim = GetComponent<Animator>();
        cast = FindObjectOfType<Casting>();
    }

    void Update()
    {
        OnMove();
        OnRun();

        if (isHitting)
        {
            timeCount += Time.deltaTime;
            if (timeCount >= recoveryTime)
            {
                isHitting = false;
                timeCount = 0f;
            }
        }
    }

    #region Combat
    public void OnHurt()
    {
        if (!isHitting)
        {
            anim.SetTrigger("hurt");
            isHitting = true;
        }
    }
    public void OnAttack()
    {
        Collider2D hit = Physics2D.OverlapCircle(attackRange.position, radiusArea, enemyLayer);
        if (hit != null)
        {
            hit.GetComponentInChildren<AnimationControl>().OnHurt();
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(attackRange.position, radiusArea);
    }

    #endregion

    #region Movement
    void OnMove()
    {
        if (player.direction.sqrMagnitude > 0)
        {
            if (player.isRolling)
                if (!anim.GetCurrentAnimatorStateInfo(0).IsName("roll"))
                    anim.SetTrigger("isRoll");
            else
                anim.SetInteger("transition", 1);
        }
        else
        {
            anim.SetInteger("transition", 0);
        }

        if (player.direction.x > 0)
        {
            transform.eulerAngles = new Vector2(0, 0);
        }
        if (player.direction.x < 0)
        {
            transform.eulerAngles = new Vector2(0, 180);
        }
        if (player.isCutting)
        {
            anim.SetInteger("transition", 3);
        }
        if (player.isDigging)
        {
            anim.SetInteger("transition", 4);
        }
        if (player.isWatering)
        {
            anim.SetInteger("transition", 5);
        }
        if (player.isAttacking)
        {
            anim.SetInteger("transition", 6);
        }
    }

    void OnRun()
    {
        if (player.isRunning && player.direction.sqrMagnitude > 0)
        {
            anim.SetInteger("transition", 2);
        }
    }

    public void OnCastingStarted()
    {
        anim.SetTrigger("isCasting");
        player.isPaused = true;
    }
    public void OnCastingEnd()
    {
        cast.OnCasting();
        player.isPaused = false;
    }
    
    public void OnHammeringStarted()
    {
        anim.SetBool("hammering", true);
    }
    public void OnHammeringEnded()
    { 
        anim.SetBool("hammering", false);
    }
    #endregion
}
