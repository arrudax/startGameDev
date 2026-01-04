using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class House : MonoBehaviour
{
    [Header("Timer")]
    [SerializeField] private float timeAmount;

    [Header("Sprite")]
    [SerializeField] private Color inBuildingAlpha;
    [SerializeField] private Color endBuildingAlpha;
    [SerializeField] private SpriteRenderer houseSprite;

    [Header("Construct")]
    [SerializeField] private int woodAmout;

    [Header("Settings")]
    [SerializeField] private Transform playerPosition;
    [SerializeField] private GameObject houseCollider;

    private bool isBegining;
    private float timeCount;
    private bool detectingPlayer;

    private Player player;
    private PlayerAnim anim;
    private PlayerItems items;

    void Awake()
    {
        player = FindObjectOfType<Player>();
        anim = player.GetComponent<PlayerAnim>();
        items = player.GetComponent<PlayerItems>();
    }

    // Update is called once per frame
    void Update()
    {
        if (detectingPlayer && Input.GetKeyDown(KeyCode.E) && items.totalWood >= woodAmout)
        {
            isBegining = true;
            anim.OnHammeringStarted();
            houseSprite.color = inBuildingAlpha;
            player.transform.position = playerPosition.position;
            player.isPaused = true;
            items.totalWood -= woodAmout;
        }
        
        if (isBegining)
        {
            timeCount += Time.deltaTime;

            if (timeCount >= timeAmount)
            {
                anim.OnHammeringEnded();
                houseSprite.color = endBuildingAlpha;
                player.isPaused = false;
                houseCollider.SetActive(true);
            }
        }
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            detectingPlayer = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            detectingPlayer = false;
        }
    }
}
