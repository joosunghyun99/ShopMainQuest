using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScrollViewUI : MonoBehaviour
{
    private List<GameObject> productCards = new List<GameObject>();

    public void Refresh(List<ProductBase> inventoryList) 
    {
        int childCount = transform.childCount;
        if (childCount < inventoryList.Count) 
        {
            ObjectPool.instance.CreatePrefab(inventoryList.Count - childCount);
        }

        for (int i = 0; i < inventoryList.Count; i++) 
        {
            IRefreshable productCard = 
                ObjectPool.instance.GetFromPool(gameObject.transform)
                .GetComponent<IRefreshable>();

            productCard.InitData(inventoryList[i]);
        }
    }
}
