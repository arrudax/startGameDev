using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    [Header("Navbar", order = 1)]
    [Header("Colectables", order = 2)]
    [SerializeField] private Image carrotUIBar;
    [SerializeField] private Image woodUIBar;
    [SerializeField] private Image fishUIBar;

    [Header("Tools", order = 2)]
    [SerializeField] private Color selectedColor;
    [SerializeField] private Color alphaColor;
    [SerializeField] private Image waterUIBar;

    [Header("Selected Tools", order = 2)]
    [SerializeField] private Image needlesUI;
    [SerializeField] private List<GameObject> listTools;
    [SerializeField] private List<Image> alphaSelectedItems;

    private Player player;
    private PlayerItems playerItems;

    private void Awake()
    {
        playerItems = FindObjectOfType<PlayerItems>();
        player = playerItems.GetComponent<Player>();
    }

    void Start()
    {
        carrotUIBar.fillAmount = 0f;
        waterUIBar.fillAmount = 0f;
        woodUIBar.fillAmount = 0f;
        fishUIBar.fillAmount = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        waterUIBar.fillAmount = playerItems.curretWater / playerItems.limitWater;
        carrotUIBar.fillAmount = playerItems.totalCarrot / playerItems.limitCarrot;
        woodUIBar.fillAmount = playerItems.totalWood / playerItems.limitWood;
        fishUIBar.fillAmount = playerItems.totalFishes / playerItems.limitFishes;
    }

    public void OnChangeToolsUI()
    {
        for (int i = 0; i < listTools.Count; i++)
        {
            if (i == player.handlingObj)
            {
                listTools[i].SetActive(true);
                alphaSelectedItems[i].color = selectedColor;
                needlesUI.rectTransform.anchoredPosition = new Vector2(alphaSelectedItems[i].rectTransform.anchoredPosition.x, 
                alphaSelectedItems[i].rectTransform.anchoredPosition.y - 135);
            }
            else
            { 
                listTools[i].SetActive(false);
                alphaSelectedItems[i].color = alphaColor;
            }
        }
    }
}


