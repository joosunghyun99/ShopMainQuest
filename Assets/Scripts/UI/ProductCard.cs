using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ProductCard : MonoBehaviour, IRefreshable
{
    [SerializeField] private ProductData productData;

    [SerializeField] private Image productImage;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private TextMeshProUGUI stockText;

    public Sprite productSprite;

    public string productName { get; protected set; }
    public int cost { get; set; }
    public int stock { get; set; }

    private void OnEnable()
    {
        Refresh();
    }

    public void Refresh() 
    {
        nameText.text = productName;
        costText.text = cost.ToString();
        stockText.text = stock.ToString();
        productImage.sprite = productSprite;
    }

    public void InitData(ProductData data)
    {
        productData = data;
        productName = data.productName;
        cost = data.cost;
        stock = data.amount;
        productSprite = Resources.Load<Sprite>($"Sprite/{productName}");
    }

    public int GetCost(int amount) 
    { 
        return cost*amount; 
    }
}
