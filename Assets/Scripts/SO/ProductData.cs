using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "ProductDataSO", menuName = "Game/Product")]
public class ProductData : ScriptableObject
{
    public string productName;
    public int cost;
    public int amount = 10;
    public int id;
    public override bool Equals(object obj)
    {
        if (obj is ProductData other) 
        {
            return this.id == other.id;
        }
        return false;
    }

    public override int GetHashCode()
    {
        return id.GetHashCode();
    }
}
