using UnityEngine;

[RequireComponent (typeof(IPool))]
public class ObjectSpawner : MonoBehaviour
{
    public bool shouldSpawn = true;

    public Vector2 jitter = Vector2.zero;
    private Vector3 noise = Vector3.zero;
    private IPool pool;

    void Awake() {
        pool = GetComponent<IPool>();
    }

    void Update() {
        if (!shouldSpawn) { return; }
        
        GameObject obj = pool.Get();
        if (obj == null) { return; }
        
        noise.Set(
            Random.Range(-jitter.x, jitter.x),
            Random.Range(-jitter.y, jitter.y),
            0
        );
        obj.transform.position = transform.position + noise;
    }
}
