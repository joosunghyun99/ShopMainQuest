using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;



public class UIManager : MonoBehaviour
{
    [Header("ScrollView")]
    [SerializeField] private ScrollViewUI inventoryUI;
    [SerializeField] private ScrollViewUI shopStockUI;

    [SerializeField] private GameObject shopPanel;
    [SerializeField] private GameObject inventoryPanel;

    [SerializeField] private TextMeshProUGUI goldText;

    private List<GameObject> activePopUpList = new List<GameObject>();

    void Start()
    {
        inventoryUI.Refresh(GameManager.instance.inventoryList);
        shopStockUI.Refresh(GameManager.instance.shopStockList);

        UpdateGoldText(GameManager.instance.gold);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab) || Input.GetKeyDown(KeyCode.E)) 
        {
            PopUp(inventoryPanel);
            PopUp(shopPanel);
        }

        if (Input.GetKeyDown(KeyCode.I)) 
        {
            PopUp(inventoryPanel);
        }

        if (Input.GetKeyDown(KeyCode.Escape) && activePopUpList.Count > 0) 
        {
            foreach (GameObject go in activePopUpList) 
            {
                PopUp(go);
            }
        }
    }

    public void PopUp(GameObject panel)
    {
        RefreshScrollView();

        if (panel.activeSelf == false)
        {
            panel.GetComponent<PopUp>().ShowPopUp();
            activePopUpList.Add(panel);
        }
        else
        {
            panel.GetComponent<PopUp>().ClosePopUp();
            activePopUpList.Remove(panel);
        }

        if (activePopUpList.Count > 0)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else 
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void UpdateGoldText(int amount) 
    {
        goldText.text = $"{amount.ToString()} G";
    }

    public void RefreshScrollView() 
    {
        inventoryUI.Refresh(GameManager.instance.inventoryList);
        shopStockUI.Refresh(GameManager.instance.shopStockList);
    }
}



