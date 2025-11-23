using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ProductCard : MonoBehaviour, IRefreshable
{
    [SerializeField] private Image productImage;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private TextMeshProUGUI stockText;

    private ProductBase productData;

    public void InitData(ProductBase product) 
    {
        productData = product;
        Refresh();
    }

    public void Refresh() 
    {
        //refresh ui here
    }
}
