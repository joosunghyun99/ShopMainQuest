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
            GameObject obj = Instantiate(prefab, this.gameObject.transform);
            pool.Enqueue(obj);
            obj.SetActive(false);
        }
    }

    public GameObject GetFromPool(Transform parent) 
    {
        if (pool.Count <= 0)
        {
            CreatePrefab(1);
        }

        GameObject obj = pool.Dequeue();
        obj.transform.parent = parent;
        obj.SetActive(true);
        return obj;
    }

    public void ReturnPool(GameObject obj) 
    {
        if (obj == null) return;

        obj.transform.parent = this.gameObject.transform;
        obj.SetActive(false);
        pool.Enqueue(obj);
    }
}
