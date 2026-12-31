using System;
using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(IPool))]
public class BasicPrefabPool : MonoBehaviour, IPool
{
    public GameObject prefab;
    public int maxObjects = 30;
    [SerializeField] int size = 0;
    private ObjectPool<GameObject> pool;
    public int CountActive => size;

    void Start() {
        size = 0;
        pool = new ObjectPool<GameObject>(
            createFunc: Create,
            actionOnGet: OnGet,
            actionOnRelease: OnRelease,
            actionOnDestroy: OnDestroyObj,
            collectionCheck: true,
            defaultCapacity: 0,
            maxSize: maxObjects
        );
    }

    public GameObject Get() {
        if (pool.CountActive >= maxObjects) { return null; }
        size = Math.Clamp(size + 1, 0, maxObjects);
        return pool.Get();
    }

    public void Release(GameObject obj) {
        if (obj == null) return;
        size = Math.Clamp(size - 1, 0, maxObjects);
        pool.Release(obj);
    }

    private GameObject Create() {
        GameObject obj = Instantiate(prefab, transform);
        if (obj.TryGetComponent(out IPoolInitializable component)) {
            component.Init(this);
        }
        obj.SetActive(false);
        return obj;
    }

    private void OnGet(GameObject obj) {
        obj.SetActive(true);
    }

    private void OnRelease(GameObject obj) {
        obj.SetActive(false);
    }

    private void OnDestroyObj(GameObject obj) {
        Destroy(obj);
    }
}
