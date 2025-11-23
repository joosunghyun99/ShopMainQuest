using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataViewModel : MonoBehaviour
{
    private GameManager model;

    public event Action<List<ProductBase>> OnInventoryUpdate;
    public event Action<List<ProductBase>> OnShopStockUpdate;

    public DataViewModel(GameManager dataModel)
    {
        model = dataModel;
    }

    public void BuyProduct(ProductBase product, int amount) 
    {
        model.Buy(product, amount);
        OnInventoryUpdate?.Invoke(model.inventoryList);
        OnShopStockUpdate?.Invoke(model.shopStockList);
    }

    public void SellProduct(ProductBase product, int amount) 
    {
        model.Sell(product, amount);
        OnInventoryUpdate?.Invoke(model.inventoryList);
        OnShopStockUpdate?.Invoke(model.shopStockList);
    }

}
