using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set; }

    public event Action<List<ProductData>> OnInventoryChanged;
    public event Action<List<ProductData>> OnShopStockChanged;

    public List<ProductData> inventoryList = new List<ProductData>();
    public List<ProductData> shopStockList = new List<ProductData>();

    public int gold = 1000;
    public bool isShopActive = false;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        ObjectPool.instance.CreatePrefab(30);

        ProductData[] productDatas = Resources.LoadAll<ProductData>("Data/Products");

        shopStockList.Clear();
        shopStockList.AddRange(productDatas);
    }

    public void Buy(ProductData item, int amount)
    {
        if (CheckStock(shopStockList, item, amount) && gold >= item.cost * amount)
        {
            UpdateStock(0, inventoryList, item, amount);
            UpdateStock(1, shopStockList, item, -amount);
            gold -= item.cost * amount;
        }
        else
        {
            //not enough gold or product
        }
    }

    public void Sell(ProductData item, int amount)
    {
        if (CheckStock(inventoryList, item, amount))
        {
            UpdateStock(0, inventoryList, item, -amount);
            UpdateStock(1, shopStockList, item, amount);
            gold += item.cost * amount;
        }
        else
        {
            //not enough product amount
        }
    }

    private bool CheckStock(List<ProductData> listToCheck, ProductData item, int amount)
    {
        if (listToCheck.Contains(item))
        {
            int i = listToCheck.IndexOf(item);
            if (listToCheck[i].amount >= amount)
            {
                return true;
            }
        }

        return false;
    }

    private void UpdateStock(int listCode, List<ProductData> listToUpdate, ProductData item, int amount)
    {
        if (item == null || amount == 0) return;

        var existing = listToUpdate.Find(x => x.id == item.id);

        if (existing == null && amount > 0)
        {
            listToUpdate.Add(item);
            existing = item;
        }
        else if (existing == null && amount < 0)
        {
            return;
        }

        existing.amount += amount;

        if (existing.amount <= 0)
        {
            listToUpdate.Remove(existing);
        }

        if (listCode == 0)
        {
            OnInventoryChanged?.Invoke(inventoryList);
        }
        else
        {
            OnShopStockChanged?.Invoke(shopStockList);
        }
    }
}



