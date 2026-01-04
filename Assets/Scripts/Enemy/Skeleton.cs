using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;


public class Skeleton : MonoBehaviour
{
    [Header("Patrow")]
    [SerializeField] LayerMask playerLayer;
    [SerializeField] private float radiusArea;

    [Header("Status")]
    public bool isDead;
    public Image healthBar;
    public float totalHealth;
    public float currentHealth;
    
    [Header("Components")]
    [SerializeField] private NavMeshAgent agent;

    private Player player;
    private AnimationControl animControl;

    private bool detectedPlayer;

    void Awake()
    {
        player = FindObjectOfType<Player>();
        animControl = GetComponentInChildren<AnimationControl>();
    }

    void Start()
    {
        currentHealth = totalHealth;
        agent.updateRotation = false;
        agent.updateUpAxis = false;
    }

    void FixedUpdate()
    {
        DectecdPlayer();
    }

    // Update is called once per frame
    void Update()
    {
        if (!isDead && detectedPlayer)
        {
            agent.isStopped = false;
            agent.SetDestination(player.transform.position);

            if (Vector2.Distance(transform.position, player.transform.position) <= agent.stoppingDistance)
            {

                animControl.OnPlayAnim(2);
            }
            else
            {
                animControl.OnPlayAnim(1);
            }
            float posX = player.transform.position.x - transform.position.x;

            if (posX > 0)
                transform.eulerAngles = new Vector2(0, 0);
            else
                transform.eulerAngles = new Vector2(0, 180);
        }
    }

    public void DectecdPlayer()
    {
        Collider2D hit = Physics2D.OverlapCircle(transform.position, radiusArea, playerLayer);

        if (hit != null)
            detectedPlayer = true;
        else
        {
            detectedPlayer = false;
            animControl.OnPlayAnim(0);
            agent.isStopped = true;
        }

    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position, radiusArea);
    }
}
