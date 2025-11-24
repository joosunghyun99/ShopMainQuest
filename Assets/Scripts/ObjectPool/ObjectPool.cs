using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    public static ObjectPool instance { get; set; }

    [SerializeField] private GameObject prefab;

    private Queue<GameObject> pool = new Queue<GameObject>();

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

    public void CreatePrefab(int initCount) 
    {
        if (prefab == null) return;

        for (int i = 0; i < initCount; i++) 
        {
            GameObject obj = Instantiate(prefab, transform);
            obj.SetActive(false);
            pool.Enqueue(obj);
        }
    }

    public GameObject GetFromPool(Transform parent) 
    {
        if (pool.Count <= 0)
        {
            CreatePrefab(1);
        }

        GameObject obj = pool.Dequeue();
        obj.transform.SetParent(null, true);
        obj.SetActive(true);

        Debug.Log(obj.name);
        return obj;
    }

    public void ReturnPool(GameObject obj) 
    {
        if (obj == null) return;
        
        obj.SetActive(false);
        obj.transform.SetParent(transform, false);
        pool.Enqueue(obj);
    }
}
