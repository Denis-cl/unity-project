using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Универсальный объектный пул. Объекты НЕ родитятся к пулу —
/// просто активируются/деактивируются на месте. Это исключает все
/// классы ошибок с родителями (persistent/prefab asset).
/// </summary>
public class ObjectPool : MonoBehaviour
{
    [SerializeField] private GameObject prefab;
    [SerializeField] private int initialSize = 10;

    private readonly Queue<GameObject> pool = new Queue<GameObject>();

    private void Start()
    {
        for (int i = 0; i < initialSize; i++)
        {
            GameObject obj = Instantiate(prefab);
            obj.SetActive(false);
            pool.Enqueue(obj);
        }
    }

    public GameObject Get()
    {
        while (pool.Count > 0)
        {
            GameObject obj = pool.Dequeue();
            if (obj == null) continue;          // уничтожен со сценой — пропуск
            obj.SetActive(true);
            return obj;
        }

        GameObject fresh = Instantiate(prefab); // пул пуст — расширяемся
        fresh.SetActive(true);
        return fresh;
    }

    public void Return(GameObject obj)
    {
        if (obj == null) return;
        obj.SetActive(false);
        pool.Enqueue(obj);
    }
}