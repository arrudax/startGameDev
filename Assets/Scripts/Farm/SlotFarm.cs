using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlotFarm : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip holeSFX;
    [SerializeField] private AudioClip carrotSFX;
    

    [Header("Components")]
    [SerializeField] private Sprite hole;
    [SerializeField] private Sprite initialState;
    [SerializeField] private Sprite holeWithCarrot;
    [SerializeField] private GameObject carrotPrefab;
     
    [Header("Settings")]
    [SerializeField] private int digAmount;
    [SerializeField] private float waterAmount;
    [SerializeField] private float amountInstanceCarrot;

    private bool isPlayer;
    private bool isDugHole;
    private bool detectingWater;
    private bool wasCarrotBorn;

    private int tempDigAmount;
    private float currentWater;

    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        tempDigAmount = digAmount;
    }

    void Update()
    {
        OnGrowing();
        OnHarvest();
    }

    void OnGrowing()
    {
        if (isDugHole && detectingWater)
        {
            currentWater += 0.1f;

            if (currentWater >= waterAmount)
            {
                audioSource.PlayOneShot(holeSFX);
                sr.sprite = holeWithCarrot;
                isDugHole = false;
                currentWater = 0f;
                wasCarrotBorn = true;
            }
        }
    }

    void OnHarvest()
    {
        if (wasCarrotBorn && Input.GetKeyDown(KeyCode.E) && isPlayer)
        {
            audioSource.PlayOneShot(carrotSFX);
            sr.sprite = initialState;
            wasCarrotBorn = false;
            digAmount = tempDigAmount;

            for (int i = 0; i < amountInstanceCarrot; i++)
            {
                Instantiate(carrotPrefab, transform.position + new Vector3(Random.Range(-1.5f, 1.5f), Random.Range(-1.5f, 1.5f), 0f), transform.rotation);
            }
        }
    }

    public void OnHit()
    {
        if (!isDugHole && !wasCarrotBorn)
        {
            digAmount--;

            if (digAmount <= 0)
            { 
                sr.sprite = hole;
                isDugHole = true;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Dig"))
            OnHit();
        if (collision.CompareTag("Water"))
            detectingWater = true;
        if (collision.CompareTag("Player"))
            isPlayer = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Water"))
            detectingWater = false;
        if (collision.CompareTag("Player"))
            isPlayer = false;
    }
}
