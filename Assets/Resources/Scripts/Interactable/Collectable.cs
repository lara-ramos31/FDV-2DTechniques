using UnityEngine;

[RequireComponent (typeof(Collider2D))]
public class Collectable : MonoBehaviour, IPoolInitializable
{
    public float scoreReward = 50;
    private IPool pool_;
    int playerLayer; 

    void Awake() {
        playerLayer = LayerMask.NameToLayer("Default");
    }

    public void Init(IPool pool) {
        pool_ = pool;
    }

    void OnTriggerEnter2D(Collider2D other) {
        GameObject otherObj = other.gameObject;
        if (otherObj.layer != playerLayer) { return; }

        PlayerGameplay gameplay = otherObj.GetComponent<PlayerGameplay>();
        if (gameObject.CompareTag("Collectable.Key")) {
            gameplay.onKeyCollected?.Invoke();
        } else { // coin type
            gameplay.AddScore(scoreReward);
        }

        if (pool_ != null) {
            Debug.Log("Releasing");
            pool_.Release(gameObject);
        } else {
            Destroy(gameObject);
        }
    }
}