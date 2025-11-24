using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScrollViewUI : MonoBehaviour
{
    private List<GameObject> productCards = new List<GameObject>();

    public void Refresh(List<ProductData> dataList) 
    {
        Debug.Log(dataList.Count);
        foreach (var card in productCards) 
        {
            card.transform.SetParent(null, true);
            ObjectPool.instance.ReturnPool(card);
        }
        productCards.Clear();

        for (int i = 0; i < dataList.Count; i++) 
        {
            Debug.Log("asd");
            GameObject card = ObjectPool.instance.GetFromPool(gameObject.transform);
            ProductCard productCard = card.GetComponent<ProductCard>();

            productCard.InitData(dataList[i]);
            card.transform.SetParent(transform, true);
            //card.transform.localPosition = Vector3.zero;
            card.GetComponent<ProductCard>().Refresh();
            productCards.Add(card);
        }
    }
}
