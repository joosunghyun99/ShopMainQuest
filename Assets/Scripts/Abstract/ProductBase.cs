using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ProductBase : MonoBehaviour
{
    [SerializeField] private ScriptableObject productData;
    [SerializeField] private Sprite productSprite;

    public string name { get; set; }
    public int cost { get; set; }
    public int amount {  get; set; }
    public int id { get; private set; }

    public void InitData() 
    {
        //product data caching
    }

    public int GetCost(int amount) 
    {
        return cost * amount;
    }    
}
