using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set; }

    public bool isShopActive;

    public List<ProductBase> inventoryList { get; set; }

    public List<ProductBase> shopStockList { get; set; }

    public int gold { get; set; }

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

    public void Buy(ProductBase item, int amount)
    {
        if(CheckStock(shopStockList, item, amount) && gold >= item.GetCost(amount))
        {
            UpdateStock(inventoryList, item, amount);
            UpdateStock(shopStockList, item, -amount);
            gold -= item.GetCost(amount);
        }
        else
        {
            //not enough gold or product
        }
    }

    public void Sell(ProductBase item, int amount)
    {
        if (CheckStock(inventoryList,item,amount))
        {
            UpdateStock(inventoryList, item, -amount);
            UpdateStock(shopStockList, item, amount);
            gold += item.GetCost(amount);
        }
        else
        {
            //not enough product amount
        }
    }

    private bool CheckStock(List<ProductBase> listToCheck, ProductBase item, int amount) 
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

    private void UpdateStock(List<ProductBase> listToUpdate, ProductBase item, int amount)
    {
        if (amount > 0)
        {
            if (!listToUpdate.Contains(item))
            {
                listToUpdate.Add(item);
            }
        }
        else if (amount < 0) 
        {
            if (!listToUpdate.Contains(item)) return;
        }

        int i = listToUpdate.IndexOf(item);
        listToUpdate[i].amount += amount;
    }
}
