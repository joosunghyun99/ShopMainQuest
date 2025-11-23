using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
   [Header("ScrollView")]
   [SerializeField] private ScrollViewUI inventoryUI;
   [SerializeField] private ScrollViewUI shopStockUI;

    private DataViewModel viewModel;

    void Start()
    {
        var model = new GameManager();
        viewModel = new DataViewModel(model);

        viewModel.OnInventoryUpdate += UpdateInventory;
        viewModel.OnShopStockUpdate += UpdateShopStock;
    }

    private void UpdateInventory(List<ProductBase> inventoryList)
    {
        inventoryUI.Refresh(inventoryList);
    }

    private void UpdateShopStock(List<ProductBase> shopStockList)
    {
        shopStockUI.Refresh(shopStockList);
    }

    public void PopUp(GameObject panel)
    {
        if (panel.activeSelf == true)
        {
            panel.SetActive(false);
        }
        else
        {
            panel.SetActive(true);
        }
    }
}
