using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tree : MonoBehaviour
{
    [SerializeField] private float treeHealth;
    [SerializeField] private float amountInstanceWoods;

    [SerializeField] private GameObject woodPrefab;
    [SerializeField] private ParticleSystem leafsEffect;

    private bool isCut;
    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    public void OnHit()
    {
        treeHealth--;

        anim.SetTrigger("isHit");
        leafsEffect.Play();

        if (treeHealth <= 0f)
        { 
            for (int i = 0; i < amountInstanceWoods; i++)
            {
                Instantiate(woodPrefab, transform.position + new Vector3(Random.Range(-1.5f, 1.5f), Random.Range(-1.5f, 1.5f), 0f), transform.rotation);
            }
            anim.SetTrigger("cut");

            isCut = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Axe") && !isCut)
            OnHit();
    }
}
