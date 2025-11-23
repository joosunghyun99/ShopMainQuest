using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

public abstract class TraderBase : MonoBehaviour
{
    public List<ProductBase> inventoryList { get; set; }
    public int gold { get; set; }

    public void Buy(ProductBase item, int amount) 
    {
        if (item.amount >= amount && gold >= item.GetCost(amount))
        {
            inventoryList.Add(item);
            item.amount -= amount;
            gold -= item.GetCost(amount);
        }
        else 
        {
            //not enough gold or product
        }
    }

    public void Sell(ProductBase item, int amount) 
    {
        if (item.amount >= amount)
        {
            item.amount -= amount;
            if (item.amount <= 0)
            {
                inventoryList.Remove(item);
            }
            gold += item.GetCost(amount);
        }
        else 
        {
            //not enough product amount
        }
    }
}
