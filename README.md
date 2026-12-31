# FDV-2DTechniques

*Fundamentos del Desarrollo de Videojuegos*' assignment: Backgrounds, Pooling, Optimization.

![The assignment's demo scene](Media/task6.gif)

> Reuse the Unity 2D project you've been working on. This session's objective is to familiarize yourself with the techniques used for background scrolling, object pooling and general optimization.

## Table of contents
1. [Task 1](#task-1)
2. [Task 2](#task-2)
3. [Task 3](#task-3)
4. [Task 4](#task-4)
5. [Task 5](#task-5)
6. [Task 6](#task-6)
7. [Task 7](#task-7)

## Task 1

> Apply a scrolling background to your scene using the fixed camera technique.

For this assignment, I'll be using independent test scenes for the different techniques. I used Kenney's [Background Elements Remastered pack](https://kenney.nl/assets/background-elements-remastered) for this scrolling background. This first method assumes that a single background is big enough to cover the screen on its own, **otherwise the proposed swap condition will not work seamlessly**. I implemented the swapping logic in a new [FixedCamScrolling](Assets/Resources/Scripts/Camera/FixedCamScrolling.cs) script:

```c#
using UnityEngine;

public class FixedCamScrolling : MonoBehaviour
{
    public GameObject mainBackground;
    public GameObject auxBackground;
    public float scrollSpeed = 0.1f;
    public Vector3 widthVector;
    private Vector3 initialPos;
    private float spriteWidth;

    void Start() {
        spriteWidth = mainBackground.GetComponent<SpriteRenderer>().bounds.size.x;
        widthVector = new(spriteWidth, 0, 0);
        initialPos = mainBackground.transform.position;
        auxBackground.transform.position = initialPos + widthVector;
    }

    void Update() {
        mainBackground.transform.position -= Time.deltaTime * scrollSpeed * widthVector;
        auxBackground.transform.position -= Time.deltaTime * scrollSpeed * widthVector;
        if (mainBackground.transform.position.x < (initialPos - widthVector).x) {
            // swap
            (mainBackground, auxBackground) = (auxBackground, mainBackground);
            // auxBackground is outside, let's place it where it should be
            auxBackground.transform.position = mainBackground.transform.position + widthVector;
        }
    }
}
```

As you can see, only the `mainBackground` needs to be properly placed in the scene. The auxiliary background's position is corrected upon starting the game.

![The scene with the fixed-camera background scrolling](Media/task1.gif)

## Task 2

> Apply a scrolling background to your scene using the static background technique.

For this method, I use logic that works when the camera moves to the left or to the right of the main background. In a new [FixedBackgroundScrolling script](Assets/Resources/Scripts/Camera/FixedBackgroundScrolling.cs) I update the auxiliary background as needed:

```c#
using UnityEngine;

[RequireComponent (typeof (Camera))]
public class FixedBackgroundScrolling : MonoBehaviour
{
    public GameObject mainBackground;
    public GameObject auxBackground;
    public float scrollSpeed = 0.1f;
    public Vector3 widthVector;
    public float cameraWidth;
    private Vector3 initialPos;
    private float spriteWidth;
    private Camera camera;

    void Start() {
        spriteWidth = mainBackground.GetComponent<SpriteRenderer>().bounds.size.x;
        widthVector = new(spriteWidth, 0, 0);
        camera = GetComponent<Camera>();
        cameraWidth = camera.orthographicSize * camera.aspect;
        initialPos = transform.position;
        initialPos.z = 0;
        mainBackground.transform.position = initialPos;
        // initialPos = mainBackground.transform.position;
        auxBackground.transform.position = initialPos + widthVector;
    }

    void Update() {
        if (transform.position.x + cameraWidth > (mainBackground.transform.position + widthVector/2).x) {
            (mainBackground, auxBackground) = (auxBackground, mainBackground);
            auxBackground.transform.position = mainBackground.transform.position + widthVector;
        }
        if (transform.position.x - cameraWidth < (mainBackground.transform.position - widthVector/2).x) {
            auxBackground.transform.position = mainBackground.transform.position - widthVector;            
            (mainBackground, auxBackground) = (auxBackground, mainBackground);
        }
     }
}
```

![The scene with the fixed background logic](Media/task2.gif)

## Task 3

> Apply a scrolling background to your scene using the texture displacement technique.

For this final scrolling method, I mixed the other two approaches: the background auto-scrolls to the right, and it also follows the camera. This is done in [`TextureDisplacementScrolling`](Assets/Resources/Scripts/Camera/TextureDisplacementScrolling.cs):

```c#
using UnityEngine;

[RequireComponent (typeof (Camera))]
public class TextureDisplacementScrolling : MonoBehaviour
{
    public GameObject mainBackground;
    public float scrollSpeed = 0.1f;
    public float deltaScale = 0.02f;
    private Vector3 position;
    private Vector2 textureOffset;
    private Renderer backgroundRenderer;
    private Material backgroundMaterial;
    private float oldX;

    void Start() {
        backgroundRenderer = mainBackground.GetComponent<Renderer>();
        backgroundMaterial = backgroundRenderer.material;
        textureOffset = new(0, 0);
        oldX = transform.position.x;
    }

    void Update() {
        (position.x, position.y) = (transform.position.x, transform.position.y);
        position.z = mainBackground.transform.position.z;
        mainBackground.transform.position = position;
        textureOffset.x += scrollSpeed * Time.deltaTime + (position.x - oldX) * deltaScale;
        textureOffset.x %= 1f; // remove integer part
        backgroundMaterial.mainTextureOffset = textureOffset;
        oldX = transform.position.x;
    }
}
```

The final effect is quite convincing:

![The scene with the texture displacement approach](Media/task3.gif)

## Task 4

> Apply the parallax effect using the scrolling technique in which you move continuously the background position.

This next effect combines task 1's and task 2's methods, but instead of having a single background image we now have multiple layers, each giving the impression of different "depths". It is the new [`ParallaxPosition`](Assets/Resources/Scripts/Camera/ParallaxPosition.cs):

```c#
[RequireComponent (typeof (Camera))]
public class ParallaxPosition : MonoBehaviour
{
    public GameObject[] mainBackground;
    public GameObject[] auxBackground;
    public float baseScrollSpeed = 0.1f;
    public Vector3[] widthVector;
    public float cameraWidth;
    private Vector3 initialPos;
    private Vector3 scroll;
    private Camera camera;

    void Start() {
        widthVector = new Vector3[mainBackground.Length];
        for (int i = 0; i < mainBackground.Length; i++) {
            float spriteWidth = mainBackground[i].GetComponent<SpriteRenderer>().bounds.size.x;
            widthVector[i] = new(spriteWidth, 0, 0);
            Vector3 initialPos = mainBackground[i].transform.position;
            initialPos.z = 0;
            mainBackground[i].transform.position = initialPos;
            auxBackground[i].transform.position = initialPos + widthVector[i];
        }
        camera = GetComponent<Camera>();
        cameraWidth = camera.orthographicSize * camera.aspect;
    }

    void Update() {
        for (int i = 0; i < mainBackground.Length; i++) {
            // Scrolling effect
            scroll = Time.deltaTime * baseScrollSpeed * i * widthVector[i];
            mainBackground[i].transform.position -= scroll;
            auxBackground[i].transform.position -= scroll;

            float halfWidth = widthVector[i].x * 0.5f;
            float leftBound = transform.position.x - cameraWidth;
            float rightBound = transform.position.x + cameraWidth;

            Transform main = mainBackground[i].transform;
            Transform aux = auxBackground[i].transform;

            // Moving left
            if (main.position.x + halfWidth < leftBound && aux.position.x >= main.position.x) {
                main.position = aux.position + widthVector[i];
                (mainBackground[i], auxBackground[i]) = (auxBackground[i], mainBackground[i]);
            } else if (aux.position.x + halfWidth < leftBound && main.position.x >= aux.position.x) {
                aux.position = main.position + widthVector[i];
            }

            // Moving right
            if (main.position.x - halfWidth > rightBound && aux.position.x <= main.position.x) {
                main.position = aux.position - widthVector[i];
                (mainBackground[i], auxBackground[i]) = (auxBackground[i], mainBackground[i]);
            } else if (aux.position.x - halfWidth > rightBound && main.position.x <= aux.position.x) {
                aux.position = main.position - widthVector[i];
            }
        }
    }
}
```

Instead of handling just a main background and an auxiliary one, we keep track of two arrays of background layers. Each background moves independently at a different speed (except the farthest one, which doesn't move). Since the backgrounds now scroll independently from the camera, we have to check whether they might have moved outside of their expected ranges. The effect is thus properly achieved:

![The scene with the scrolling parallax effect by updating positions](Media/task4.gif)

Note: the parallax layers were obtained from the ["Cartoon Parallax 2D Backgrounds"](https://opengameart.org/content/parallax-2d-backgrounds) asset pack from [OpenGameArt.org](https://opengameart.org).

## Task 5

> Apply the parallax effect using texture offsets.

Like for the previous task, this next one simply extends task 3's `TextureDisplacementScrolling` to use multiple layers:

```c#
using UnityEngine;

[RequireComponent (typeof (Camera))]
public class ParallaxOffset : MonoBehaviour
{
    public GameObject[] mainBackground;
    public float scrollSpeed = 0.1f;
    public float deltaScale = 0.02f;

    private Vector3 pos;
    private Vector3 oldPos;
    private Vector2[] textureOffset;
    private Renderer[] backgroundRenderer;
    private Material[] backgroundMaterial;

    void Start() {
        int len = mainBackground.Length;
        backgroundRenderer = new Renderer[len];
        backgroundMaterial = new Material[len];
        oldPos = transform.position;
        textureOffset = new Vector2[len];
        for (int i = 0; i < mainBackground.Length; i++) {
            backgroundRenderer[i] = mainBackground[i].GetComponent<Renderer>();
            backgroundMaterial[i] = backgroundRenderer[i].material;
            textureOffset[i].Set(0, 0);
        }
    }

    void Update() {
        pos = transform.position;
        Vector3 delta = pos - oldPos;
        for (int i = 0; i < mainBackground.Length; i++) {
            mainBackground[i].transform.position += delta;
            textureOffset[i].x += scrollSpeed * i * Time.deltaTime + delta.x * deltaScale;
            textureOffset[i].x %= 1f; // remove integer part
            backgroundMaterial[i].mainTextureOffset = textureOffset[i];
        }
        oldPos = pos;
    }
}
```

The result works as expected:

![The scene with the scrolling parallax effect by using texture offsets](Media/task5.gif)

## Task 6

> In your 2D scene create a prefab that serves as a base to generate a certain object type that you'll use to do **object pooling** that you'll collect automatically in your scene. When an object is collected it must be placed in the pool and stop being shown. This object will be available in the pool. In the scene, whenever possible, you must set a fixed amount of objects until the amount of not deleted objects is lower than that quantity. Recall that to generate objects you can use the `Instantiate` method. Already-created objects can be active or not (use `SetActive`).

For this task I opted to use Unity's built-in [`ObjectPool` class](https://docs.unity.com/en-us/engine/6000.5/script-reference/unityengine/pool/objectpool1). I duplicated my `Coin` prefab to add a new `BouncyCoin` prefab, which includes a new `PhysicsMaterial2D`. Since I now have 3 different types of collectables, I decided to move their logic out of `PlayerGameplay` and into a new [`Collectable` class](Assets/Resources/Scripts/Interactable/Collectable.cs):

```c#
using UnityEngine;

using ObjectPool;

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
```

The `Collectable` class serves for both types of coins (static and bouncy), and keys. It makes use of two new interfaces: `IPool` and `IPoolInitializable`, which reside in [`Pool.cs`](Assets/Resources/Scripts/Pool.cs):

```c#
using UnityEngine;

public delegate GameObject CreateFunc();
public delegate void ObjFunc(GameObject obj);

// This is for objects that internally use a pool
// It is also used by pooled objects to release themselves
public interface IPool
{
    int CountActive { get; }
    GameObject Get();
    void Release(GameObject obj);
}

// This is for objects that may belong to a pool
public interface IPoolInitializable
{
    void Init(IPool pool);
}
```

The `IPool` interface describes a Pool from the point of view of objects that interact with it. This includes spawners, and the objects inside the pool themselves. The `IPoolInitializable` interface is meant to be used by the objects that belong to a pool, so that they may interact with it for the purposes of indicating when they can be released. For this task's purposes, I implemented a [`BasicPrefabPool`](Assets/Resources/Scripts/BasicPrefabPool.cs) to pool a certain amount of prefabs using Unity's `ObjectPool`:

```c#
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

```

The `BasicPrefabPool` handles up to `maxObjects`. It implements `IPool`'s interface. It is used by the `Collectable` class, as well as the new [`ObjectSpawner`](Assets/Resources/Scripts/ObjectSpawner.cs):

```c#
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
```

This final class simply spawns objects from an `IPool` randomly around its base position. The end result of this task is the following:

![The scene with the pooled bouncing coins](Media/task6.gif)

## Task 7

> Review the code from your previous assignment and point out possible performance-related improvements. 

The snippets described below refer to [FDV-2DMechanics](https://github.com/lara-ramos31/FDV-2DMechanics).

First, inside `PhysicsMovement`, when performing the `BoxCast` inside `FixedUpdate` I called `new` instead of caching the Vector and reusing it on each call:

```c#
var hit = Physics2D.BoxCast(
    transform.position, 
    new Vector2(groundBoxcastWidth, 0.1f),
    0, -transform.up, 
    groundRaycastOffset, jumpableMask);
```

Next, for the shooting mechanic inside `Launcher` I repeatedly called `Instantiate`, and I didn't set a maximum limit of bullets. This may now be fixed by using my `BasicPrefabPool`, which would avoid allocating and deallocating memory for the bullets repeatedly.

```c#
void Shoot() {
    animator.ResetTrigger("ShootTrigger");
    animator.SetTrigger("ShootTrigger");
    Instantiate(
        bulletPrefab, 
        transform.position + shootOffset,
        bulletPrefab.transform.rotation);
}
```

For the rest of optimization techniques we discussed in class, I seem to have already been performing them constantly. I barely use the `Find` methods, I cache references whenever feasible, I haven't used lists, and in the few cases where I use tags I always compare them using `CompareTag`. 